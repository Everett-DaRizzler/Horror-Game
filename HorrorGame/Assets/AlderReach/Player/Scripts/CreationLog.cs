namespace Alder
{
    public sealed partial class CreationPassage
    {
        // The maintenance ledger is indexed by the exact lock that disclosed
        // each entry. It can be reconstructed from one count on a late join.
        static readonly string[] names={
            "Intake No. 3","The survey line","The bell chamber","Dead lift","The fossil tide",
            "Cable exchange","The silver fault","The nursery","Isolation ward","Storm overflow"
        };
        static readonly string[] records={
            "17 MAY 1948   /   County water survey\nThe quarry went through a limestone roof. A dry shaft on River Road began filling from below. We sent a lamp down on piano wire. The second lamp underneath it was already lit.",
            "20 MAY   /   Field note, E. Bell\nEvery pale line in the rock is hollow. A drop of water at one end pushes air out the other. We can hear a boot hit the ground three streets over.",
            "22 MAY   /   Specimen 01\nThe white fringe is alive. It folded into the tread of my boot. I left it under a jar. By morning there were two right soles on the glass.",
            "28 MAY   /   Postscript\nThe well on Lot 33 shares a throat with the intake. The stones around it are loose. If anyone falls through, give the pumps a full hour before opening the storm drain.",
            "02 JUN   /   Shift survey\nFour men went down to mark the route. We tied a knot for every chamber. On the way out there were knots between ours. Small ones. As if tied with teeth.",
            "06 JUN   /   Sample ledger\nThe fringe feeds on iron in the runoff. Vibration tells it where to grow. On a silent night its skin stays smooth. After a train passes it grows rails.",
            "10 JUN   /   Survey party\nLeave the yellow edges clear. The bridge is gone in the middle. Run before you jump. There is a ladder back to the launch side if you miss.",
            "12 JUN   /   Foreman\nIt ran after us wearing the two right boots. A pale man with a second bend in each ankle. The two who walked out slowly passed within a yard of it. We call it a Treadler.",
            "18 JUN   /   Bell test\nThree different notes produced three different folds. The first brought up a rib. The second closed a hand around it. The third note came back in a boy's voice.",
            "19 JUN   /   Instrument shop\nThe thin one has skin clear through to the wires. Light it up and it turns its face to find the lamp. Shield the beam. We have started calling it the Wick.",
            "01 JUL   /   County requisition\nPlease send a spool of insulated cable and five mouthpieces. A voice travels farther through these pipes than the telephone line. I think we can warn the whole town.",
            "03 JUL   /   Wax cylinder label\nRecording A is the bell struck at noon. B is the breath taken by the operator just before he struck it. The rock gave us B again after he had gone home.",
            "07 JUL   /   Failed lift\nA power cut reversed the pumps. The flooded lower galleries drained into the limestone pores. Something like bone began growing around every bubble.",
            "08 JUL   /   Wire basket\nThe ceiling speaker was bolted in upside down. A white man grew down from it, head first. His heels have grown into the concrete.",
            "15 JUL   /   Shift change\nOne of the grilles grew a second set of bars overnight. Count them before squeezing through. Movement wakes the little mouths between them.",
            "19 JUL   /   Operator's card\nSome hang from the ceiling, opening in the draught. If the Rafter lets go, keep still. Even the movement of a single hand gives you away.",
            "02 AUG   /   Core 18\nThe lowest bands formed long before the town. You can see the tracks of animals here that have been gone for thousands of years. Every footfall leaves a mould.",
            "04 AUG   /   Infirmary\nWhen a shape is broken the filaments try the sound again. A wing on a human shoulder. A jaw that opens sideways. We kept the jars out of sight.",
            "09 AUG   /   Marked specimen\nIt takes an impression in three passes. First the weight. Then the way it moves. Last the sound it makes when it is afraid.",
            "11 AUG   /   Station keeper\nI tried a lullaby in front of an empty tray. The thing that grew there had the cradle's shape and my mother's hands.",
            "14 OCT 1968   /   Line order\nThe new warning network joins every house to North Spur. Old intake pipe underneath, copper pair above. We used the buried iron as a common earth.",
            "17 OCT   /   Crosstalk\nAt first only the exchange could hear it. Then it learned the order of the rings. People picked up and heard their own voices finish a sentence.",
            "19 OCT   /   Service report\nA line is still open from behind the mill. Something is playing an emergency call over and over. No one in the office recognises the callers.",
            "22 OCT   /   Lineman\nWe gave the stone a way to listen to an entire town at once. The forms that used to copy one heel or a wing now have whole days of a life to work from.",
            "03 MAR 1981   /   Mirror gallery\nA work light threw my shadow across the silver seam. It rose from the wall on the wrong side. When I held it in sight, it stopped moving.",
            "11 MAR   /   Film test\nFirst exposure, my coat. Second exposure, the back of my head. Third, the face I used to have before the accident. Which picture did it use?",
            "13 MAR   /   Polished ore\nLight fixes some of the film in place. That is why the upright ones wait until you turn your head. The older Wicks still follow the light.",
            "18 MAR   /   Sealed parcel\nI sent the negatives to Hal. If you can see the fork in the birch behind it, the shape in the woods is already taller than the survey poles.",
            "04 NOV 1996   /   Hal\nI found five beds under the houses. Each had a little plug of limestone in the shape of a tongue. One was warm enough to steam.",
            "05 NOV   /   Hal\nThe new things come out human-sized. They practise getting dressed by opening and closing a skin that looks like clothing. Sometimes the pocket is on the inside.",
            "06 NOV   /   Hal\nI played them half a tape from the mill. They gave me the other half. On it a search party decides who should jump into my well first.",
            "07 NOV   /   Hal\nThe white fringe built the bones. The pipes taught them our voices. I still cannot account for what they remember about tomorrow.",
            "08 NOV   /   Intake quarantine\nWe cut the cable and welded the upper grates. The handprints continued on the far side. The old well leads above the barrier.",
            "09 NOV   /   Watch clerk\nSpent the night reading names over the public address system to check the missing. At dawn there was one body standing beneath each speaker.",
            "10 NOV   /   Hal\nThe tall one got out tonight. It brought its hands up after I did. A smaller one stayed behind and kept my wife's voice. It asked me to shut the door.",
            "11 NOV   /   Dispatch\nIf an emergency call goes out over North Spur, every buried line will ring. The line test says five people are already waiting at the other end.",
            "12 NOV   /   Storm works\nKeep the regulator open. The water outside the last grate runs hard for an hour after the first fall. The gauge reads the remaining head.",
            "13 NOV   /   Hal\nI hid the shed key with the photographs. My neighbours can put the numbers together. When the fortieth lamp turns green, check the last four cabinets for the other side of the tape.",
            "14 NOV   /   Carbon copy\nWe have a name for the first five now. Not one of the names belongs to anyone who lived here. All five are on the list for a search that has yet to start.",
            "NO DATE   /   My handwriting\nCrawl under the broken grate and come up by Hal's house. Check the map for the next lead. If the voice at the relay asks how many of you came back, count twice."
        };
        // Each tag belongs to an experiment on the player's left. The object
        // remains in view while the player reads the slip under the tray.
        static readonly string[] specimens={
            "Two right boots","Rail section","Listening horn","Return pipe","First hand",
            "Exchange test","Silver film","Mouthpiece","Line to River Road","Empty cast"
        };
        static readonly string[] tags={
            "Bell, 22 May   /   The boot on the right is mine. The other grew in the tray. Even the place where my heel wore through is there. I only stepped in the water once.",
            "Freight test   /   Iron filings in both jars. One on felt, one on the floor. By the time the last car went overhead the jar on the floor held four inches of track.",
            "Sound test   /   At noon the bell set the horn humming. A fold rose in the white film for each stroke. I put a finger against it and felt a thirteenth.",
            "Pump 4   /   I sawed through this pipe at the bend. The white stuff splits like bone. The red inside runs all the way back to the intake, against the flow.",
            "Dr Morrow   /   Played the recording of my wedding ring tapping the sink. A finger came up under the ring. When I pulled the plug the other four closed around mine.",
            "North Spur   /   Every phone in town shares this earth wire. The receiver records both ends of every call. The reels are still turning with the batteries out.",
            "Exposure 3   /   Light hardens the layers. While the lamp is on, the face stays still. For the next exposure I left it off for six seconds. The face turned to the door.",
            "Nursery   /   Played a woman asking for her son. First a mouth formed against the brass. By the third call it had her teeth. She lost the front one in April. So did this.",
            "Hal   /   I called my house. The hand in the tray picked up. I could feel the cord twitch every time I spoke. Then it asked me to come downstairs.",
            "Last round   /   The skin opens neatly behind the ears. Five empty ones by the drain. Wet footprints going up the wall to the old well. The sixth set are coming down."
        };
        static readonly string[] warnings={
            "TREADLER   /   It follows running feet. Walk or stand still.",
            "WICK   /   It seeks a lit torch. Turn your light off with F.",
            "RAFTER   /   Hold perfectly still until it leaves."
        };
        static readonly string[] repairNotes={
            "Begin with the single pipes along the edges. A line facing out of the frame can never receive water.",
            "Keep filling one vessel and pouring into the other. Empty the receiver only when it is full.",
            "The row above is fixed by pressing below its dark lights. The choice of first row determines the last.",
            "Use the longest runs first. A line marked zero has no filled squares. A full run touches both ends.",
            "Work from the inlet and change one bend at a time. An amber mark shows that light reaches a tile.",
            "Start with the largest weights. Subtract them from the target and look for a pair that matches the difference.",
            "Finish the top row before rotating the last two rows. A tile can move only if its edge touches the gap.",
            "Start with the row with the fewest clean squares. Every seal rules out its column and its four diagonal neighbours.",
            "A view of one needs the tallest vent on that edge. A full count means strictly increasing height away from you.",
            "Set the left wheel to zero first. Once you move to its right, it can no longer be disturbed."
        };
    }
}
