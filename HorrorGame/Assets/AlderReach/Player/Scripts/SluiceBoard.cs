using System;
using System.Collections.Generic;
using System.Text;

namespace Alder
{
    // One independent attempt per reader. Only the host advances the shared
    // lock train, by replaying legal moves on a fresh copy of this instrument.
    internal sealed class SluiceBoard
    {
        public enum Instrument { Conduit, Measure, Trip, Strata, Prism, Load, Freight, Screen, Towers, Bell }
        public readonly Instrument Kind;
        public readonly int Id,Level,N,Rows;
        public readonly int[] Cells,Legend;
        public readonly bool[] Lit;
        public readonly string[] Margins;
        public readonly int CapacityA,CapacityB,Target;
        public int Left,Right,Total,GoalCount,ExitPort,BeamPort,Entry,Blank;
        public string Trace {get;private set;}="";
        public const int Limit=384;
        public bool Solved {get;private set;}
        readonly int[] start;
        readonly Random dice;
        string repair="";
        static readonly int[] schedule={
            0,1,2,3, 6,5,4,7, 9,8,2,4, 1,0,5,6, 3,7,8,9,
            5,2,0,9, 4,8,3,6, 7,1,9,5, 8,3,2,7, 6,4,1,0
        };
        public string Title=>Kind switch{
            Instrument.Conduit=>"Prime the manifold", Instrument.Measure=>"Balance the cisterns",
            Instrument.Trip=>"Trip the isolation bank",Instrument.Strata=>"Read the core sample",
            Instrument.Prism=>"Align the inspection beam",Instrument.Load=>"Trim the counterweight",
            Instrument.Freight=>"Reassemble the cage",Instrument.Screen=>"Clear the intake screen",
            Instrument.Towers=>"Survey the vents",_=>"Tune the bell rack"
        };
        public string Task=>Kind switch{
            Instrument.Conduit=>"Turn sections clockwise. Join every pipe to the inlet in the top left. No open ends.",
            Instrument.Measure=>$"Leave exactly {Target} litres in either tank. A pour stops when the source is empty or the other tank is full.",
            Instrument.Trip=>"Light all contacts. Each press reverses one contact and its immediate neighbours above, below and to both sides.",
            Instrument.Strata=>"Mark the dark veins. Edge numbers give the lengths of filled runs in order. Leave a gap between runs.",
            Instrument.Prism=>"Aim the ray from the left inlet into the marked outlet on the right. Turn a mirror to bend light at a right angle.",
            Instrument.Load=>$"Choose {GoalCount} weights totalling {Target} kg. Press a weight again to remove it.",
            Instrument.Freight=>"Slide a plate next to the gap into it. Restore numerical order across each row. Leave the gap bottom right.",
            Instrument.Screen=>"Seal the leaks. Place one seal per row and column, away from corrosion (X). Seals may never touch diagonally.",
            Instrument.Towers=>$"Set vent heights 1 to {N} once in each row and column. The numbers at the edges count visible vents. Taller vents hide shorter ones.",
            _=>"Bring every wheel to 0. A wheel advances one step, along with the wheel to its right. The last wheel turns alone."
        };
        public string Meter=>Kind switch{
            Instrument.Measure=>$"A   {Left} / {CapacityA} L       B   {Right} / {CapacityB} L",
            Instrument.Load=>$"{Total} kg   /   {Target} kg        {CountChosen()} of {GoalCount}",
            Instrument.Conduit=>$"{CountLit()} / {Cells.Length}   sections fed",
            Instrument.Trip=>$"{CountLit()} / {Cells.Length}   live contacts",
            Instrument.Bell=>$"Wheel range   0 to {Level+3}",
            Instrument.Prism=>"Amber inlet     /     white outlet",
            _=>Solved?"Interlock released":"Interlock engaged"
        };
        int CountLit(){int k=0;foreach(bool p in Lit)if(p)k++;return k;}
        int CountChosen(){int k=0;foreach(int p in Cells)if(p!=0)k++;return k;}
        public SluiceBoard(int id)
        {
            Id=id;int index=id%schedule.Length;
            Kind=(Instrument)schedule[index];
            int level=0;
            for(int i=0;i<index;i++)if(schedule[i]==(int)Kind)level++;
            Level=id>=40?3:level;
            dice=new Random(1731+id*379);
            N=Kind switch{
                Instrument.Measure=>2,Instrument.Freight=>3,Instrument.Load=>4,Instrument.Bell=>4+Level,
                Instrument.Towers=>Level<2?4:5,Instrument.Screen=>5+Level,
                Instrument.Trip=>3+Level, Instrument.Strata=>5+Level, _=>4+Level
            };
            Rows=Kind==Instrument.Measure?3:Kind==Instrument.Bell?1:Kind==Instrument.Load?2+Level:N;
            int size=Rows*N;
            Cells=new int[size];Legend=new int[size];Lit=new bool[size];Margins=new string[4*N];
            switch(Kind){
                case Instrument.Conduit: Pipes();break;
                case Instrument.Measure:
                    CapacityA=new[]{5,7,9,13}[Level];CapacityB=new[]{3,4,5,8}[Level];
                    Target=new[]{4,2,3,6}[Level];PourPlan();break;
                case Instrument.Trip:
                    Array.Fill(Cells,1);
                    var flips=Shuffle(size);
                    for(int i=0;i<size/2;i++){Pulse(flips[i]);Plan(flips[i]);}
                    if(Array.IndexOf(Cells,0)<0){Pulse(0);Plan(0);}
                    break;
                case Instrument.Strata:
                    for(int i=0;i<size;i++)if(dice.Next(10)<6||i==0){Legend[i]=1;Plan(i);}
                    for(int i=0;i<N;i++){
                        Margins[i]=Runs(Legend,i*N,1);
                        Margins[N+i]=Runs(Legend,i,N);
                    }
                    break;
                case Instrument.Prism: Mirrors();break;
                case Instrument.Load:
                    GoalCount=3+Level;
                    var weights=Shuffle(36);
                    var picks=Shuffle(size);
                    for(int i=0;i<size;i++)Legend[i]=weights[i]+3;
                    int kg=0;
                    for(int i=0;i<GoalCount;i++){Plan(picks[i]);kg+=Legend[picks[i]];}
                    Target=kg;break;
                case Instrument.Freight: SlidePlan();break;
                case Instrument.Screen:
                    int[] at;
                    do{at=Shuffle(N);}while(!Spaced(at));
                    for(int i=0;i<size;i++)if(dice.Next(100)<52)Legend[i]=1;
                    for(int y=0;y<N;y++){int k=y*N+at[y];Legend[k]=0;Plan(k);}
                    break;
                case Instrument.Towers:
                    var columns=Shuffle(N);var rows=Shuffle(N);
                    for(int i=0;i<size;i++){
                        int v=(columns[i%N]+rows[i/N])%N+1;
                        Legend[i]=v;
                        if(i>0&&dice.Next(10)<5-Level)Cells[i]=v;
                        else for(int d=0;d<v;d++)Plan(i);
                    }
                    for(int i=0;i<N;i++){
                        Margins[i]=Sight(Legend,i*N,1);
                        Margins[i+N]=Sight(Legend,i,N);
                        Margins[i+2*N]=Sight(Legend,i*N+N-1,-1);
                        Margins[i+3*N]=Sight(Legend,N*(N-1)+i,-N);
                    }
                    break;
                case Instrument.Bell:
                    for(int i=0;i<N;i++)Cells[i]=dice.Next(1,Level+4);
                    var trial=(int[])Cells.Clone();
                    for(int i=0;i<N;i++)while(trial[i]!=0){Ring(trial,i);Plan(i);}
                    break;
            }
            start=(int[])Cells.Clone();Evaluate();
        }
        void Plan(int i)=>repair+=(char)('!'+i);
        int[] Shuffle(int n){
            var a=new int[n];for(int i=0;i<n;i++){int j=dice.Next(i+1);a[i]=a[j];a[j]=i;}return a;
        }
        static bool Spaced(int[] a){for(int i=1;i<a.Length;i++)if(Math.Abs(a[i]-a[i-1])==1)return false;return true;}
        void Ring(int[] a,int i){
            a[i]=(a[i]+1)%(4+Level);
            if(i+1<N)a[i+1]=(a[i+1]+1)%(4+Level);
        }
        string Runs(int[] a,int i,int step){
            int run=0;var b=new StringBuilder();
            for(int x=0;x<=N;x++,i+=step){
                if(x<N&&a[i]!=0){run++;continue;}
                if(run>0){if(b.Length>0)b.Append(' ');b.Append(run);run=0;}
            }
            return b.Length==0?"0":b.ToString();
        }
        string Sight(int[] a,int i,int step){
            int high=0,count=0;
            for(int x=0;x<N;x++,i+=step)if(a[i]>high){count++;high=a[i];}
            return count.ToString();
        }
        static int Turn(int p)=>((p<<1)&15)|(p>>3);
        int Adjacent(int i,int dir)=>dir switch{
            0=>i<N?-1:i-N,1=>i%N==N-1?-1:i+1,2=>i>=Cells.Length-N?-1:i+N,_=>i%N==0?-1:i-1
        };
        void Pipes(){
            // Grow a connected tree, then rotate its bends and end caps.
            var q=new List<int>{0};Lit[0]=true;
            while(q.Count<Cells.Length){
                int a=q[dice.Next(q.Count)];
                var ds=Shuffle(4);
                foreach(int d in ds){
                    int b=Adjacent(a,d);if(b<0||Lit[b])continue;
                    Cells[a]|=1<<d;Cells[b]|=1<<(d^2);q.Add(b);Lit[b]=true;break;
                }
            }
            for(int i=0;i<Cells.Length;i++){
                int t=Cells[i];for(int k=dice.Next(4);k>0;k--)Cells[i]=Turn(Cells[i]);
                for(int v=Cells[i];v!=t;v=Turn(v))Plan(i);
            }
        }
        void Pulse(int i){
            Cells[i]^=1;for(int d=0;d<4;d++){int j=Adjacent(i,d);if(j>=0)Cells[j]^=1;}
        }
        void SlidePlan(){
            Blank=Cells.Length-1;for(int i=0;i<Blank;i++)Cells[i]=i+1;
            int prev=-1;
            for(int step=0;step<11+Level*10;step++){
                foreach(int dir in Shuffle(4)){
                    int next=Adjacent(Blank,dir);if(next<0||next==prev)continue;
                    prev=Blank;repair=(char)('!'+prev)+repair;
                    Cells[Blank]=Cells[next];Cells[next]=0;Blank=next;break;
                }
            }
        }
        void Pour(int d,ref int a,ref int b){
            int x;
            switch(d){
                case 0:a=CapacityA;break; case 1:b=CapacityB;break;
                case 2:x=Math.Min(a,CapacityB-b);a-=x;b+=x;break;
                case 3:x=Math.Min(b,CapacityA-a);a+=x;b-=x;break;
                case 4:a=0;break; case 5:b=0;break;
            }
        }
        void PourPlan(){
            var q=new Queue<(int,int,string)>();q.Enqueue((0,0,""));
            var visited=new HashSet<int>();
            while(q.Count>0){
                var (a,b,s)=q.Dequeue();
                if(!visited.Add(256*a+b))continue;
                if(a==Target||b==Target){repair=s;return;}
                for(int d=0;d<6;d++){int x=a,y=b;Pour(d,ref x,ref y);q.Enqueue((x,y,s+(char)('!'+d)));}
            }
        }
        void Mirrors(){
            // A series of periscopes cut into a row of silvered inspection ports.
            Entry=dice.Next(N);int row=Entry;
            for(int x=0;x<N-1;x++){
                int to=dice.Next(N-1);if(to>=row)to++;
                int bend=to>row?1:2;
                Legend[row*N+x]=Legend[to*N+x]=bend;row=to;
            }
            ExitPort=row;
            for(int i=0;i<Cells.Length;i++){
                if(Legend[i]==0)continue;
                Cells[i]=Legend[i];
                if(dice.Next(3)>0){Cells[i]=3-Cells[i];Plan(i);}
            }
            if(Ray()){
                int i=Entry*N;
                Cells[i]=3-Cells[i];Plan(i);repair="";
                for(int j=0;j<Cells.Length;j++)if(Cells[j]!=Legend[j])Plan(j);
            }
        }
        bool Ray(){
            Array.Clear(Lit,0,Lit.Length);int i=Entry*N,d=1;BeamPort=-1;
            for(int j=0;j<4*Cells.Length;j++){
                Lit[i]=true;
                if(Cells[i]==1)d=3-d;
                if(Cells[i]==2)d^=1;
                int next=Adjacent(i,d);
                if(next<0){if(d==1)BeamPort=i/N;return BeamPort==ExitPort;}
                i=next;
            }
            return false;
        }
        bool Flow(){
            Array.Clear(Lit,0,Lit.Length);
            int head=0,tail=1;Legend[0]=0;Lit[0]=true;
            while(head<tail){
                int i=Legend[head++];
                for(int d=0;d<4;d++){
                    int b=Adjacent(i,d);
                    if((Cells[i]&(1<<d))==0||b<0||Lit[b]||(Cells[b]&(1<<(d^2)))==0)continue;
                    Lit[b]=true;Legend[tail++]=b;
                }
            }
            return tail==Cells.Length;
        }
        bool Correct(){
            switch(Kind){
                case Instrument.Conduit:return Flow();
                case Instrument.Measure:return Left==Target||Right==Target;
                case Instrument.Trip:
                    for(int i=0;i<Cells.Length;i++)Lit[i]=Cells[i]!=0;
                    return CountLit()==Cells.Length;
                case Instrument.Strata:
                    for(int i=0;i<N;i++)if(Runs(Cells,i*N,1)!=Margins[i]||Runs(Cells,i,N)!=Margins[i+N])return false;
                    return true;
                case Instrument.Prism:return Ray();
                case Instrument.Load:
                    Total=0;for(int i=0;i<Cells.Length;i++)if(Cells[i]>0)Total+=Legend[i];
                    return Total==Target&&CountChosen()==GoalCount;
                case Instrument.Freight:
                    for(int i=0;i<Cells.Length-1;i++)if(Cells[i]!=i+1)return false;
                    return true;
                case Instrument.Screen:
                    for(int i=0;i<N;i++){
                        int r=0,c=0;
                        for(int j=0;j<N;j++){
                            int k=i*N+j;r+=Cells[k];c+=Cells[j*N+i];
                            if(i>0&&Cells[k]>0&&(j>0&&Cells[k-N-1]>0||j<N-1&&Cells[k-N+1]>0))return false;
                        }
                        if(r!=1||c!=1)return false;
                    }
                    return true;
                case Instrument.Towers:
                    for(int i=0;i<N;i++){
                        int a=0,b=0;
                        for(int j=0;j<N;j++){a|=1<<Cells[i*N+j];b|=1<<Cells[j*N+i];}
                        if(a!=(2<<N)-2||a!=b||Sight(Cells,i*N,1)!=Margins[i]||Sight(Cells,i,N)!=Margins[i+N]||
                           Sight(Cells,i*N+N-1,-1)!=Margins[i+N*2]||Sight(Cells,N*(N-1)+i,-N)!=Margins[i+N*3])return false;
                    }
                    return true;
                default:foreach(int v in Cells)if(v!=0)return false;return true;
            }
        }
        void Evaluate()=>Solved=Correct();
        public bool Fixed(int i)=>Kind switch{
            Instrument.Screen=>Legend[i]==1,
            Instrument.Prism=>Cells[i]==0,
            Instrument.Towers=>start[i]!=0,
            _=>false
        };
        public bool Press(int i){
            if(i<0||i>=Cells.Length||Solved||Trace.Length>=Limit||Fixed(i))return false;
            switch(Kind){
                case Instrument.Conduit:Cells[i]=Turn(Cells[i]);break;
                case Instrument.Measure:Pour(i,ref Left,ref Right);break;
                case Instrument.Trip:Pulse(i);break;
                case Instrument.Prism:Cells[i]=3-Cells[i];break;
                case Instrument.Freight:
                    if(Math.Abs(i%N-Blank%N)+Math.Abs(i/N-Blank/N)!=1)return false;
                    Cells[Blank]=Cells[i];Cells[i]=0;Blank=i;break;
                case Instrument.Towers:Cells[i]=(Cells[i]+1)%(N+1);break;
                case Instrument.Bell:Ring(Cells,i);break;
                default:Cells[i]^=1;break;
            }
            Trace+=(char)(i+'!');Evaluate();return true;
        }
        public void Reset(){
            Array.Copy(start,Cells,Cells.Length);Left=Right=0;
            if(Kind==Instrument.Freight)Blank=Array.IndexOf(Cells,0);
            Trace="";Evaluate();
        }
        public void Undo(){
            if(Trace.Length==0)return;
            string was=Trace;Reset();for(int j=0;j<was.Length-1;j++)Press(was[j]-'!');
        }
        // A maintenance card gives one move at a time and never sends an answer.
        public int Guidance=>!Solved&&repair.StartsWith(Trace,StringComparison.Ordinal)&&Trace.Length<repair.Length?repair[Trace.Length]-'!':-1;
        public bool Validate(string proof){
            if(string.IsNullOrEmpty(proof)||proof.Length>Limit)return false;
            Reset();foreach(var c in proof)if(!Press(c-'!'))return false;
            return Solved;
        }
    }
}
