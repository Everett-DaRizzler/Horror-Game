using System;
using UnityEngine;

namespace Alder
{
    // A cell-local, packed survey of the whole watershed. This stays in the mesh
    // bank, never as a collection of thousands of scene objects or network entities.
    public sealed class WoodInventory : ScriptableObject
    {
        [Serializable]
        public class Form
        {
            public Mesh mesh;
            public Material[] surfaces;
            public bool shadows;
        }

        [Serializable]
        public struct Specimen
        {
            public int mature, young, distant;
            public float radius;
        }

        public const int Cells=128, CellSize=32, Stride=10, Half=2048;
        public int[] index;
        public byte[] data;
        // Optional near-model override, one byte per surveyed stem. Far
        // silhouettes and contacts retain the same tree position and scale.
        public byte[] footings;
        public Bounds[] bounds;
        public Form[] models;
        public Specimen[] trees, herbs;
        public Vector3[] sites;
        public Quaternion[] worldToSite;

        public static int Bin(float position) => Mathf.Clamp(Mathf.FloorToInt((position+Half)/CellSize),0,Cells-1);
        public static int Address(int x,int z) => z*Cells+x;
        public static int Read(byte[] src,int i) => src[i]|(src[i+1]<<8);
        public static float Y(byte[] src,int i) => Read(src,i)*(1f/64f)-160;

        // Keep the full width of both sidewalks and the swinging gate clear.
        // Distinguish the long roots of a mature tree from low ground cover.
        public static bool Fixtures(float x,float z,bool tree)
        {
            float apron=tree?10.78f:8.03f;
            if(Mathf.Abs(x)<apron&&z>-122&&z<316)return true;
            if(Mathf.Abs(x-833.1f)<(tree?8.4f:5.13f)&&z>-660.9f&&z< -652.6f)return true;
            if(Mathf.Abs(x-47)<(tree?9.2f:5.38f)&&z>-537.1f&&z< -530.6f)return true;
            if(Mathf.Abs(x+41)<(tree?9.2f:5.41f)&&z>711.4f&&z<718.4f)return true;
            return false;
        }

        public bool Reserved(float x,float z,bool tree)
        {
            if(Fixtures(x,z,tree))return true;
            if(tree&&Mathf.Abs(x)<76.9f&&z>-133&&z<160)return true;
            if(!tree&&x>7.1f&&x<26&&z>-.66f&&z<25)return true;
            if(Mathf.Abs(z-220)<55&&Mathf.Abs(x)<10)return true;
            for(int i=3;i<sites.Length;i++)
            {
                Vector3 q=new Vector3(x,0,z)-sites[i];
                if(Mathf.Abs(q.x)>130||Mathf.Abs(q.z)>130) continue;
                q=worldToSite[i]*q;
                float a=q.x,b=q.z,k=tree?1.7f:0;
                switch(i)
                {
                    case 3: if(a>-14-k&&a<11+k&&b>-24-k&&b<17+k)return true;break;
                    case 4: if(Mathf.Abs(a)<(tree?21:10)&&Mathf.Abs(b)<24)return true;break;
                    case 5:
                        if(a>-8-k&&a<4+k&&b>-5-k&&b<5+k)return true;
                        if(tree&&b>1&&b<90&&Mathf.Abs(a)<8+b*.82f)return true;break;
                    case 6: if(a>-24-k&&a<30+k&&b>-18-k&&b<70+k)return true;break;
                    case 7:
                        if(a>-4-k&&a<16+k&&b>-12-k&&b<29+k)return true;
                        if(tree&&a<2&&a>-74&&b>-10&&b<86)return true;break;
                    case 8: if(a>-19-k&&a<6+k&&Mathf.Abs(b)<22+k)return true;break;
                    case 9:
                        if(a>-6-k&&a<5+k&&b>-9-k&&b<6+k)return true;
                        if(tree&&b>0&&b<37&&Mathf.Abs(a)<6+b*.39f)return true;break;
                }
            }
            return false;
        }
    }
}