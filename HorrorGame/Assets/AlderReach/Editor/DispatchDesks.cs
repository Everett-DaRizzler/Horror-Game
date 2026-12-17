using UnityEngine;
using static Alder.Kit;

namespace Alder
{
    public static partial class InvestigationBuilder
    {
        static void DispatchDesks()
        {
            // The south post faces the arriving walker. The other tray faces up
            // River Road, leaving the bridge approach in view over the punch.
            Vector3 notice = V(-5.52f, 1.365f, -1.754f), punch = V(-5.629f, 1.218f, 1.288f);
            TransitTray(notice, 0, V(-6.012f, 1.365f, -1.53f), true);
            TransitTray(punch, 20, V(-6.012f, 1.218f, 1.53f), false);
            Place(Leaf.ShelterNotice, notice, 0, V(-5.25f, .18f, -3.4f),
                "form", "MILL EXTRA", "2:20 AM", "ALDER MARKET");
            Place(Leaf.ShelterSignal, punch, 20, V(-5.85f, .18f, .2f),
                "punch", "ROUTE 6", "CALL BACK", "ONE PER SHIFT");

            // On the customer's end of the laminate, between window and service bell.
            Place(Leaf.MarketRota, V(10.791f, 1.074f, 5.775f), 177, V(10.91f, .193f, 6.96f),
                "file", "LEAVE A LIGHT", "NIGHT ROUND", "WEST 153    EAST 171");

            // Preserve the site frames from LandmarkRooms and the newer CivicFinish
            // pass. Desk-local X runs to the reader's right, negative Z into the aisle.
            void Desk(int site, Vector3 basePoint, float turn, Vector3 item, Vector3 reader,
                Leaf id, string kind, string heading, string imprint, string detail)
            {
                Quaternion q = Quaternion.Euler(0, turn, 0);
                Vector3 At(Vector3 p) => Builder.World(site, basePoint + q * p);
                Place(id, At(item), Builder.headings[site] + turn, At(reader),
                    kind, heading, imprint, detail);
            }

            // Between the punched ledger and adding machine, clear of the angled chair.
            Desk(6, V(13.94f, .138f, 9.335f) + V(-.206f, .05f, 3.357f), 0,
                V(-.304f, .775f, -.281f), V(-.69f, .01f, -1.182f),
                Leaf.TallySlot, "slot", "ALL HOME", "CLOSE RUN", "NIGHT RETURNS");

            // End of tea table next to SIGN IN, outside the row of mugs.
            Desk(3, V(-7.192f, .48f, 5.345f), -90,
                V(-1.519f, .758f, -.177f), V(-1.519f, .01f, -1.105f),
                Leaf.HallRegister, "form", "WINDOW CHECKS", "NOV 6", "HEMLOCK LOOKOUT");

            // Lay the loose page over the survey chart between compass and pencil.
            // Approach through the gap between the scope tripod and the seat.
            Desk(5, V(-2.871f, .019f, 1.592f), 0,
                V(-.022f, .791f, -.114f), V(-.466f, .014f, -1.132f),
                Leaf.LookoutLog, "letter", "FIRE LOG", "1:51 AM", "RIVER ROAD");

            // Raised dispatch floor. Leave the mug and headset undisturbed.
            Desk(7, V(6.714f, .26f, 9) + V(2.612f, 0, -.52f), 90,
                V(.613f, .798f, -.18f), V(.711f, .01f, -1.171f),
                Leaf.RelayTranscript, "form", "NORTH SPUR", "TAPE 038", "SIDE B");

            // Workbench, in front of the oil cans, beside the folded rag.
            Desk(8, V(1.81f, 0, 7.953f), 90,
                V(-.182f, .926f, -.17f), V(-.182f, .011f, -1.175f),
                Leaf.PumpLog, "form", "PUMP HOUSE", "INTAKE WALK", "SHIFT LOG");

            // LandmarkShelves turned this worktop around. Use the corrected frame
            // below FIELD RECORDS, away from the interactive map by the entrance.
            Desk(9, V(.362f, 0, -4.567f), 180,
                V(.156f, 1.051f, -.165f), V(.156f, .034f, -1.186f),
                Leaf.RangerReport, "letter", "FERN CREEK", "TRACK SKETCH", "NORTH SPUR COPY");
        }

        // Clamp to the two original steel uprights. Keep these fittings visual
        // so neither the old shelter collider nor the evidence ray is displaced.
        static void TransitTray(Vector3 centre, float yaw, Vector3 upright, bool arrival)
        {
            var previous = Kit.local;
            var steel = M("254e46", "metal", .47f, .31f);
            var edge = M("b1b9b1", "metal", .59f, .64f);
            var ink = M("201f1b", "plain", .33f);
            var enamel = M("d9cfb4", "paint", .45f);
            var stripe = Glow("ff681e", arrival ? 14 : 5);
            var rotation = Quaternion.Euler(0, yaw, 0);
            Vector3 post = Quaternion.Inverse(rotation) * (upright - centre);
            float w = arrival ? .456f : .366f;
            float d = arrival ? .354f : .267f;
            float z = .5f * d;
            Group(arrival ? "Route 6 / mill extra bulletin" : "Route 6 / conductor's tray");
            try
            {
                Kit.local = Matrix4x4.TRS(centre, rotation, Vector3.one);
                void Part(float x, float y, float depth, float width, float h, float length, Material mat)
                    => Box(V(x, y, depth), V(width, h, length), mat);

                foreach (float h in new[] { -.05f, -.291f })
                {
                    Part(post.x, h, post.z, .09f, .062f, .091f, steel);
                    Rod(post + V(-.052f, h, 0), post + V(.053f, h, 0), .012f, edge, 6);
                }
                Beam(post + V(0, -.046f, 0), V(.106f, -.046f, .041f), .043f, .047f, steel);
                Beam(post + V(0, -.293f, 0), V(.074f, -.053f, .05f), .026f, .032f, edge);
                Part(0, -.014f, 0, w, .028f, d, steel);
                Part(0, -.014f, -z, w, .016f, .004f, stripe);
                Part(0, .004f, -z, w, .008f, .006f, edge);
                for (int side = -1; side <= 1; side += 2)
                    Part(side * (w - .007f) / 2, .007f, 0, .007f, .014f, d, steel);

                float height = arrival ? .357f : .181f;
                Part(0, height/2, z, w, height, .017f, steel);
                Part(0, height/2, z-.01f, w-.019f, height-.019f, .006f, arrival ? stripe : enamel);
                for (int side = -1; side <= 1; side += 2)
                    for (int end = 0; end < 2; end++)
                        Rod(V(side*(w/2-.023f), .024f+end*(height-.048f), z-.012f),
                            V(side*(w/2-.023f), .024f+end*(height-.048f), z-.017f), .006f, edge, 6);
                if (arrival)
                {
                    Text("ROUTE 6", V(0, .302f, z-.015f), .032f, ink);
                    Part(0, .264f, z-.014f, .374f, .005f, .001f, ink);
                    Text("MILL EXTRA", V(0, .2f, z-.015f), .052f, ink);
                    Text("2:20 AM", V(0, .117f, z-.015f), .042f, ink);
                    Text("SEE NOTICE BELOW", V(0, .045f, z-.015f), .02f, ink);
                }
                else
                {
                    Text("ROUTE 6", V(0, .129f, z-.015f), .028f, ink);
                    Text("CALL BACK", V(0, .072f, z-.015f), .037f, ink);
                    Part(0, .029f, z-.014f, .242f, .009f, .001f, stripe);
                }
                Flush(false);
            }
            finally { Kit.local = previous; }
        }
    }
}
