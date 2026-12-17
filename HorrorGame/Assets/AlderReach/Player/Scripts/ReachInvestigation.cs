using Unity.Netcode;
using UnityEngine;

namespace Alder
{
    public sealed partial class ReachPlayer
    {
        readonly NetworkVariable<RoundState> records=new NetworkVariable<RoundState>();
        public RoundState Records=>records.Value;

        void JoinRecords()
        {
            if(!game.inquiry||!IsSpawned||OwnerClientId!=Unity.Netcode.NetworkManager.ServerClientId)return;
            records.OnValueChanged+=RecordsChanged;
            // Resolved locks must already be operable when the open-door bits arrive.
            game.inquiry.Apply(records.Value,true);
        }
        void RecordsChanged(RoundState previous,RoundState now){
            if(game&&game.inquiry)game.inquiry.Apply(now,false);
        }
        internal void File(Leaf id,int answer)
        {
            if(!Local||!game||!game.inquiry)return;
            if(!IsSpawned||IsServer)FileServer(id,answer);
            else if(IsOwner)FileRpc((byte)id,answer);
        }
        [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Owner)]
        void FileRpc(byte id,int answer)=>FileServer((Leaf)id,answer);
        void FileServer(Leaf id,int answer)
        {
            if(Incapacitated||!game||!game.inquiry||!game.inquiry.Accept(this,id,answer,out var next))return;
            if(!IsSpawned)game.inquiry.Apply(next,false);
            else if(game.hostBody)game.hostBody.records.Value=next;
        }
    }
}
