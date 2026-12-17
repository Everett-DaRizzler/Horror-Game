using UnityEngine;
using static UnityEngine.Mathf;
using static Alder.Kit;

namespace Alder
{
    public static partial class HomesBuilder
    {
        sealed partial class Street
        {
            void Mail(Transform t,float x,float z,int number)
            {
                var post=Get("Mailbox",Mailbox,.069f,.018f).Place(t,"Letterbox "+number,V(x,-.033f,z));
                Pad(post,0,.603f,-.044f,.191f,1.34f,.239f);
            }
            void Garden(Transform t,Plan p,int n,int seed)
            {
                var pot=Get("Earthenware  /  trailing geraniums",GardenPot,.038f,.013f);
                var chair=Get("Cane-back porch chair",Chair,.052f,.017f);
                float hand=n%2==0?1:-1;
                pot.Place(t,"Terracotta",V(p.Door-.907f*hand,.393f,-p.z-1.087f),n*71,.85f+Rand(seed,338)*.37f);
                if(n%3!=2){
                    var seat=chair.Place(t,"Porch chair",V(p.Door+hand*.762f,.39f,-p.z-.763f),hand*19);
                    Pad(seat,0,.25f,0,.435f,.535f,.404f);
                }else pot.Place(t,"Geranium",V(p.Door+hand*.918f,.392f,-p.z-.933f),n*63,1.21f);
                var utility=Get("Trellis / climbing bramble",Trellis,.091f,.032f);
                if(n%3!=0){
                    float x=n%2==0?1:-1;
                    utility.Place(t,"Side climber",V(x*(p.x+.187f),0,0),-x*90,.867f);
                }
                if(n%4!=0){
                    var tank=Get("Oil cistern  /  straps and fill head",Tank,.138f,.038f);
                    float offset=-hand*(p.x-1.643f);
                    var unit=tank.Place(t,"Heating oil",V(offset,-.032f,p.z+.859f),180);
                    Pad(unit,0,.654f,0,1.958f,1.372f,.864f);
                }
                if(n%4!=1){
                    var logs=Get("Cordwood  /  winter cover",CutLogs,.161f,.051f,.019f);
                    float x=hand*(p.x-1.709f);
                    var stack=logs.Place(t,"Seasoning rack",V(x,-.055f,p.z+.859f),180);
                    Pad(stack,0,.763f,0,2.57f,1.683f,1.116f);
                }
            }
            void Paths(Transform t,Plan p,int number,int drive,float road,float postX,float postZ)
            {
                var previous=Kit.parent;
                Kit.parent=t;
                Group("Residential / paths and aprons");
                int address=103+2*number;
                var gravel=M("797061","gravel",.68f);
                var edging=M("4f534d","concrete",.636f);
                var mortar=M("7f7868","concrete",.604f);
                float end=p.z+2.284f;
                int slabs=Max(1,RoundToInt((road-end)/.941f));
                float length=(road-end)/slabs;
                for(int k=0;k<slabs;k++){
                    float z=-end-length*(k+.50f);
                    B(p.Door,-.031f,z,1.391f,.137f,length-.012f,k%5==3?mortar:concrete);
                    for(int q=-1;q<=1;q+=2)B(p.Door+q*.723f,-.048f,z,.059f,.173f,length-.023f,edging);
                }
                if(drive!=0){
                    float mid=drive*4.971f,depth=road-5.43f;
                    var lane=number%3==1?gravel:mortar;
                    B(mid,-.041f,-5.426f-depth*.5f,3.813f,.136f,depth+.016f,lane);
                    foreach(int i in new[]{-1,1}){
                        B(mid+i*1.068f,.022f,-5.469f-depth*.5f,.289f,.013f,depth-.193f,edging);
                        B(mid+i*1.931f,-.031f,-5.426f-depth*.5f,.089f,.154f,depth,concrete);
                    }
                    int joints=Max(1,RoundToInt(depth/1.48f));
                    for(int i=1;i<joints;i++)B(mid,.027f,-5.43f-i*depth/joints,3.809f,.004f,.018f,edging);
                    float bed=-drive*5.279f;
                    B(bed,-.037f,-p.z-.78f,2.841f,.128f,1.317f,dirt);
                    B(bed,.032f,-p.z-1.431f,2.897f,.227f,.085f,wood);
                    foreach(int side in new[]{-1,1})B(bed+1.409f*side,.031f,-p.z-.767f,.08f,.233f,1.421f,wood);
                }
                else for(int side=-1;side<=1;side+=2){
                    B(side*p.x*.621f,-.031f,-p.z-.851f,p.x*.633f,.104f,1.374f,dirt);
                    B(side*p.x*.621f,.012f,-p.z-1.493f,p.x*.636f,.154f,.079f,brick);
                }
                B(p.Door+.911f,1.92f,-p.z-.099f,.413f,.178f,.062f,iron);
                Text(address.ToString(),V(p.Door+.911f,1.92f,-p.z-.139f),.104f,china);
                Text(address.ToString(),V(postX,1.108f,postZ-.439f),.063f,china);
                Flush(true);
                Kit.parent=previous;
                Mail(t,postX,postZ,address);
            }
            public void Cedar(Vector3 site,float yaw,int seed,int drive,int row,int code,int number,string title)
            {
                var p=Layout(code);var t=House(p,site,yaw,seed,number,title+" / private");
                float road=row==0?8.5f:11.5f;
                Paths(t,p,number,drive,road,2.435f*drive,-road+.594f);
                Garden(t,p,number,seed);
                // Both directions of Cedar are bounded by the through streets at |x|=32 and 72.
                // Compute clearances in the local frame so neither orientation intrudes on the paved strip.
                float outward=Sign(site.x)*(row==0?1:-1);
                float roomy=Abs(site.x)<52?outward:-outward;
                float away=Max(Abs(site.x)-34.5f,69.5f-Abs(site.x));
                float tight=35f-away;
                for(int j=0;j<4;j++){
                    float x=-drive*5.263f+(j-1.5f)*.57f;
                    Bush(t,x,-p.z-.721f+Sin(j*seed)*.13f,seed+j,.693f+.35f*Rand(seed,j));
                }
                if((seed+row)%3!=1){
                    float u=roomy*Min(13.8f,away*.667f);
                    int kind=(number+seed*3)%3;
                    var unit=Get("Tool shed "+kind,q=>Shed(kind,q),.163f,.055f,.019f)
                        .Place(t,"Shed and plank threshold",V(u,-.046f,3.774f*Sin(seed*4.731f)),(Rand(number,23)-.5f)*8);
                    EquipWorkshop(unit,number);
                    Bush(t,u+roomy*2.267f,unit.localPosition.z+.814f,seed+12,1.014f);
                    Bush(t,u-roomy*2.31f,unit.localPosition.z-1.166f,seed+9,.79f);
                }
                float sideFence=-roomy*(tight-1.497f);
                if(number%4!=2){
                    Fence(t,sideFence,.361f,90,Min(16f,2*road-.969f),seed%3);
                    for(int j=0;j<4;j++)Bush(t,sideFence+.59f*roomy,-5.937f+3.17f*j+Rand(seed,j+31),seed+16+j,.77f+Rand(seed+4,j)*.651f);
                }
                for(int j=0;j<4;j++){
                    float x=(p.x+.594f+Rand(seed,j+106)*.568f)*(j%2==1?1:-1);
                    Bush(t,x,(j<2?-1:1)*(2.301f+.94f*Rand(j,seed*7)),seed+61+j,.742f+.544f*Rand(seed+106,j));
                }
                if(row==0){
                    float start=-(tight-1.38f),finish=away-1.464f;
                    if(seed%3!=0){
                        Fence(t,(start+finish)*roomy*.5f,10.492f,0,finish-start,seed%2);
                    }else{
                        Fence(t,roomy*(start*.5f-.606f),10.492f,0,-start-1.21f,2);
                        Fence(t,roomy*(finish*.5f+.606f),10.492f,0,finish-1.21f,2);
                    }
                }
                float width=away-9.08f;
                if(number%3!=0)Fence(t,roomy*(7.629f+width*.5f),-road+1.089f,0,width,number%2);
                for(int k=0;k<5;k++){
                    float x=roomy*(8.189f+width*Rand(seed,236+k));
                    float z=-road+1.72f+Rand(seed,k+729)*1.031f;
                    Bush(t,x,z,seed+54+k,.653f+.477f*Rand(seed,k+52));
                }
            }
            public void Main(Vector3 site,int side,int lot,int number)
            {
                int seed=lot*17+(side==1?109:234);
                int code=6+(lot+(side>0?2:0))%4;
                var p=Layout(code);
                var t=House(p,site,side*90,seed,number,"River Road / "+(103+2*number));
                float road=Abs(site.x)-7.503f;
                float line=Abs(site.x)-(8.784f+.171f*Sin(lot*3.89f));
                float verge=side>0?6.896f:7.982f;
                Paths(t,p,number,0,road,-1.377f,-line-.293f);
                Garden(t,p,number,seed);
                for(int s=-1;s<=1;s+=2){
                    float run=verge-1.062f;
                    int kind=side<0&&lot==2?2:(lot+(side>0?1:2))%3;
                    Fence(t,s*(1.049f+run*.5f),-line,0,run,kind);
                    // Broken uneven runs of salal, with the plants grounded on the garden side
                    // of the sidewalk. Both the letterbox and pedestrian gap stay open.
                    for(int j=0;j<5;j++){
                        float x=s*(2.037f+(verge-2.481f)*(j+.25f*Rand(seed,j))/4.19f);
                        Bush(t,x,-line-.401f+Rand(j+61,seed)*.195f,seed+j+31*s,.657f+.387f*Rand(j+7,seed));
                    }
                    for(int j=0;j<3;j++)
                        Bush(t,s*(p.x*.612f+(j-1)*.739f),-p.z-.794f+.187f*Sin(j*1.5f),seed+115+j,.72f+.23f*Rand(j,seed));
                    Bush(t,s*(p.x+.647f),2.533f*Cos(lot+s),seed+s+25,1.284f);
                }
                if(lot%2==0){
                    float back=27.846f-Abs(site.x);
                    float len=line+back-1.714f;
                    var sign=side<0?1:-1;
                    Fence(t,sign*verge,(back-line)*.5f+.647f,90,len,(lot+1)%3);
                }
                if(lot%3==2||lot==0){
                    float back=28.421f-Abs(site.x);
                    Fence(t,0,back,0,verge*1.813f,lot%2);
                }
            }
        }
    }
}
