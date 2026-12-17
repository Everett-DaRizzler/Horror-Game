using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class CraftBuilder
    {
        static void Notice(Vector3 offset,float w,float h,float turn,string heading,Material stock)
        {
            Push(offset,V(0,0,turn));
            B(0,0,-.0018f,w,h,.003f,stock);
            float font=Min(.036f,.96f*w/Max(1,heading.Length)*1.28f);
            Text(heading,V(0,h*.344f,-.005f),font,ink);
            B(0,h*.262f,-.005f,.86f*w,.004f,.002f,ink);
            int rows=FloorToInt(h*29f);
            for(int j=0;j<rows;j++){
                float y=h*(.159f-.503f*j/rows);
                float u=R(.44f,.814f)*w;
                B(-.408f*w+.5f*u,y,-.0047f,u,.0037f,.0015f,ink);
            }
            Rod(V(0,h*.433f,-.003f),V(0,h*.433f,-.012f),.0085f,rust,9);
            // A short folded corner and rusty staple, in front of the paper plane.
            Tri(V(w*.46f,-h*.48f,-.004f),V(w*.473f,-h*.368f,-.005f),V(w*.36f,-h*.475f,-.014f),soft);
            Pop();
        }
        static void PineBadge(Vector3 origin)
        {
            Push(origin);
            Rod(V(0,0,0),V(0,0,-.018f),.154f,bronze,22);
            Rod(V(0,0,-.018f),V(0,0,-.023f),.137f,green,22);
            B(0,-.045f,-.027f,.016f,.139f,.006f,enamel);
            for(int i=0;i<3;i++){
                float y=.022f-i*.051f,w=.045f+.021f*i;
                Tri(V(-w,y,-.032f),V(w,y,-.032f),V(0,y+.092f,-.032f),enamel);
            }
            Pop();
        }
        static void TrailBoard()
        {
            // On the road-facing return, clear of the forward glazing and doorway.
            Push(V(2.685f,0,-1.197f),V(0,-90,0));
            Solid("10 • Glazed cabinet",V(0,1.424f,-.078f),V(1.742f,1.408f,.156f));
            B(0,1.424f,-.041f,1.742f,1.408f,.086f,stain);
            B(0,1.295f,-.093f,1.527f,.938f,.027f,drift);
            foreach(int s in signs){
                B(s*.828f,1.325f,-.111f,.084f,1.18f,.075f,cedar);
                B(0,1.304f+s*.51f,-.118f,1.649f,.087f,.062f,cedar);
                foreach(float y in new[]{.799f,1.79f,2.054f})Nut(V(s*.821f,y,-.151f),-Z,.012f,rust);
            }
            B(0,1.978f,-.101f,1.707f,.314f,.108f,green);
            PineBadge(V(-.66f,1.978f,-.158f));
            Text("RANGER OFFICE",V(.15f,2.019f,-.162f),.128f,enamel);
            Text("ALDER REACH   /   DISTRICT 6",V(.15f,1.899f,-.162f),.052f,enamel);
            Box(V(0,2.154f,-.197f),V(1.912f,.062f,.49f),iron,V(-10,0,0));
            Face(-.233f,1.441f,-.115f,.927f,.551f,M("FFFFFF","Map",.29f));
            foreach(int s in signs)foreach(int t in signs)
                Rod(V(-.233f+.433f*s,1.442f+.248f*t,-.114f),V(-.233f+.433f*s,1.442f+.248f*t,-.126f),.008f,bronze,7);
            Notice(V(.504f,1.46f,-.116f),.35f,.46f,2.3f,"TRAIL REPORT",paper);
            Notice(V(.126f,1.032f,-.121f),.371f,.294f,-2.8f,"HIGH WATER",ochre);
            Notice(V(-.407f,1.001f,-.119f),.492f,.221f,1.8f,"FERN CREEK",soft);
            Notice(V(.542f,1.019f,-.118f),.286f,.254f,-5.3f,"OFFICE HOURS",paper);
            Face(.016f,1.299f,-.159f,1.532f,.94f,glass,.21f,1.3f);
            foreach(int s in signs){
                B(s*.81f,.893f,-.171f,.068f,.173f,.024f,bronze);
                B(s*.811f,1.661f,-.171f,.068f,.173f,.024f,bronze);
            }
            Sconce(V(.052f,2.48f,0),182,2.57f);
            Tube(.013f,iron,V(.052f,2.481f,-.022f),V(-1.034f,2.481f,-.022f),V(-1.237f,2.37f,-.022f),V(-1.237f,.298f,-.022f));
            Pop();
        }
        static void Ranger()
        {
            Part("10 • District office / threshold and floor supports");
            B(.213f,-.181f,-2.316f,4.887f,.308f,4.691f,stain);
            foreach(float x in new[]{-1.974f,-1.298f,-.622f})
                B(x,-.176f,.497f,.115f,.187f,.973f,stain);
            for(int j=0;j<7;j++){
                float z=.129f+j*.143f;
                B(-1.294f,-.056f,z,1.639f,.071f,.14f,j%3==0?cedar:drift);
                foreach(float x in new[]{-1.974f,-.622f})Bar(x,-.022f,-.017f,z,.009f,iron,6);
            }
            B(-1.298f,-.13f,1.077f,1.68f,.096f,.138f,drift);
            Flush(true);
            Part("10 • District office / road return and notice case");
            TrailBoard();
            Part("10 • District office / exterior joinery and apron");
            foreach(float x in new[]{-2.273f,2.559f}){
                B(x,1.261f,.079f,.154f,2.619f,.11f,drift);
                B(x,.027f,.074f,.184f,.316f,.149f,iron);
                foreach(float y in new[]{.197f,1.287f,2.25f})Nut(V(x,y,.144f),Z,.014f,rust);
                Beam(V(x,1.99f,.15f),V(x,2.41f,.476f),.093f,.081f,cedar);
            }
            B(.908f,.823f,.126f,3.124f,.099f,.269f,drift);
            B(.915f,2.387f,.137f,3.026f,.081f,.21f,stain);
            B(.914f,2.446f,.175f,3.12f,.025f,.229f,iron);
            foreach(float x in new[]{-.524f,2.347f})
                B(x,1.631f,.112f,.087f,1.524f,.094f,drift);
            foreach(float x in new[]{-.27f,2.09f})
                Beam(V(x,.573f,.094f),V(x,.802f,.206f),.067f,.058f,stain);
            Push(V(0,0,.077f),V(0,180,0));
            Face(-.913f,.433f,-.005f,2.926f,.711f,runoff,.07f,2.04f);
            Sconce(V(1.249f,2.483f,-.054f),169,2.624f);
            Plaque("OFFICE",V(1.981f,1.62f,-.006f),.39f,.16f,green,enamel,.061f);
            Plaque("10",V(1.981f,1.424f,-.007f),.17f,.144f,enamel,ink,.071f);
            Pop();
            foreach(float x in new[]{-2.432f,2.783f}){
                B(x,2.66f,-2.263f,.103f,.223f,5.551f,stain);
                for(int k=0;k<10;k++){
                    float z=.323f-k*.561f;
                    B(x,2.574f,z,.25f,.108f,.069f,drift);
                }
            }
            B(.168f,2.746f,.524f,5.501f,.085f,.081f,iron);
            for(int k=0;k<19;k++){
                float x=-2.466f+k*.29f;
                B(x,2.759f,-2.341f,.033f,.043f,5.703f,iron);
                Nut(V(x,2.669f,.51f),Z,.013f,zinc);
            }
            Tube(.061f,iron,V(-2.532f,2.602f,.577f),V(2.869f,2.602f,.577f));
            Tube(.049f,iron,V(2.764f,2.59f,.583f),V(2.764f,2.37f,.583f),V(2.713f,2.221f,.167f),
                 V(2.713f,.142f,.167f),V(2.778f,.035f,.321f),V(2.784f,.019f,.519f));
            foreach(float y in new[]{.266f,1.154f,2.143f}){
                B(2.67f,y,.092f,.125f,.047f,.172f,iron);Bar(2.713f,y,y+.052f,.167f,.058f,zinc,12);
            }
            for(int k=0;k<10;k++) B(-2.411f+k*.569f,2.583f,.541f,.022f,.131f,.184f,zinc);
            Lichen(V(-1.415f,2.774f,.356f),.974f,.142f,52);
            Foliage(V(1.034f,2.772f,.414f),2.27f,.154f,48);
            Part("10 • District office / service wall, intake louvers and utility lines");
            Push(V(.168f,0,-4.733f));
            for(int i=0;i<32;i++)B((i-15.5f)*.151f,1.291f,-.017f,.149f,2.571f,.051f,i%3==0?drift:stain);
            for(int i=0;i<10;i++)B((i-4.5f)*.509f,1.296f,-.052f,.043f,2.611f,.036f,drift);
            Meter(V(1.429f,1.292f,-.081f),1.129f,-1.603f);
            B(-1.358f,1.749f,-.085f,.748f,.559f,.082f,iron);
            for(int i=0;i<9;i++)Box(V(-1.357f,1.524f+i*.056f,-.159f),V(.682f,.029f,.114f),zinc,V(-26,0,0));
            Face(-1.359f,1.102f,-.076f,.753f,.823f,runoff);
            Tube(.023f,iron,V(1.349f,2.121f,-.159f),V(1.167f,2.279f,-.159f),V(-2.351f,2.279f,-.159f));
            for(int i=0;i<6;i++)B(1.012f-.626f*i,2.279f,-.126f,.031f,.079f,.127f,zinc);
            Pop();
            Part("10 • District office / salal, ferns and rain splash");
            for(int i=0;i<9;i++){
                float x=-.216f+i*.321f;
                Bush(V(x,-.159f,R(.183f,.377f)),R(.351f,.713f));
            }
            for(int i=0;i<6;i++)Bush(V(2.964f+R(0,.267f),-.161f,-.318f-.846f*i),R(.419f,.78f));
            for(int i=0;i<7;i++)Bush(V(-2.741f+R(-.223f,.04f),-.149f,.27f-.71f*i),R(.498f,.921f));
            for(int i=0;i<5;i++)Bush(V(-1.886f+.753f*i,-.149f,-5.155f+R(-.211f,.156f)),R(.486f,.959f));
            Foliage(V(-1.312f,-.018f,.728f),1.458f,.484f,18);
            Interior();
        }
        static void Interior()
        {
            Part("10 • District office / survey wall and brass instrument");
            Push(V(2.512f,0,-1.436f),V(0,90,0));
            B(0,1.634f,-.027f,1.795f,1.107f,.071f,stain);
            B(0,1.636f,-.069f,1.706f,1.017f,.025f,soft);
            Face(0,1.631f,-.089f,1.592f,.924f,M("FFFFFF","Map",.29f));
            foreach(int s in signs){
                B(0,1.635f+.512f*s,-.079f,1.774f,.056f,.065f,cedar);
                B(.867f*s,1.636f,-.079f,.059f,1.043f,.067f,cedar);
                foreach(int t in signs)Nut(V(.749f*s,1.634f+.417f*t,-.09f),-Z,.008f,bronze);
            }
            B(0,1.042f,-.102f,1.869f,.056f,.244f,drift);
            for(int j=0;j<4;j++)
                Rod(V(-.76f,1.086f+j*.016f,-.15f),V(-.463f+R(-.063f,.07f),1.086f+j*.016f,-.15f),.011f,j%2==0?ochre:soft,7);
            Notice(V(1.216f,1.603f,-.014f),.397f,.528f,-3.8f,"DUTY LOG",paper);
            Notice(V(1.673f,1.696f,-.012f),.356f,.472f,.83f,"RIVER GAUGE",soft);
            Push(V(1.472f,2.157f,-.035f));
            Rod(Vector3.zero,-.048f*Z,.161f,bronze,32);
            Rod(-.048f*Z,-.054f*Z,.143f,enamel,32);
            for(int j=0;j<24;j++){
                float a=PI*j/12;
                Box(V(.117f*Cos(a),.117f*Sin(a),-.055f),V(j%2==0?.027f:.012f,.004f,.002f),ink,V(0,0,a*Rad2Deg));
            }
            Text("HPA",V(0,-.056f,-.058f),.028f,ink);
            Rod(V(0,0,-.062f),V(-.09f,.052f,-.062f),.0036f,black,5);
            Rod(V(0,0,-.063f),V(.033f,.099f,-.063f),.002f,rust,5);
            Rod(V(0,0,-.06f),V(0,0,-.075f),.012f,bronze,9);
            Pop(); Pop();
            Part("10 • District office / pigeonholes, maintenance and field kit");
            // Rear wall faces +Z. Keep the cable hooks clear of the pack bench.
            Push(V(.362f,0,-4.567f),V(0,180,0));
            Solid("10 • Rear worktop",V(0,1.017f,-.158f),V(2.35f,.066f,.328f));
            // The worktop bridges two wall brackets, all within the back 34 cm.
            B(0,1.017f,-.158f,2.35f,.066f,.328f,cedar);
            foreach(int s in signs){
                B(s*.83f,.829f,-.03f,.049f,.339f,.043f,iron);
                Beam(V(s*.83f,.687f,-.048f),V(s*.83f,.986f,-.294f),.041f,.033f,iron);
            }
            foreach(float y in new[]{1.39f,1.656f,1.926f})
                B(-.37f,y,-.132f,1.526f,.027f,.246f,drift);
            for(int k=0;k<5;k++){
                B(-1.106f+.369f*k,1.661f,-.121f,.027f,.529f,.218f,cedar);
                if(k==4)continue;
                for(int row=0;row<2;row++){
                    float x=-.921f+k*.369f,y=1.398f+.266f*row;
                    for(int j=0;j<(k+row*2+2)%5;j++)
                        Box(V(x+R(-.018f,.014f),y+.024f+j*.039f,-.137f),V(.268f,.034f,.201f),j%2==0?paper:soft,V(0,R(-6,6),0));
                    B(x,y-.009f,-.26f,.139f,.039f,.014f,bronze);
                    Text((k+1+row*4).ToString("00"),V(x,y-.009f,-.271f),.026f,paper);
                }
            }
            for(int k=0;k<3;k++){
                float x=.538f+k*.136f;
                Bar(x,1.051f,1.316f,-.17f,.053f,k==1?green:zinc,18);
                Bar(x,1.316f,1.354f,-.17f,.045f,black,14);
                Bar(x,1.354f,1.407f,-.17f,.05f,iron,16);
                B(x,1.184f,-.223f,.059f,.077f,.005f,enamel);
            }
            Plaque("FIELD RECORDS",V(-.359f,2.154f,-.003f),1.08f,.183f,green,enamel,.079f);
            B(1.674f,1.688f,-.064f,.898f,.139f,.08f,drift);
            for(int k=0;k<4;k++){
                float x=1.392f+.197f*k;
                Tube(.009f,bronze,V(x,1.689f,-.098f),V(x,1.662f,-.161f),V(x,1.709f,-.201f));
                if(k==2)continue;
                float r=.14f+k*.012f;
                for(int turn=0;turn<4;turn++)for(int j=0;j<14;j++){
                    Vector3 point(int i){
                        float a=2*PI*i/14;
                        return V(x+.054f*Cos(a),1.674f-r+r*Sin(a),-.137f-turn*.012f);
                    }
                    Rod(point(j),point(j+1),.0078f,k==0?ochre:stain,5);
                }
            }
            Pop();
        }
    }
}
