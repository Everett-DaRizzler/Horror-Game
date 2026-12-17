using System;
using System.Threading.Tasks;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace Alder
{
    public sealed partial class AlderGame
    {
        public bool RelayBusy {get;private set;}
        public bool OnlineSession {get;private set;}
        public string RelayCode {get;private set;}
        string pendingCode;
        int attempt;
        float serviceDeadline;
        Task signIn;

        public void HostOnline()=>BeginOnline(true,null);
        public void JoinOnline(string code)=>BeginOnline(false,code);
        public void CancelOnline()
        {
            if(!RelayBusy)return;
            ClearOnline();
            Application.runInBackground=previousBackground;
            status="Playing solo";
        }
        void ClearOnline()
        {
            // The SDK can finish a request after Escape, a retry or scene teardown.
            attempt++;
            RelayBusy=OnlineSession=false;
            RelayCode=pendingCode=null;
        }
        const int MaxCodeLength=12;
        static bool ValidCode(string code)
        {
            if(code.Length<6||code.Length>MaxCodeLength)return false;
            foreach(char c in code)
                if(!(c>='0'&&c<='9')&&!(c>='A'&&c<='Z'))return false;
            return true;
        }
        static async Task SignIn()
        {
            if(UnityServices.State!=ServicesInitializationState.Initialized)
                await UnityServices.InitializeAsync();
            if(!Application.isPlaying)return;
            var auth=AuthenticationService.Instance;
            if(!auth.IsAuthorized)await auth.SignInAnonymouslyAsync();
        }
        bool Current(int id)=>this&&Application.isPlaying&&id==attempt&&RelayBusy;
        async void BeginOnline(bool host,string code)
        {
            if(session||Surveying||Busy)return;
            onlineTab=true;
            SetMenu(true);
            if(!host)
            {
                code=(code??"").Trim().ToUpperInvariant();
                if(!ValidCode(code)){status="Enter the letters and numbers in the host's join code.";return;}
            }
            if(string.IsNullOrEmpty(Application.cloudProjectId))
            {
                status="Missing Unity project ID. Open the full project with its original settings.";
                return;
            }

            int id=++attempt;
            Application.runInBackground=true;
            RelayBusy=true;
            serviceDeadline=Time.realtimeSinceStartup+35f;
            status="Signing in to Unity…";
            try
            {
                // Share an unfinished login if a cancelled request is retried immediately.
                if(signIn==null||signIn.IsCompleted)signIn=SignIn();
                await signIn;
                if(!Current(id))return;
                RelayServerData server;
                var relay=RelayService.Instance;
                if(host)
                {
                    status="Finding a Relay server…";
                    var allocation=await relay.CreateAllocationAsync(PlayerLimit-1);
                    if(!Current(id))return;
                    var invitation=await relay.GetJoinCodeAsync(allocation.AllocationId);
                    if(!Current(id))return;
                    server=AllocationUtils.ToRelayServerData(allocation,"dtls");
                    pendingCode=invitation;
                }
                else
                {
                    status="Checking the invitation…";
                    var allocation=await relay.JoinAllocationAsync(code);
                    if(!Current(id))return;
                    server=AllocationUtils.ToRelayServerData(allocation,"dtls");
                }
                RelayBusy=false;
                OnlineSession=true;
                StartConnection(host,t=>t.SetRelayServerData(server),
                    host?"Connecting the host to Relay…":"Joining the online game…");
            }
            catch(Exception e)
            {
                if(!this||id!=attempt||!Application.isPlaying)return;
                string reason=OnlineError(e,host);
                if(session){Leave(reason);return;}
                ClearOnline();
                Application.runInBackground=previousBackground;
                status=reason;
            }
        }
        void MonitorRelay()
        {
            if(RelayBusy&&Time.realtimeSinceStartup>=serviceDeadline)
            {
                CancelOnline();
                status="Unity services timed out. Check your connection and try again.";
            }
            // StartHost creates a local player before Relay has accepted the bind.
            if(pendingCode==null||!session||!Local||!session.IsHost)return;
            var transport=(UnityTransport)session.NetworkConfig.NetworkTransport;
            var driver=transport.GetNetworkDriver();
            if(!driver.IsCreated||driver.GetRelayConnectionStatus()!=RelayConnectionStatus.Established)return;
            RelayCode=pendingCode;
            pendingCode=null;
            connecting=false;
            status="Hosting online";
        }
        static string OnlineError(Exception error,bool host)
        {
            // Never display or log service payloads, credentials or join codes.
            if(error is RelayServiceException relay)
            {
                switch(relay.Reason)
                {
                    case RelayExceptionReason.JoinCodeNotFound:
                    case RelayExceptionReason.AllocationNotFound:
                    case RelayExceptionReason.Gone:
                        return "Code not found or expired. Ask the host for the current code.";
                    case RelayExceptionReason.InvalidRequest:
                    case RelayExceptionReason.InvalidArgument:
                        if(!host)return "Check the code and ask if the host still has space.";
                        break;
                    case RelayExceptionReason.Conflict:
                        return "Session unavailable. Check for an open spot and try again.";
                    case RelayExceptionReason.RateLimited:
                        return "Too many attempts. Wait a moment and try again.";
                    case RelayExceptionReason.InactiveProject:
                    case RelayExceptionReason.PaymentRequired:
                    case RelayExceptionReason.Forbidden:
                        return "Relay is unavailable for this project. Check Unity Cloud or use LAN.";
                }
                return "Relay unavailable ("+relay.Reason+"). Check your connection and retry.";
            }
            return "Unity online services unavailable. Check your internet connection or use LAN.";
        }
    }
}
