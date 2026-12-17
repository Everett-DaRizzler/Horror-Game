using UnityEngine;
using static Alder.Kit;
using static Alder.RidgeCourse;
using static UnityEngine.Mathf;

namespace Alder
{
    public sealed partial class RidgeBuilder
    {
        Material brush;

        void FindShrubs()
        {
            var stand=Object.FindAnyObjectByType<WoodStand>();
            if(!stand||!stand.inventory)return;
            foreach(var item in stand.inventory.models)
                foreach(var material in item.surfaces)
                    if(material&&material.name.Contains("windward spray")){brush=material;return;}
        }

        // Rock lenses projecting from the rim. The underside is closed wherever
        // a broken end overhangs the wall. Each shoulder shares the collision mesh.
        static void Lens(Geometry g,Section s,int i)
        {
            float size=.45f+1.14f*Hash(i,219);
            float extension=.77f+Hash(i,816)*.74f;
            float rise=size*(.24f+.57f*Hash(i,357));
            float moss=.34f+Hash(i,116)*.61f;
            var tangent=V(s.across.z,0,-s.across.x);
            var centre=s.At(1.72f,s.high-.15f)+tangent*(Hash(i,320)-.5f)*.63f;
            float phase=Hash(i,237)*PI;
            int start=g.pos.Count;
            Vector3 low=centre-Vector3.up*(1.52f*size+.53f);
            Vector3 top=centre+Vector3.up*rise;
            g.Put(low,0,0,Rock(.72f,.12f,.19f));
            g.Put(top,.51f,.83f,Rock(.41f,moss,.089f));
            const int sides=6;
            for(int j=0;j<sides;j++){
                float a=phase+(j+.23f*Hash(i,j+502))*(2*PI/sides);
                float x=Cos(a)*(1.13f+.54f*Hash(i,j+627))*size;
                float z=Sin(a)*extension*(.66f+.52f*Hash(i,j+201))*size;
                var dir=tangent*x+s.across*z;
                float worn=.42f+.5f*Hash(i,j+721);
                var p=centre+dir-Vector3.up*(size*worn);
                var q=centre+dir*(.61f+.38f*Hash(i,j+742))+Vector3.up*(rise*(.13f+.73f*Hash(i,j+304)));
                g.Put(p,x*.38f+.5f,.21f-.31f*worn+.18f*z,Rock(.79f,.12f+.18f*worn,.091f));
                g.Put(q,x*.34f+.5f,.76f+.28f*z,Rock(.48f,.72f*moss,.103f));
            }
            for(int j=0;j<sides;j++){
                int a=start+2+j*2,b=start+2+(j+1)%sides*2;
                g.Tri(start,a,b);g.Tri(a,a+1,b);g.Tri(b,a+1,b+1);g.Tri(start+1,b+1,a+1);
            }
        }

        void Heath(Geometry g,Section s,int i,bool onRock)
        {
            var foot=s.At(1.68f,s.high-(onRock?.12f:.43f));
            float breadth=.78f+Hash(i,571)*1.67f;
            float height=breadth*(.53f+.54f*Hash(i,391));
            float spin=Hash(i,841)*PI;
            int tile=Hash(i,11)<.43f?0:Hash(i,72)<.72f?1:3;
            float u=.002f+tile%2*.5f,v=.002f+tile/2*.5f;
            for(int j=0;j<5;j++){
                float a=spin+j*2.39996f;
                float reach=.44f+Hash(i,j+298)*.46f;
                var wing=V(-Sin(a),0,Cos(a))*breadth*.43f;
                var tip=foot+V(Cos(a),0,Sin(a))*reach*breadth*.77f+
                    Vector3.up*(height*(1.48f-reach)+.24f)-s.across*(.31f*breadth);
                int k=g.pos.Count;
                g.Card(foot-wing*.54f,foot+wing*.54f,tip+wing,tip-wing,true);
                g.uv[k]=new Vector2(u,v);g.uv[k+1]=new Vector2(u+.496f,v);
                g.uv[k+2]=new Vector2(u+.496f,v+.496f);g.uv[k+3]=new Vector2(u,v+.496f);
            }
        }

        void CrownBreaks(Geometry g,Geometry plants,int from,int to)
        {
            for(int i=from;i<to;i++){
                var s=course.sections[i];
                float clump=Band(i,584,917);
                bool stone=Hash(i,963)<.21f+.53f*clump;
                if(stone){Lens(g,s,i);boulders++;}
                if(brush&&s.mouth<.4f&&Hash(i,731)<.21f+.66f*Band(i,331,717))Heath(plants,s,i,stone);
            }
        }
    }
}