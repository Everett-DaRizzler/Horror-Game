using UnityEngine;
using static Alder.Kit;

namespace Alder
{
    // The service leaves are already modeled as part of the wall batches.
    // Add a lock contact just in front of each surface; never duplicate its metalwork.
    public static class SecondaryEntries
    {
        public static void Build(Transform root)
        {
            const string groupName="Service entrances • fixed shutters";
            if(!root)throw new System.ArgumentNullException(nameof(root));
            if(root.Find(groupName))return;
            var group=new GameObject(groupName).transform;
            group.SetParent(root,false);

            void Locked(string name,int site,Vector3 centre,float yaw,float width,float height,float latchX)
            {
                Vector3 world=Builder.World(site,centre);
                var facing=Quaternion.Euler(0,Builder.headings[site]+yaw,0);
                var anchor=new GameObject("Opening  /  "+name).transform;
                anchor.SetParent(group,false);
                anchor.SetPositionAndRotation(world-facing*V(width*.5f,0,0),facing);
                var leaf=new GameObject("Door  /  "+name).transform;
                leaf.SetParent(anchor,false);
                var point=leaf.gameObject.AddComponent<AccessPoint>();
                point.kind=AccessPoint.Kind.Door;
                point.label=name;point.locked=true;point.width=width;point.swing=-92;
                var box=leaf.gameObject.AddComponent<BoxCollider>();
                box.center=V(width*.5f,height*.5f,0);
                box.size=V(width,height,.068f);
                // A surveyed latch also indicates that the fitted model already exists.
                var latch=new GameObject("Existing hardware").transform;
                latch.SetParent(leaf,false);
                latch.localPosition=V(width*.5f+latchX,height>2.3f?.235f:1.015f,-.039f);
            }

            Locked("Hall service entrance",3,V(-3.687f,.16f,14.291f),180,1.172f,2.199f,.471f);
            int bay=0;
            foreach(int span in new[]{1,5,8})
            {
                float z=34.63f-27.371f+span*6.083f;
                Locked("Mill loading bay "+(++bay),6,V(22.454f,.03f,z),-90,3.548f,3.65f,0);
            }
            Locked("Market staff entrance",0,V(16.579f,.136f,1.687f),0,1.029f,2.155f,.409f);
            Locked("Market receiving bay",0,V(21.916f,.131f,21.656f),-90,2.947f,2.364f,0);
            Physics.SyncTransforms();
            Builder.Status("Fitted six lock contacts to existing service and receiving doors.");
        }
    }
}

