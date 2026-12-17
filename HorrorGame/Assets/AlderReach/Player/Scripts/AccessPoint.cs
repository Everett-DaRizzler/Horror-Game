using UnityEngine;

namespace Alder
{
    // The index is baked into the equipped scene, so it is independent of
    // object discovery order or the current level of detail on either peer.
    [DisallowMultipleComponent]
    public sealed class AccessPoint : MonoBehaviour
    {
        public enum Kind { Door, Lamp, Car }
        public Kind kind;
        public string label;
        public int index,finish;
        public bool locked, startsOn;
        [Tooltip("The rocker still moves but the fixture has no power.")]
        public bool fault;
        public float swing=-92, width=1, seatHeight;
        public Transform toggle;
        internal EntryAudio closingSound;
        public Light fixture;
        public bool Changed { get; private set; }
        public bool On => startsOn != Changed;
        float travel;
        public Vector3 Centre => kind == Kind.Door ? transform.TransformPoint(
            new Vector3(-Mathf.Sign(swing)*width*.5f,1.08f,0)) : transform.position;

        public string Hint(int side)
        {
            if (locked) return label+"   ·   Locked";
            if (kind == Kind.Lamp && fault && Changed) return "Test switch  ·  "+label+"  ·  No power";
            if (kind == Kind.Lamp) return (On?"Switch off  ·  ":"Switch on  ·  ")+label;
            if (kind == Kind.Car) return (side<0?"Take driver's seat  ·  ":"Take passenger seat  ·  ")+label;
            return (On?"Close  ·  ":"Open  ·  ")+label;
        }
        void Awake() { Apply(false,true); }

        public void Apply(bool changed,bool immediate=false)
        {
            Changed=changed && !locked;
            if(immediate || On) closingSound=null;
            if (kind == Kind.Lamp)
            {
                fixture.enabled=On&&!fault;
                if (toggle) toggle.localRotation=Quaternion.Euler(On?24:-24,0,0);
            }
            if (kind == Kind.Door && immediate)
            {
                travel=On?1:0;
                Rotate();
            }
            enabled=kind == Kind.Door && travel != (On?1:0);
        }

        void Rotate() => transform.localRotation=Quaternion.Euler(0,swing*Mathf.SmoothStep(0,1,travel),0);
        void Update()
        {
            // Hold the moving leaf short of a player's body. A partner cannot
            // close the door through the other walker in a narrow doorway.
            float target=On?1:0;
            float next=Mathf.MoveTowards(travel,target,Time.deltaTime/.63f);
            if (Blocked(next)) return;
            travel=next;
            Rotate();
            if (travel==target)
            {
                enabled=false;
                if(!On && closingSound)
                    closingSound.Shut(this);
                closingSound=null;
            }
        }
        bool Blocked(float next)
        {
            var hinge=transform.parent;
            var near=Quaternion.Inverse(Quaternion.Euler(0,swing*Mathf.SmoothStep(0,1,next),0));
            foreach (var avatar in ReachPlayer.Walkers)
            {
                if (!avatar || avatar.Seated || !avatar.gameObject.activeInHierarchy) continue;
                var point=avatar.transform.position;
                var delta=point-transform.position;
                if (delta.y < -1.76f || delta.y>2.06f || delta.sqrMagnitude>9) continue;
                Vector3 p=near*hinge.InverseTransformPoint(point);
                p.x*=-Mathf.Sign(swing);
                if(p.x<-.29f || p.x>width+.29f || Mathf.Abs(p.z)>.31f) continue;
                if(Mathf.Abs(p.z)<Mathf.Abs(transform.InverseTransformPoint(point).z))return true;
            }
            return false;
        }

        public bool CanBoard(Vector3 origin,int side)
        {
            var local=transform.InverseTransformPoint(origin);
            return local.x*side>=.66f && Mathf.Abs(local.x)<=3.61f && Mathf.Abs(local.z)<=2.30f &&
                Mathf.Abs(local.y-1.4f)<=1.64f;
        }

        public Vector3 Seat(int side) => transform.TransformPoint(.403f*side,seatHeight-1.692f,-.012f);
        public bool TryExit(int side, out Vector3 safe)
        {
            // Test nearby footholds on the preferred side, then the far door.
            // The first capsule that fits wins. Never move onto a car or fence.
            for(int pass=0;pass<2;pass++)
            for(int j=0;j<7;j++)
            {
                float z=.16f+((j+1)/2)*.47f*(j%2==0?1:-1);
                var p=transform.TransformPoint((pass==0?side:-side)*1.47f,1.08f,z);
                if(!Physics.Raycast(p,Vector3.down,out var h,1.98f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) ||
                    h.normal.y<.72f || Mathf.Abs(h.point.y-transform.position.y)>.46f)continue;
                safe=h.point+Vector3.up*.05f;
                if(Physics.CheckCapsule(safe+Vector3.up*.30f,safe+Vector3.up*1.51f,.296f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                bool occupied=false;
                foreach (var walker in ReachPlayer.Walkers)
                    if (walker && !walker.Seated && walker.gameObject.activeInHierarchy &&
                        (safe-walker.transform.position).sqrMagnitude<.45f) occupied=true;
                if(!occupied)return true;
            }
            safe=default;
            return false;
        }
    }
}

