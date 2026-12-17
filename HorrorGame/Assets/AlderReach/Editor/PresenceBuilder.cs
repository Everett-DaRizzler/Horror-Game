using UnityEngine;
using UnityEditor;
using System;
using static Alder.Kit;
using Site=Alder.NightPresence.CrossingSite;
namespace Alder
{
    public static class PresenceBuilder
    {
        public static void Build(Transform root){
            var g=UnityEngine.Object.FindAnyObjectByType<AlderGame>();
            if(g.GetComponent<NightPresence>())throw new InvalidOperationException("Encounter is already installed");
            var d=g.gameObject.AddComponent<NightPresence>();
            d.actors=new Apparition[2];
            for(int i=0;i<d.actors.Length;i++){
                d.actors[i]=ApparitionBuilder.Create(root,i);
                d.actors[i].gameObject.SetActive(false);
            }
            Site Link(string name,Vector3 eye,Vector3 enter,Vector3 exit,float radius)=>new Site{
                name=name,vantage=eye,step=enter,leave=exit,radius=radius};
            d.crossings=new[]{
                Link("River Road   /   back of the shop",V(-.2f,.15f,4),V(16,.13f,28.8f),V(-5.8f,.16f,28.8f),14),
                Link("Cedar   /   returning porch lights",V(-32,0,15),V(-46,0,61),V(-30,0,61),20),
                Link("Cedar   /   delivery run",V(32,0,66),V(46,0,107),V(28,0,107),17),
                Link("Abutment   /   past the far chord",V(0,0,246),V(-16,0,286),V(4,0,286),24),
                Link("Market   /   sight line west",V(0,0,9),V(-17,0,-31),V(6,0,-31),12),
                Link("Mill   /   off the weighbridge",V(-11,1,362),V(-28,1,395),V(-6,1,395),14)
            };
            EditorUtility.SetDirty(d);
            Builder.Status("Presence / two shared figures, six crossings");
        }
    }
}