using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using static Alder.WoodInventory;

namespace Alder
{
    // Host only, main thread. One route per walker. Physics scratch space and the
    // survey of the loaded valley are shared, with no scene objects added.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class StalkerPath
    {
        // The roadside ditch is up to .41 m below the walk. The raised truss
        // foot is .349 m above the driving surface. Keep both the foot probe
        // and the bottom of the body sweep clear of a single such riser.
        const float Radius=.285f, Height=2.65f, Step=.48f, Skin=.012f;
        const int Layers=Physics.DefaultRaycastLayers;
        const QueryTriggerInteraction Ignore=QueryTriggerInteraction.Ignore;
        static readonly Vector3 Low=Vector3.up*(Step+Radius), High=Vector3.up*(Height-Radius);

        sealed class Survey
        {
            public readonly Scene scene=SceneManager.GetActiveScene();
            public readonly RiverFlow[] water=UnityEngine.Object.FindObjectsByType<RiverFlow>();
            public readonly WoodInventory wood;
            public Collider market;
            public readonly HashSet<Transform> civic=new HashSet<Transform>();
            public readonly Dictionary<Collider,bool> grades=new Dictionary<Collider,bool>();
            public readonly RaycastHit[] hits=new RaycastHit[24];
            public readonly Collider[] contacts=new Collider[24];

            public Survey()
            {
                var stand=UnityEngine.Object.FindAnyObjectByType<WoodStand>();
                if(!stand)return;
                wood=stand.inventory;
                if(stand.ground!=null)foreach(var c in stand.ground)if(c)grades[c]=true;
            }
        }
        static Survey map;
        // Only the house being entered supplies its deck and steps. A shorter
        // capsule fits below its lintels. Field probes stay strictly outdoors.
        Transform dwelling;
        public void RouteThrough(Transform home,bool civic=false){
            if(civic&&home){Prepare();map.civic.Add(home);}
            if(home==dwelling)return;
            dwelling=home;Reset();
        }
        static bool Landing(Collider c,Transform home,float y){
            if(!home)return false;
            float rise=y-home.position.y;
            // The municipal sites use combined meshes for exterior walk,
            // sill and interior slab. Only admit their walkable elevation band.
            if(map.civic.Contains(home))return rise>=-.84f&&rise<=.17f;
            return c.transform==home&&rise<=.43f&&rise>=-.13f;
        }
        public static bool VaultClear(Vector3 start,Vector3 end,Collider facade){
            Prepare();
            var dir=end-start;
            int count=Physics.CapsuleCastNonAlloc(start+Vector3.up*.31f,start+Vector3.up*.94f,.29f,
                dir.normalized,map.hits,dir.magnitude,Layers,Ignore);
            if(count==map.hits.Length||Timber(start,end,.3f,1.24f))return false;
            for(int i=0;i<count;i++)if(map.hits[i].collider!=facade&&Solid(map.hits[i].collider))return false;
            return true;
        }
        public static bool IndoorFooting(Transform home,Vector3 start,out Vector3 feet){
            Prepare();
            return Land(start,.54f,.76f,out feet,home);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Unload()=>map=null;

        public static void Prepare()
        {
            if(map==null||map.scene!=SceneManager.GetActiveScene())map=new Survey();
        }

        // Town structures, furniture and vehicles share the ground's collision
        // layer. Only authored outdoor grades can support the creature, including
        // the two spans and their approaches. A separate traversal profile admits the active house.
        static bool Outdoor(Collider c)
        {
            if(map.grades.TryGetValue(c,out bool allowed))return allowed;
            string name=c.name;
            if(name=="River Road | Alder Market masonry and storefront")map.market=c;
            allowed=name.StartsWith("Watershed ",StringComparison.Ordinal)||
                name.EndsWith("wearing course",StringComparison.Ordinal)||
                name.StartsWith("Main street ",StringComparison.Ordinal)||
                name.StartsWith("Flood terrace",StringComparison.Ordinal)||
                name.StartsWith("Footfall ",StringComparison.Ordinal)||
                name.StartsWith("Footing   /",StringComparison.Ordinal)||
                name.StartsWith("River bridge ",StringComparison.Ordinal)||
                name.StartsWith("03 / River span ",StringComparison.Ordinal)||
                name.StartsWith("03 / Water stains",StringComparison.Ordinal)||
                name.Contains("Fern Creek / sawn deck")||name.Contains("Graded ravine")||
                name.Contains("walk-out transition")||name.Contains("Civic grounds")||
                name=="Mill apron"||name=="07 / Yard runoff and sawdust"||
                name=="Delivery apron"||name=="Service lane taper"||name=="Residential / paths and aprons"||
                name=="River Road | stormwater inlets, leaf fall and litter";
            map.grades[c]=allowed;
            return allowed;
        }

        // WoodStand only instantiates contacts near the local camera. Decode the
        // exact same packed stems for the host, including a distant partner's view.
        // Soft plants, crown sprites and local floating twigs are passable.
        struct Stems
        {
            readonly int left,right,last;
            int x,z,j,end;
            public Stems(Vector3 a,Vector3 b,float margin)
            {
                left=Bin(Min(a.x,b.x)-margin);right=Bin(Max(a.x,b.x)+margin);
                x=left-1;z=Bin(Min(a.z,b.z)-margin);last=Bin(Max(a.z,b.z)+margin);
                j=end=0;
            }
            public bool Next(out Vector3 p,out float radius,out float height)
            {
                var bank=map.wood;
                while(j==end){
                    if(++x>right){x=left;z++;}
                    if(z>last||!bank){p=default;radius=height=0;return false;}
                    int cell=Address(x,z);
                    j=bank.index[cell];end=bank.index[cell+1];
                }
                byte[] src=bank.data;
                p=new Vector3(x*CellSize-WoodInventory.Half+Read(src,j)/2048f,Y(src,j+4),
                    z*CellSize-WoodInventory.Half+Read(src,j+2)/2048f);
                float h=src[j+6]/6f;
                height=Min(9,h*.82f)+.13f;
                radius=Max(.074f,bank.trees[src[j+7]].radius*h*.05f*(.72f+src[j+9]*(.62f/255f)));
                j+=Stride;
                return true;
            }
        }

        static bool Timber(Vector3 a,Vector3 b,float width,float height)
        {
            var d=b-a;
            float inv=1f/Max(.000001f,d.x*d.x+d.z*d.z);
            var trees=new Stems(a,b,2+width);
            while(trees.Next(out var p,out float r,out float h)){
                float x=p.x-a.x,z=p.z-a.z;
                float t=Clamp01((x*d.x+z*d.z)*inv);
                x-=t*d.x;z-=t*d.z;r+=width;
                if(x*x+z*z>=r*r)continue;
                float y=a.y+t*d.y-p.y;
                if(y<h&&y+height>-.69f)return true;
            }
            return false;
        }

        // Prefer the nearest mature stem with a valid landing on its far side.
        public static bool TreeCover(Vector3 eye,Vector3 near,float radius,out Vector3 grounded)
        {
            Prepare();
            grounded=default;
            var trees=new Stems(near,near,radius+2);
            float best=radius*radius;
            bool found=false;
            while(trees.Next(out var p,out float r,out float h)){
                if(r<.21f||h<3)continue;
                var away=Flat(p-eye);
                if(away.sqrMagnitude<1)continue;
                var seed=p+away.normalized*(r+.54f);
                float score=Flat(seed-near).sqrMagnitude;
                if(score>=best||!Floor(seed,out var feet))continue;
                if(Clear(eye,feet+Vector3.up*2.28f))continue;
                grounded=feet;best=score;found=true;
            }
            return found;
        }

        static bool Solid(Collider c)=>c&&!(c is CharacterController)&&
            !(c is CapsuleCollider twig&&twig.radius<.087f&&twig.attachedRigidbody);

        static bool Blocked(int count)
        {
            if(count==map.hits.Length)return true;
            for(int i=0;i<count;i++)if(Solid(map.hits[i].collider))return true;
            return false;
        }

        public static bool Clear(Vector3 eye,Vector3 point)
        {
            Prepare();
            var d=point-eye;
            float distance=d.magnitude;
            if(distance<.001f)return true;
            return !Blocked(Physics.RaycastNonAlloc(eye,d/distance,map.hits,distance,Layers,Ignore))&&
                   !Timber(eye,point,0,0);
        }

        public static bool Floor(Vector3 seed,out Vector3 grounded)
        {
            Prepare();
            return Land(seed,1.35f,3.5f,out grounded)&&!Timber(grounded,grounded,Radius,Height);
        }

        static bool Down(Vector3 origin,float reach,out RaycastHit floor)
        {
            floor=default;
            int count=Physics.RaycastNonAlloc(origin,Vector3.down,map.hits,reach,Layers,Ignore);
            if(count==map.hits.Length)return false;
            float closest=float.MaxValue;
            for(int i=0;i<count;i++){
                var h=map.hits[i];
                if(h.distance>=closest||!Solid(h.collider))continue;
                floor=h;closest=h.distance;
            }
            return true;
        }

        static bool Support(Vector3 seed,float up,float down,out Vector3 feet,Transform home=null)
        {
            feet=default;
            var start=seed+Vector3.up*up;
            if(!Down(start,up+down,out var floor))return false;
            // Fern Creek's planks have 5 mm gaps. Require support on both sides
            // of a seam, on the same deck, without translating the walker.
            if(!floor.collider){
                var toe=new Vector3(.035f,0,.035f);
                if(!Down(start-toe,up+down,out floor)||!floor.collider||
                   !Down(start+toe,up+down,out var other)||floor.collider!=other.collider||
                   other.normal.y<.69f||Abs(floor.point.y-other.point.y)>.07f)return false;
            }
            if(floor.normal.y<.69f)return false;
            if(!Outdoor(floor.collider)&&!Landing(floor.collider,home,floor.point.y)){
                // Town.Market combines the exterior walk with the shop. The
                // higher tile floor and all other building surfaces stay closed.
                if(floor.collider!=map.market||seed.x<7.49f||seed.x>=9.90f||
                    floor.point.y>.15f)return false;
                // Inside the low canvas hem, individual gaps between the awning
                // braces can fit a standing body but have no exit at full height.
                // Reserve the hem and supports plus shoulder clearance. Leave the
                // pavement between the awning and the main walk open along X.
                if(seed.x>=8.39f-Radius&&seed.z>=3.03f-Radius&&seed.z<=23.07f+Radius)return false;
            }
            var p=new Vector3(seed.x,floor.point.y+Skin,seed.z);
            foreach(var river in map.water)
                if(river&&river.TryCurrent(p,out float depth,out _)&&depth>.41f)return false;
            feet=p;
            return true;
        }

        static bool Land(Vector3 seed,float up,float down,out Vector3 feet,Transform home=null)
        {
            if(!Support(seed,up,down,out feet,home))return false;
            int count=Physics.OverlapCapsuleNonAlloc(feet+Low,feet+(home?Vector3.up*(1.86f-Radius):High),Radius,map.contacts,Layers,Ignore);
            if(count==map.contacts.Length)return false;
            for(int i=0;i<count;i++)if(Solid(map.contacts[i]))return false;
            return true;
        }

        static Vector3 Flat(Vector3 d){d.y=0;return d;}

        static bool Sweep(Vector3 a,Vector3 b,Transform home=null)
        {
            if(Timber(a,b,Radius,Height))return false;
            var delta=b-a;
            float length=delta.magnitude;
            return length<.0001f||!Blocked(Physics.CapsuleCastNonAlloc(a+Low,a+(home?Vector3.up*(1.86f-Radius):High),Radius,
                delta/length,map.hits,length,Layers,Ignore));
        }

        static bool Probe(Vector3 a,Vector3 offset,out Vector3 b,Transform home=null)
        {
            float reach=Max(Step,offset.magnitude*1.06f)+Skin;
            return Land(a+offset,reach,reach,out b,home)&&Sweep(a,b,home);
        }

        // A diagonal link can clip a river bend or cut across a steep bank even
        // when both ends are dry. Check the intermediate grade before accepting.
        static bool Supported(Vector3 a,Vector3 b,float spacing,Transform home=null)
        {
            var d=b-a;
            int samples=CeilToInt(Flat(d).magnitude/spacing);
            for(int i=1;i<samples;i++)
                if(!Support(a+d*(i/(float)samples),Step,Step,out _,home))return false;
            return true;
        }

        // A long sweep can pass above low roadside clutter while the shorter
        // stride lands in it as the feet drop off the kerb. Require the actual
        // first landing on plan departure and again before cutting a corner.
        static bool TryStride(Vector3 a,Vector3 offset,out Vector3 b,Transform home=null)=>
            Probe(a,Vector3.ClampMagnitude(offset,.38f),out b,home)&&Supported(a,b,.13f,home);

        // A turn away from an obstacle must clear the whole capsule, not
        // just a ray at chest height. Include the first actual foot landing.
        internal static bool CanDepart(Vector3 start,Vector3 direction){
            Prepare();
            return TryStride(start,direction,out _)&&Probe(start,direction*1.12f,out var step)&&Supported(start,step,.13f);
        }

        // Incremental, weighted A* is only needed when the direct approach fails.
        // Use a local lattice aimed at the goal. Coordinates and costs remain fixed
        // until the search completes, even if its target is moving.
        const int HalfGrid=20, Side=HalfGrid*2+1, Centre=Side*Side/2;
        const int MaxVisits=360, PerCall=6;
        const float Pitch=.74f;
        struct Node
        {
            public Vector3 p;
            public float cost,score;
            public int parent;
            public byte state; // 0 unvisited, 1 frontier, 2 closed
        }
        readonly Node[] grid=new Node[Side*Side];
        readonly int[] open=new int[Side*Side];
        readonly Vector3[] route=new Vector3[MaxVisits+1];
        int frontier,visited,best,remaining;
        Vector3 origin,goalAtPlan,axis,side;
        float startDistance,bestDistance,lookAhead;
        bool careful;
        public bool Planning=>frontier>0;
        public bool Stalled {get;private set;}

        public void Reset(){frontier=remaining=0;lookAhead=0;Stalled=false;}

        void Begin(Vector3 feet,Vector3 goal,bool close)
        {
            Array.Clear(grid,0,grid.Length);
            origin=feet;goalAtPlan=goal;
            var forward=Flat(goal-feet);
            startDistance=bestDistance=forward.magnitude;
            axis=forward.normalized*(dwelling&&startDistance<6?.35f:Pitch);
            side=Vector3.Cross(Vector3.up,axis);
            visited=remaining=0;careful=close;
            best=open[0]=Centre;frontier=1;
            grid[Centre]=new Node{p=feet,state=1};
        }

        void Expand(int id)
        {
            var node=grid[id];
            for(int dz=1;dz>=-1;dz--)for(int dx=-1;dx<=1;dx++){
                int x=id%Side+dx,z=id/Side+dz;
                if(x<0||z<0||x>=Side||z>=Side)continue;
                int index=x+Side*z;
                ref Node child=ref grid[index];
                if(child.state==2)continue;
                float step=axis.magnitude*(dx*dz==0?1:1.414214f);
                if(child.state==1&&child.cost<=node.cost+step)continue;
                Vector3 p=origin+axis*(z-HalfGrid)+side*(x-HalfGrid);
                if(!Probe(node.p,Flat(p-node.p),out var next,dwelling))continue;
                float cost=node.cost+Vector3.Distance(next,node.p);
                if(child.state==1&&child.cost<=cost)continue;
                if(!Supported(node.p,next,careful?.13f:.53f,dwelling))continue;
                if(id==Centre&&!TryStride(node.p,Flat(next-node.p),out _,dwelling))continue;
                if(child.state==0)open[frontier++]=index;
                child=new Node{state=1,parent=id,p=next,cost=cost,
                    score=cost+1.55f*Flat(next-goalAtPlan).magnitude};
            }
        }

        void Search()
        {
            int limit=dwelling?(careful?6:12):(careful?PerCall/2:PerCall);
            for(int n=0;n<limit;n++){
                int pick=0;
                for(int i=1;i<frontier;i++)
                    if(grid[open[i]].score<grid[open[pick]].score)pick=i;
                int id=open[pick];
                open[pick]=open[--frontier];
                grid[id].state=2;
                float left=Flat(grid[id].p-goalAtPlan).magnitude;
                if(left<bestDistance){best=id;bestDistance=left;}
                bool finish=left<axis.magnitude*.82f||startDistance-left>=11f||++visited>=MaxVisits;
                if(!finish)Expand(id);
                if(!finish&&frontier>0)continue;
                frontier=0;
                if(startDistance-bestDistance<.26f){Stalled=true;return;}
                for(int i=best;i!=Centre;i=grid[i].parent)route[remaining++]=grid[i].p;
                Corner(origin);
                return;
            }
        }

        // Avoid following a visible zigzag between squares in the open. Only
        // round a bend when the body and continuous grade can both clear it.
        void Corner(Vector3 feet)
        {
            for(int count=Max(1,remaining-3);count<remaining;count++){
                var next=route[count-1];
                if(!Sweep(feet,next,dwelling)||!Supported(feet,next,careful?.13f:.25f,dwelling))continue;
                if(!TryStride(feet,Flat(next-feet),out _,dwelling))continue;
                remaining=count;
                return;
            }
        }

        // Rerun support, water and body checks on every actual stride. The planner
        // is advisory. A changed door or a gap between grid samples stops motion.
        public bool Advance(ref Vector3 feet,Vector3 goal,float budget,out Vector3 forward)
        {
            forward=default;
            if(budget<=0)return false;
            Prepare();
            // Moving targets can travel four metres before a long detour is
            // solved. Let the first stride clear the obstruction before replanning
            // unless the target has doubled back and the route is now irrelevant.
            if(Planning||remaining>0||Stalled){
                float drift=Flat(goalAtPlan-goal).sqrMagnitude;
                if(Stalled?drift>1f:drift>16f&&
                    (Vector3.Dot(axis,goal-feet)<=0||Flat(feet-origin).sqrMagnitude>1.44f))Reset();
            }
            if(Stalled)return false;
            if(Planning){
                Search();
                if(Planning||Stalled)return false;
            }
            var before=feet;
            for(int step=0;step<7&&budget>.0001f;step++){
                var direct=Flat(goal-feet);
                if(direct.sqrMagnitude<.0004f){Reset();break;}
                if(remaining>0&&Flat(route[remaining-1]-feet).sqrMagnitude<.0025f){
                    remaining--;
                    Corner(feet);
                }
                if(remaining==0&&lookAhead<=0&&direct.sqrMagnitude>1.44f){
                    lookAhead=.48f;
                    if(!Probe(feet,direct.normalized*1.12f,out _,dwelling)){Begin(feet,goal,false);break;}
                }
                var aim=remaining>0?Flat(route[remaining-1]-feet):direct;
                // Project a short, fixed stride instead of probing one frame
                // ahead. The root can climb over several frames without losing
                // horizontal momentum. Still check every 13 cm for water/gaps.
                if(!TryStride(feet,aim,out var hit,dwelling)){
                    if(careful&&remaining>0&&Flat(feet-origin).sqrMagnitude<.01f){Stalled=true;break;}
                    Begin(feet,goal,true);
                    break;
                }
                var next=Vector3.MoveTowards(feet,hit,budget);
                float traveled=Vector3.Distance(next,feet);
                budget-=traveled;
                lookAhead-=traveled;
                feet=next;
            }
            forward=Flat(feet-before).normalized;
            return forward.sqrMagnitude>.5f;
        }
    }
}
