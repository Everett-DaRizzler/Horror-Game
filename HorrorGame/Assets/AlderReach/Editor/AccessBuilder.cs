using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using static Alder.Kit;
using Object=UnityEngine.Object;

namespace Alder
{
    public static class AccessBuilder
    {
        static Transform Anchor(string label,Vector3 at,float yaw)
        {
            var t=new GameObject(label).transform;
            t.SetParent(Kit.parent,false);
            t.localPosition=local.MultiplyPoint3x4(at);
            t.localRotation=local.rotation*Quaternion.Euler(0,yaw,0);
            return t;
        }

        // These registrations never disturb the current Kit batch. The fittings
        // get their own local mesh and hinge in Fit, after the shell is complete.
        public static void Door(string address,Vector3 bottomCentre,float width,float height,
            float yaw=0,bool locked=false,int style=0,bool rightHinge=false)
        {
            if(width<.64f||height<1.74f)throw new ArgumentException("Small doorway at "+address);
            var frame=Anchor("Opening  /  "+address,bottomCentre,yaw);
            int sign=rightHinge?-1:1;
            frame.localPosition-=frame.localRotation*V(sign*(width*.5f-.008f),0,0);
            var leaf=new GameObject("Door  /  "+address).transform;
            leaf.SetParent(frame,false);
            var access=leaf.gameObject.AddComponent<AccessPoint>();
            access.kind=AccessPoint.Kind.Door;access.label=address;access.locked=locked;
            access.swing=-sign*92;access.width=width-.016f;
            var shape=leaf.gameObject.AddComponent<BoxCollider>();
            shape.size=V(access.width,height-.019f,.056f);
            shape.center=V(sign*access.width*.5f,height*.5f+.003f,0);
            access.finish=style;
        }

        public static void Switch(string label,Vector3 centre,float yaw,Light light)
        {
            if(!light)throw new ArgumentNullException(nameof(light));
            var plate=Anchor("Switch  /  "+label,centre,yaw);
            var access=plate.gameObject.AddComponent<AccessPoint>();
            access.kind=AccessPoint.Kind.Lamp;access.label=label;
            access.fixture=light;access.startsOn=light.enabled;
            var c=plate.gameObject.AddComponent<BoxCollider>();
            c.center=V(0,0,-.012f);c.size=V(.114f,.162f,.044f);
        }

        static void Plate(AccessPoint point)
        {
            parent=point.transform;Group("Bakelite  /  cover and fasteners");
            var ivory=M("d9d0b7","plain",.43f);
            var black=M("262521","plain",.24f);
            Box(V(0,0,-.005f),V(.078f,.125f,.014f),ivory);
            Box(V(0,0,-.013f),V(.07f,.117f,.005f),ivory);
            Box(V(0,0,-.016f),V(.023f,.041f,.003f),black);
            foreach(int i in new[]{-1,1})
            {
                Rod(V(0,i*.044f,-.015f),V(0,i*.044f,-.017f),.0036f,M("948c75","metal",.57f,.6f));
                Box(V(0,i*.044f,-.0173f),V(.005f,.0008f,.0008f),black,V(0,0,i*12));
            }
            Flush(false);Group("Toggle");
            Box(V(0,0,-.012f),V(.014f,.016f,.026f),ivory);
            var toggle=Flush(false).transform;
            toggle.localPosition=V(0,0,-.017f);point.toggle=toggle;
            toggle.localRotation=Quaternion.Euler(point.startsOn?24:-24,0,0);
        }

