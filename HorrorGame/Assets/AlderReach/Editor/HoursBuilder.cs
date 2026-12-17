using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;
using static Alder.Kit;
using Object=UnityEngine.Object;
namespace Alder{
 public static class HoursBuilder
 {
    public static void Build(Transform root)
    {
        var game=Object.FindAnyObjectByType<AlderGame>();
        if(game.GetComponent<DarkHours>())throw new InvalidOperationException("Night lighting already present");
        var h=game.gameObject.AddComponent<DarkHours>();
        var all=new List<DarkHours.Circuit>();
        var lightList=Object.FindObjectsByType<Light>().OrderBy(l=>l.transform.position.z).ThenBy(l=>l.transform.position.x).ToArray();
        var sockets=game.access.Where(i=>i.kind==AccessPoint.Kind.Lamp).ToDictionary(i=>i.fixture);
        var housings=Object.FindObjectsByType<MeshRenderer>().Where(r=>r.name.StartsWith("Cedar • tapered pole and sodium lantern ")).ToArray();
        var old=GameObject.Find("Street • tungsten under the distribution lines");
        if(!old||housings.Length!=14)throw new InvalidOperationException("Street fittings are missing");
        old.SetActive(false);
        int line=0,main=0;
        foreach(var lamp in lightList){
            var at=lamp.transform.position;
            var a=new DarkHours.Circuit{source=lamp,startPower=lamp.intensity,nightPower=.84f,seed=all.Count*17+3};
            if(sockets.TryGetValue(lamp,out var sw)){
                bool residential=lamp.name=="Incandescent";
                if(!residential)continue;
                int n=int.Parse(sw.label.Split(' ')[0]);
                bool critical=n==159||sw.label=="153 River Road sitting room";
                a.home=true;a.seed=sw.index;
                // No story address can lose its only useful task light.
                bool story=n==107||n==111||n==149||n==153||n==159||n==167||n==171||n==175||n==183;
                bool safe=critical||story&&(sw.label.EndsWith(" bedroom")||sw.label.EndsWith(" sitting room"));
                a.failed=!safe&&(a.seed*7+n)%13<2;
                a.unstable=!a.failed&&!critical&&((sw.index+3*n)%7==0||sw.label=="171 River Road sitting room");
                sw.fault=a.failed;
                sw.Apply(false,true);
                EditorUtility.SetDirty(sw);
                a.nightPower=.87f;
            }else if(lamp.name=="Practical ffddb2"||lamp.name=="Practical ffdc97"){
                a.street=true;a.seed=53+31*line++;
                if(lamp.name=="Practical ffddb2"){
                    Group("River Road / individual opal "+main);
                    Ball(at+Vector3.up*.18f,V(.51f,.125f,.29f),Glow("ffd49d",3600));
                    a.diffuser=Flush(false).GetComponent<Renderer>();
                    a.failed=main==4;
                    a.unstable=main==1||main==3;
                    main++;
                }else{
                    a.diffuser=housings.Single(r=>Sign(r.bounds.center.x)==Sign(at.x)&&Abs(r.bounds.center.z-at.z)<.3f);
                    a.slot=Array.FindIndex(a.diffuser.sharedMaterials,m=>m.name.StartsWith("glow "));
                    a.failed=at.x>0&&at.z< -100||at.x<0&&Abs(at.z-64)<2;
                    a.unstable=!a.failed&&(line%3==0||Abs(at.z-110)<1);
                }
                a.emission=a.diffuser.sharedMaterials[a.slot].GetColor("_EmissiveColor");
                a.nightPower=.51f;
            }else if(lamp.name.Contains("Porch / rain glass")||lamp.transform.parent&&
                 (lamp.transform.parent.name.Contains("domestic details")||lamp.transform.parent.name.Contains("workshop fittings"))){
                bool porch=lamp.name.Contains("Porch");
                a.home=true;a.nightPower=porch?.61f:.81f;
                a.unstable=!a.failed&&a.seed%5==2;
            }else continue;
            all.Add(a);
        }
        if(line!=20||main!=6)throw new InvalidOperationException("Expect 20 street lanterns");
        h.circuits=all.ToArray();
        h.lastService=Terminal(root);
        EditorUtility.SetDirty(h);
        Builder.Status("Night circuits "+all.Count+" dead switches "+all.Count(a=>a.failed&&a.home)+" dead streets "+all.Count(a=>a.failed&&a.street)+
         " intermittent indoors "+all.Count(a=>a.home&&a.unstable)+" intermittent streets "+all.Count(a=>a.street&&a.unstable));
    }
    static LastService Terminal(Transform root){
        var end=root.gameObject.AddComponent<LastService>();
        end.lamps=new GameObject("Last service / returning light").transform;
        end.lamps.SetParent(root,false);
        end.beams=new Light[2];
        for(int j=0;j<2;j++){
            Group("Headlamp "+j);
            Ball(Vector3.zero,V(.288f,.181f,.103f),Glow("ffdb9f",40));
            var o=Flush(false);
            o.transform.SetParent(end.lamps,false);
            o.transform.localPosition=new Vector3((2*j-1)*.874f,0,0);
            o.transform.localRotation=Quaternion.Euler(5.7f,180+(j==0?3:-3),0);
            var beam=o.AddComponent<Light>();beam.type=LightType.Spot;
            var hd=o.AddComponent<HDAdditionalLightData>();
            beam.spotAngle=57;beam.innerSpotAngle=26;beam.range=32;
            beam.lightUnit=LightUnit.Lumen;beam.intensity=0;beam.color=C("ffdb9e");
            beam.shadows=LightShadows.None;end.beams[j]=beam;
        }
        end.lamps.gameObject.SetActive(false);
        // The condensation is on the inside of the observation sash, 4 mm from the glass.
        var rot=Quaternion.Euler(0,Builder.headings[6],0);
        Vector3 At(float x,float y,float z)=>Builder.World(6,V(13.94f,.138f,9.335f)+V(x,y,z));
        end.window=At(-2.30f,1.637f,2.466f);
        var lamp=new GameObject("Window / desk reflection");
        lamp.transform.SetParent(root,false);
        lamp.transform.position=At(-1.72f,1.268f,2.386f);
        end.sill=lamp.AddComponent<Light>();end.sill.type=LightType.Point;
        lamp.AddComponent<HDAdditionalLightData>();
        end.sill.color=C("ffd59a");end.sill.range=1.82f;end.sill.lightUnit=LightUnit.Lumen;end.sill.enabled=false;
        FoggedGlass.Fit(end,root);
        return end;
    }
 }
}
