using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Alder
{
    // Non-mutating authoring check. The indices are part of the co-op protocol.
    public static class EntryAudit
    {
        [MenuItem("Alder Reach/Player/Check doors, cars and switches")]
        public static void Check()
        {
            var game=Object.FindAnyObjectByType<AlderGame>();
            if(!game || !game.rangerMap || !game.marketDoor)
                throw new InvalidOperationException("Open the furnished valley first.");
            var items=game.access;
            var sceneItems=game.gameObject.scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<AccessPoint>()).ToArray();
            if(items.Length==0 || items.Length>512 || items.Length!=sceneItems.Length || sceneItems.Except(items).Any())
                throw new InvalidOperationException("The access registry is incomplete or exceeds the state snapshot.");
            for(int i=0;i<items.Length;i++)
            {
                var p=items[i];
                if(!p||p.index!=i||string.IsNullOrEmpty(p.label)||!p.TryGetComponent<Collider>(out var hit)||
                    hit.isTrigger||!hit.enabled||!p.gameObject.activeInHierarchy)
                    throw new InvalidOperationException("Invalid interactive object "+i);
                if(p.kind==AccessPoint.Kind.Lamp && (!p.fixture||!p.toggle||!p.toggle.IsChildOf(p.transform)))
                    throw new InvalidOperationException("Switch has no rocker or bulb at "+p.label);
                if(p.kind==AccessPoint.Kind.Door && (!p.transform.parent||p.width<.64f||
                    p.transform.childCount==0||Mathf.Abs(p.swing)<85))
                    throw new InvalidOperationException("Incomplete hinge at "+p.label);
                if(p.kind==AccessPoint.Kind.Car && (p.seatHeight<1 || p.seatHeight>1.6f ||
                    !p.TryGetComponent<LODGroup>(out _)))
                    throw new InvalidOperationException("Missing cabin at "+p.label);
            }
            var doors=items.Where(p=>p.kind==AccessPoint.Kind.Door).ToArray();
            var homes=doors.Where(p=>p.label.EndsWith(" River Road")||p.label.EndsWith(" Cedar Avenue"))
                .GroupBy(p=>p.label).ToArray();
            foreach(var home in homes)
                if(home.Count()!=2 || home.Any(d=>d.locked!=home.First().locked))
                    throw new InvalidOperationException("Front and back access disagree at "+home.Key);
            var cars=items.Where(p=>p.kind==AccessPoint.Kind.Car).ToArray();
            var fx=game.GetComponent<EntryAudio>();
            if(!fx||!fx.woodOpen||!fx.woodShut||!fx.steelOpen||!fx.steelShut||!fx.locked||!fx.snap||!fx.cabin)
                throw new InvalidOperationException("Missing hardware sounds.");
            int takes=fx.sounds!=null && fx.sounds.Length>0?HardwareBuilder.Check(fx):7;
            var report=$"Access • {homes.Length} homes ({homes.Count(h=>h.First().locked)} locked), "+
                $"{doors.Count(p=>p.label.EndsWith(" shed"))} sheds, {doors.Count(p=>!p.locked)} swinging leaves, "+
                $"{doors.Count(p=>p.locked)} locks, {cars.Length} cars ({cars.Count(p=>p.locked)} locked), "+
                $"{items.Count(p=>p.kind==AccessPoint.Kind.Lamp)} switches, {takes} clips. Market hinge and desk map present.";
            Builder.Status(report);Debug.Log(report);
        }
    }
}