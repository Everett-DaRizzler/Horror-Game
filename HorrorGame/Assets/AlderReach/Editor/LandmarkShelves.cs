using UnityEngine;
using UnityEditor;
using static Alder.Kit;

namespace Alder
{
    // Correct pre-existing Craft meshes without regenerating the other office fittings.
    public static class LandmarkShelves
    {
        public static void Build(Transform root)
        {
            var oldTop=Builder.World(9,V(.163f,1.017f,-4.712f));
            var newTop=Builder.World(9,V(.362f,1.017f,-4.409f));
            foreach(var box in Object.FindObjectsByType<BoxCollider>())
            {
                if(box.gameObject.scene!=root.gameObject.scene||box.name!="10 • Rear worktop")continue;
                var top=box.transform;
                if((top.position-oldTop).sqrMagnitude>.0001f)continue; // already facing the room
                foreach(var rack in top.parent.GetComponentsInChildren<MeshFilter>())
                {
                    if(rack.name!="10 • District office / pigeonholes, maintenance and field kit")continue;
                    // The entire assembly has its own renderer and separate box. Rotate
                    // as a pair about the midpoint, leaving the shared mesh intact.
                    rack.transform.RotateAround((oldTop+newTop)*.5f,Vector3.up,180);
                    top.SetPositionAndRotation(newTop,Quaternion.Euler(0,Builder.headings[9]+180,0));
                    EditorUtility.SetDirty(rack.transform);
                    EditorUtility.SetDirty(top);
                    Builder.Status("Ranger office • turned file rack and worktop toward the room.");
                    break;
                }
            }
        }
    }
}
