using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Alder
{
    // A closed, clockwise chain of transverse sections, parameterised by metres
    // of arc length. The same section is used by the mesh, footing and skyline.
    internal sealed class RidgeCourse
    {
        public const int Side = 1920, Count = 4 * Side;
        public const int Rows = 10, FirstSteep = 2, LastSteep = 7;
        public const int FarStep = 4;
        const float Half = 2048f, Bend = 163f, Flat = Half - Bend;
        const float Quarter = 2 * Flat + PI * Bend * .5f;
        public const float Pitch = Quarter / Side;
        static readonly float[] Setback = {
            0, 9, 25, 43, 65, 85, 88, 103, 127, 160, 164, 181, 205, 228, 234, 248,
            291, 348, 403, 425, 466, 556, 699, 784, 910, 1105, 1260, 1502, 1925, 2430
        };
        static readonly float[] Relief = {
            0, -5, -19, -31, -42, -38, -14, -8, -15, -12, 24, 31, 27, 23, 52, 57,
            38, 19, 27, 87, 97, 58, 101, 171, 113, 95, 198, 163, 269, 146
        };
        public static int Ranges => Setback.Length;
        public static int Wrap(int i) => (i % Count + Count) % Count;

        public struct Section
        {
            // Toe marks a change of slope. Across points away from the player.
            public Vector3 toe, across;
            public float rise, high, mouth, shoulder, fault;
            public Vector3 At(float d, float h) =>
                new Vector3(toe.x + d * across.x, h, toe.z + d * across.z);
        }

        public readonly Section[] sections = new Section[Count];
        public readonly Vector3[] rim = new Vector3[Count * Rows];
        public readonly Vector3[] distant = new Vector3[Count / FarStep * Ranges];
        public int Samples { get; private set; }
        public float MinSteep { get; private set; } = 90;
        public float MaxLink { get; private set; }
        public float MinStop { get; private set; } = float.PositiveInfinity;

        // Deterministic lattice heights. Periodic by construction at the last join.
        public static float Hash(int u, int v)
        {
            unchecked {
                uint k = (uint)u * 0x93449a81u + (uint)v * 0x5cce43fdu + 0xaed911f9u;
                k ^= k >> 16; k *= 0x7feb352du; k ^= k >> 15; k *= 0x846ca68bu;
                return ((k ^ (k >> 16)) & 0xffffff) * (1f / 16777216f);
            }
        }
        static float Ease(float t) => t*t*(3-2*t);
        static float Blend(float a, float b, float h) => Ease(Clamp01((h-a)/(b-a)));
        public static float Band(int id, int octaves, int seed)
        {
            float s = Wrap(id) * (octaves / (float)Count);
            int i = FloorToInt(s);
            return Lerp(Hash(i,seed), Hash((i+1)%octaves,seed), Ease(s-i));
        }

        static Vector3 Rotate(int quarter, float x, float z)
        {
            switch(quarter){
                case 1:return new Vector3(z,0,-x);
                case 2:return new Vector3(-x,0,-z);
                case 3:return new Vector3(-z,0,x);
                default:return new Vector3(x,0,z);
            }
        }
        static void Frame(int i, out Vector3 edge, out Vector3 normal)
        {
            int side=i/Side;
            float d=(i%Side)*Pitch;
            if(d<Flat*2){
                edge=Rotate(side,d-Flat,Half); normal=Rotate(side,0,1);
            }
            else {
                float a=(d-2*Flat)/Bend;
                normal=Rotate(side,Sin(a),Cos(a));
                edge=Rotate(side,Flat,Flat)+normal*Bend;
            }
        }

        public RidgeCourse(Func<float,float,float> land, Func<float,float> channel)
        {
            var minimum=new float[Count];
            var relief=new float[Count];
            for(int i=0;i<Count;i++){
                Frame(i,out var edge,out var n);
                float delta=Abs(edge.z-channel(edge.x*.997f));
                float mouth=1-Blend(47,119,delta);
                float inset=15+11*Band(i,94,1)+7*Band(i,278,2)+2.8f*Band(i,985,3);
                inset=Lerp(inset,6.83f+1.3f*Band(i,709,4),mouth);
                float h=Band(i,84,71)*.64f+Band(i,268,93)*.36f;
                var t=new Section {
                    toe=edge-inset*n, across=n, mouth=mouth,
                    shoulder=Band(i,517,62), fault=Band(i,1437,84)
                };
                float Sample(float r)
                {
                    var p=t.At(r,0);Samples++;
                    return land(p.x,p.z);
                }
                float soil=Sample(-6.6f);
                float low=Sample(-2.25f);
                float foot=Sample(0);
                float cap=Max(Max(Sample(1.3f),Sample(2.75f)),Max(Sample(4.05f),foot));
                // A short soft talus at the front intersects the original triangulated
                // ground; the high ground behind it cannot open a gap under the crest.
                float lip=Max(foot,Min(foot+2.84f,cap));
                float m=Lerp(4.74f,15.7f,Blend(.27f,.94f,h));
                // Faults truncate whole blocks. The broken skyline must not follow
                // a uniform offset from the smooth elevation of the forest floor.
                int block=(i+FloorToInt(2.73f*Band(i,619,53)))/2;
                float tooth=Hash(block,817), joint=Band(i,1347,461);
                float sky=m*(.51f+.72f*tooth)+4.1f*(t.shoulder-.41f)+3.57f*(joint-.43f);
                sky+=Max(0,Hash(i/3,715)-.65f)*10.4f;
                sky=Lerp(Max(4.68f,sky),13.25f+7.3f*Band(i,377,94)+2.71f*joint,mouth);
                t.toe.y=lip;
                t.high=Max(cap,lip)+sky;
                t.rise=t.high-lip;
                sections[i]=t;
                minimum[i]=cap+4.68f;
                relief[i]=t.rise;
                int a=i*Rows;
                // The two gorge shoulders fall over 350 m within a few cells.
                // Deepen the buried lower row locally to span the existing facets.
                rim[a]=t.At(-6.6f,soil-2.83f-12f*mouth);
                rim[a+1]=t.At(-2.25f,low-.16f+t.shoulder*.68f);
                rim[a+2]=t.At(0,lip-.32f);
                rim[a+3]=t.At(.23f+.17f*t.fault,lip+t.rise*.21f);
                rim[a+4]=t.At(.48f+.11f*t.shoulder,lip+t.rise*.416f);
                rim[a+5]=t.At(.72f+.17f*t.fault,lip+t.rise*.616f);
                rim[a+6]=t.At(1f+.13f*t.fault,lip+t.rise*.807f);
                rim[a+7]=t.At(1.28f+.16f*t.shoulder,lip+t.rise*.961f);
                rim[a+8]=t.At(1.84f+.29f*t.shoulder,t.high);
                rim[a+9]=t.At(3.74f,t.high-.12f-.36f*t.fault);
            }

            // Wear back isolated teeth but retain the crest above every sampled
            // point on the old terrain. The drainage cut at either mouth stays put.
            for(int i=0;i<Count;i++){
                var s=sections[i];
                float d=.218f*(relief[Wrap(i-1)]+relief[Wrap(i+1)]-2*s.rise)
                    +.066f*(relief[Wrap(i-2)]+relief[Wrap(i+2)]-2*s.rise);
                float height=Max(minimum[i],s.high+d*(1-s.mouth));
                d=height-s.high;
                s.high=height;
                s.rise+=d;
                sections[i]=s;
                int k=i*Rows;
                rim[k+3].y+=d*.21f;rim[k+4].y+=d*.416f;
                rim[k+5].y+=d*.616f;rim[k+6].y+=d*.807f;
                rim[k+7].y+=d*.961f;rim[k+8].y+=d;rim[k+9].y+=d;
            }

            for(int i=0;i<Count;i+=FarStep){
                var t=sections[i];float high=t.high;
                // Long-wave height gradually replaces the underlying canyon profile.
                // The sill, intermediate benches and skyline have different wavelengths.
                float baseLevel=0;
                for(int j=-6;j<=6;j++)baseLevel+=sections[Wrap(i+j*13)].high*(7-Abs(j))/49f;
                float expand=.82f+.24f*Band(i,69,813)+.16f*Band(i,182,46);
                float wide=Band(i,23,116)-.5f, rough=Band(i,117,7)-.5f;
                float fold=Band(i,64,552)-.5f, spur=Band(i,176,948)-.5f;
                float teeth=Band(i,326,132)-.5f;
                float phase=2*PI*(i/(float)Count);
                for(int j=0;j<Ranges;j++){
                    int k=i/FarStep*Ranges+j;
                    if(j==0){distant[k]=rim[i*Rows+Rows-1];continue;}
                    float d=Setback[j];
                    float wave=Sin(phase*68f+.019f*d+fold);
                    float local=Band(i, 194 + j*4,602+j/3)-.5f;
                    float bluffs=fold*54+spur*32+wave*12+teeth*11+12*local;
                    float ridges=wide*98+rough*43+bluffs+18*Sin(phase*25+d*.009f);
                    float summit=395+88*Band(i,14,79)+ridges;
                    float y=Lerp(high,baseLevel,Blend(1,105,d));
                    y=Lerp(y,summit,Blend(95,610,d));
                    y+=Relief[j]*(.73f+.56f*Band(i,73,361));
                    y+=Blend(0,65,d)*bluffs+Blend(125,375,d)*ridges*.61f;
                    y+=Blend(230,1500,d)*(136*(Band(i,27+j,510+j/2)-.5f)+81*local);
                    distant[k]=t.At(3.74f+d*expand,y);
                }
            }
            Audit();
        }

        public Vector3 Outer(int i,int row) => distant[Wrap(i)/FarStep*Ranges+row];
        void Audit()
        {
            for(int i=0;i<Count;i++){
                var s=sections[i];
                int a=i*Rows;
                float height=rim[a+LastSteep].y-rim[a+FirstSteep].y;
                MinStop=Min(MinStop,height);
                for(int j=FirstSteep;j<LastSteep;j++){
                    var v=rim[a+j+1]-rim[a+j];
                    float distance=Sqrt(v.x*v.x+v.z*v.z);
                    float slope=Atan2(v.y,distance)*Rad2Deg;
                    MinSteep=Min(slope,MinSteep);
                    if(!(slope>55&&height>4.3f))throw new InvalidOperationException("Low basalt crossing at "+i);
                }
                var across=sections[Wrap(i+1)].toe-s.toe;
                MaxLink=Max(MaxLink,Sqrt(across.x*across.x+across.z*across.z));
                if(float.IsNaN(s.high)||float.IsInfinity(s.high)||Max(Abs(s.toe.x),Abs(s.toe.z))>=2046)
                    throw new InvalidOperationException("Invalid terrain rim at "+i);
            }
            if(MaxLink>8)throw new InvalidOperationException("Ridge ring open at a bend");
        }
    }
}