        static void Panelled(AccessPoint point)
        {
            parent=point.transform;
            var box=point.GetComponent<BoxCollider>();
            float w=box.size.x,h=box.size.y;
            int hand=point.swing<0?1:-1;
            bool steel=point.finish==1,glass=point.finish==2;
            string[] colours={"435951","784f3a","495866","b1a78f","755244","44605d","816047","64635a"};
            int seed=0;
            foreach(char c in point.label)seed=unchecked(seed*31+c);
            var skin=M(steel?"546462":colours[seed&7],steel?"metal":"wood",steel?.54f:.37f,steel?.44f:0);
            var edge=M(steel?"3b4340":"514031",steel?"metal":"wood",.43f);
            var brass=M(steel?"b5b7b1":"b79554","metal",.62f,.68f);
            var dull=M(steel?"6c7572":"7c6037","metal",.48f,.57f);
            var dark=M("191e1e","plain",.39f);
            Group("Stiles, rails, brass lockset and hinge pins");
            Push(V(hand*w*.5f,.013f,0));
            // Mortise-and-tenon frame, two recessed fields and individual stops.
            foreach(int s in new[]{-1,1}) Box(V(s*(w*.5f-.060f),h*.5f,0),V(.12f,h,.052f),skin);
            float mid=1.01f;
            Box(V(0,.083f,0),V(w-.24f,.166f,.052f),skin);
            Box(V(0,mid,0),V(w-.24f,.139f,.052f),skin);
            Box(V(0,h-.058f,0),V(w-.24f,.116f,.052f),skin);
            for(int row=0;row<2;row++)
            {
                float lo=row==0?.166f:mid+.0695f,hi=row==0?mid-.0695f:h-.116f;
                float y=(lo+hi)*.5f;
                bool pane=row==1&&glass;
                Box(V(0,y,0),V(w-.24f,hi-lo,pane?.009f:.033f),pane?Glass("a9b6a9",.23f):skin);
                foreach(int s in new[]{-1,1})
                {
                    foreach(int side in new[]{-1,1})
                    {
                        Box(V(side*(w*.5f-.132f),y,s*.021f),V(.024f,hi-lo,.013f),edge);
                        Box(V(0,y+side*((hi-lo)*.5f-.012f),s*.021f),V(w-.28f,.024f,.013f),edge);
                    }
                    if(!steel&&!pane) Box(V(0,y,s*.018f),V(w-.312f,hi-lo-.071f,.009f),skin);
                }
                if(pane)
                {
                    Box(V(0,y,0),V(.027f,hi-lo,.038f),skin);
                    Box(V(0,y,0),V(w-.26f,.029f,.038f),skin);
                }
            }
            for(int i=0;i<3;i++)
            {
                float y=i==0?.23f:i==1?h*.5f:h-.183f;
                float x=-hand*w*.5f;
                Rod(V(x,y-.057f,.028f),V(x,y+.057f,.028f),.009f,brass,12);
                for(int k=0;k<4;k++)
                    Rod(V(x,y-.055f+.027f*k,.028f),V(x,y-.034f+.027f*k,.028f),.0105f,dull,12);
            }
            foreach(int s in new[]{-1,1})
            {
                float x=hand*(w*.5f-.075f);
                Box(V(x,.984f,s*.028f),V(.053f,.179f,.007f),dull);
                void Disc(float y,float z,float r,float depth,Material mat)=>
                    Rod(V(x,y,s*z),V(x,y,s*(z+depth)),r,mat,16);
                Disc(mid,.031f,.034f,.009f,brass);
                Disc(mid,.037f,.016f,.051f,dull);
                Disc(.95f,.031f,.018f,.009f,brass);
                Box(V(x,.95f,s*.041f),V(.003f,.016f,.003f),dark);
                if(steel)Rod(V(x,mid,s*.086f),V(x-hand*.122f,mid-.012f,s*.086f),.0125f,brass,12);
                else Ball(V(x,mid,s*.082f),V(.057f,.057f,.054f),brass);
                foreach(float y in new[]{.91f,1.056f})Disc(y,.031f,.0035f,.003f,brass);
                if(steel)Box(V(0,.091f,s*.027f),V(w-.053f,.134f,.004f),dull);
            }
            Box(V(hand*w*.5f,mid,0),V(.003f,.16f,.022f),brass);
            Pop();Flush(false);
        }

        public static void Fit(Transform unused)
        {
            var prev=parent;
            local=Matrix4x4.identity;
            foreach(var a in Object.FindObjectsByType<AccessPoint>())
            {
                if(a.kind==AccessPoint.Kind.Car||a.transform.childCount>0)continue;
                if(a.kind==AccessPoint.Kind.Lamp)Plate(a);else Panelled(a);
            }
            parent=prev;
            var game=Object.FindAnyObjectByType<AlderGame>();
            var entries=SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(root=>root.GetComponentsInChildren<AccessPoint>()).ToArray();
            if(entries.Length>512)throw new InvalidOperationException("World state exceeds 512 entries");
            game.access=entries;
            for(int i=0;i<entries.Length;i++)entries[i].index=i;
            EditorUtility.SetDirty(game);
            Physics.SyncTransforms();
            Builder.Status("Installed "+string.Join(", ",entries.GroupBy(a=>a.kind).Select(k=>k.Key+" "+k.Count())));
        }
    }
}