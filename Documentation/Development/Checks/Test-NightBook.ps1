# PowerShell 7. Tests actual C# rule and copy files independently of Unity.
# Netcode declarations below only satisfy the interface. No transport is used.
param(
    [string] $BookPath = (Join-Path $PSScriptRoot '../../../HorrorGame/Assets/AlderReach/Player/Scripts/NightBook.cs'),
    [string] $CopyPath = (Join-Path $PSScriptRoot '../../../HorrorGame/Assets/AlderReach/Player/Scripts/NightCopy.cs')
)
$ErrorActionPreference = 'Stop'
$book = Get-Content -LiteralPath $BookPath -Raw
$copy = Get-Content -LiteralPath $CopyPath -Raw
$harness = @'
namespace Unity.Scripting.LifecycleManagement { public class NoAutoStaticsCleanupAttribute: System.Attribute {} }
namespace Unity.Netcode {
    public interface INetworkSerializable {
        void NetworkSerialize<T>(BufferSerializer<T> s) where T : IReaderWriter;
    }
    public interface IReaderWriter {}
    public struct BufferSerializer<T> where T : IReaderWriter {
        public void SerializeValue(ref float val) => throw new NotSupportedException();
        public void SerializeValue(ref uint bits) => throw new NotSupportedException();
    }
}
namespace Alder {
    public static class BookProjection {
        const uint BothEndings = (1u<<16) | (1u<<17);
        const uint AllLeaves = (1u<<23)-1;
        const uint SideRecords = 3u | (31u<<18);
        static int states, edges;
        static long checks;
        static readonly int[] Answers = {
            -1,-1,-1,-1,0,2,-1,1,-1,496,-1,0,-1,-1,0,1,1,1,-1,-1,-1,-1,-1
        };
        static readonly int[] Options = {
            0,0,0,0,1,3,0,3,0,1,0,3,0,0,1,3,2,2,0,0,0,0,0
        };
        static void TestState(uint progress, uint enabled) {
            ++states;
            int ending = (progress & (1u<<16)) != 0 ? 1 : (progress & (1u<<17)) != 0 ? 2 : 0;
            for (int id=0; id<23; ++id) {
                uint bit=1u<<id;
                bool canAdvance = (bit & enabled) != 0;
                if (canAdvance) ++edges;
                // Read-only challenge interactions cannot solve a puzzle. Extra
                // non-choice input to ordinary notes cannot produce a reward.
                int inputMax=id==9?999:Math.Max(Options[id],1);
                int lightCount=id==4?16:1;
                int torchCount=id==14?2:1;
                for(int read=0; read<2; ++read)
                for(int input=-1; input<=inputMax; ++input)
                for(int mask=0; mask<lightCount; ++mask)
                for(int f=0; f<torchCount; ++f) {
                    var before=new RoundState {solved=progress, seen=read==0 ? progress : AllLeaves};
                    var after=before;
                    after.Record((Leaf)id,input,mask,f==1);
                    bool correct = input==Answers[id] && (id!=4 || mask==10) && (id!=14 || f==1);
                    uint expected=progress | ((canAdvance && correct) ? bit : 0u);
                    int expectedEnding=ending;
                    if ((expected & BothEndings)!=0u) expectedEnding=(expected & (1u<<16))!=0 ? 1 : 2;
                    if (after.solved!=expected || after.Ending!=expectedEnding ||
                        (after.seen & before.seen)!=before.seen || (after.solved & after.seen)!=after.solved ||
                        ((after.seen ^ before.seen) & ~bit)!=0 || (ending!=0 && !after.Equals(before)))
                        throw new Exception($"Unexpected result at solved={progress}, leaf={(Leaf)id}, input={input}, lamps={mask}, F={f}");
                    ++checks;
                }
            }
        }
        public static string Run() {
            states=edges=0; checks=0;
            if ((int)Leaf.Count!=23 || NightBook.ReadOnly!=-1) throw new Exception("Registry changed.");
            for(int id=0;id<23;id++) {
                Leaf leaf=(Leaf)id;
                var page=NightBook.Get(leaf);
                if (String.IsNullOrWhiteSpace(page.title) || String.IsNullOrWhiteSpace(page.body) ||
                    String.IsNullOrWhiteSpace(NightBook.Place(leaf)) || NightBook.Options(leaf)!=Options[id])
                    throw new Exception("Invalid page "+leaf);
            }
            // Cross product of the independent west/east prefixes. Each projected
            // solved state is tested with both minimal and maximal reading history.
            for(uint side=0;side<128;++side){
                uint records=(side&3u)|((side>>2)<<18);
                uint unfiled=SideRecords & ~records;
                for(int w=0;w<=6;++w) for(int e=0;e<=7;++e) {
                    uint progress=records | (((1u<<w)-1u)<<2) | (((1u<<e)-1u)<<8);
                    uint enabled=unfiled;
                    if(w<6)enabled|=1u<<(2+w);
                    if(e<7)enabled|=1u<<(8+e);
                    if(w==6&&e==7)enabled|=1u<<15;
                    TestState(progress,enabled);
                    if(w!=6||e!=7)continue;
                    uint ready=progress | (1u<<15);
                    TestState(ready,unfiled|BothEndings);
                    TestState(ready|(1u<<16),0);
                    TestState(ready|(1u<<17),0);
                }
            }
            if(states!=7552 || edges!=38336) throw new Exception("Incomplete state coverage.");
            return $"PASS 23 authored pages. Actual RoundState.Record matched {states} projected states and {edges} progress edges in {checks} calls.";
        }
    }
}
'@
Add-Type -TypeDefinition ($book + [Environment]::NewLine + $copy + [Environment]::NewLine + $harness)
[Alder.BookProjection]::Run()


