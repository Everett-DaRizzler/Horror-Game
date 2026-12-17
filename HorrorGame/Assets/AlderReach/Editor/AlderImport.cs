using System;
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
namespace Alder {
public class AlderImport:AssetPostprocessor {
 void OnPreprocessTexture(){
  if(!assetPath.StartsWith("Assets/AlderReach/Art/"))return;
  var t=(TextureImporter)assetImporter;
  t.wrapMode=TextureWrapMode.Repeat;t.anisoLevel=6;t.mipmapEnabled=true;
  if(assetPath.EndsWith(".hdr")){
    t.textureShape=TextureImporterShape.TextureCube;t.generateCubemap=TextureImporterGenerateCubemap.Cylindrical;t.maxTextureSize=512;t.textureCompression=TextureImporterCompression.Uncompressed;
  } else if(assetPath.EndsWith("_n.jpg")){t.textureType=TextureImporterType.NormalMap;}
  else if(assetPath.EndsWith("_m.png"))t.sRGBTexture=false;
  else if(assetPath.Contains("twig.")||assetPath.Contains("fern.")){t.alphaIsTransparency=true;t.mipMapsPreserveCoverage=true;t.alphaTestReferenceValue=.32f;}
 }
}
public static class Pack {
 public const string Art="Assets/AlderReach/Art/";
 static Color32[] Read(string f){var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(f));var t=tex.GetPixels32();UnityEngine.Object.DestroyImmediate(tex);return t;}
 static void Save(Color32[] arr,string file){int n=(int)Math.Sqrt(arr.Length);var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);tex.SetPixels32(arr);tex.Apply();File.WriteAllBytes(Art+file,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}
 public static void Make(string src){
 foreach(string f in Directory.GetFiles(src,"*.jpg")){
 string k=Path.GetFileNameWithoutExtension(f);if(k.Contains("_"))continue;
 var pix=Read(f);
 if(k=="fern"||k=="twig"){
 var a=Read(f.Replace(".jpg","_a.jpg"));for(int i=0;i<pix.Length;i++){var p=pix[i];pix[i]=new Color32(p.r,p.g,p.b,a[i].r);}
 Save(pix,k+".png");continue;
 }
 float mean=(float)pix.Average(x=>(x.r+x.g+x.b)/3f);
 bool natural=k=="grass"||k=="rock"||k=="bark"||k=="dirt";
 for(int i=0;i<pix.Length;i++){
 var p=pix[i];float lum=(p.r+p.g+p.b)/3f;
 byte Value(byte v)=>(byte)Mathf.Clamp(187+(lum-mean)*(k=="paint"?1.8f:2.1f)+(v-lum)*(natural?1.35f:.25f),20,255);
 pix[i]=new Color32(Value(p.r),Value(p.g),Value(p.b),255);
 }
 Save(pix,k+".png");
 File.Copy(f.Replace(".jpg","_n.jpg"),Art+k+"_n.jpg",true);
 var r=Read(f.Replace(".jpg","_r.jpg"));
 float rm=(float)r.Average(x=>x.r);
 for(int i=0;i<r.Length;i++){r[i]=new Color32(255,255,255,(byte)Mathf.Clamp(155+(rm-r[i].r)*2.3f,0,255));}
 Save(r,k+"_m.png");
 }
 AssetDatabase.Refresh();
 }
}
}

