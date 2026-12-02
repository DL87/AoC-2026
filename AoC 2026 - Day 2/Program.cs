var remainingWaypoints = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";
var instructions = "obovrbrrorbybvborbybobrrbyoryyorbboyrybyyryvbyvoryyboyrbrvoobyrbroryoyobvvyooybbyvorvryvroororoooobbyvyryvboryyvbyvvorrbbryobooovvvyrvbobryyvbrobrrybbryrovbvoorooyrrborbrobrrbyvrryyrooborvrvrvrrrbryroybbrybyorbvyrrrybybrroyborryoyrboobbyybbyyvooryrrbvvborybyrororovyvvroyboybvovovvbrvvvoybbrrryoryrbyrbroboyorboyvvyrvbrvyrorryoovyrbrrobrrooobybbbbbbyoyorryrrovbyybbbyroobbyryroorvbvrrbboyyyrvbobybvybyyrrorbyyyyboyyybvryvoobvybovobrrrovbovrvoyrvvbyobbyorbbrybbyryyvovobororyrvyrrroyyvbyyorrrrrbyyryyoovvrrovobovoyyrobboyobybvryybyybyrbovooyyvrrrbrrybooybrvyyoryyoroyybvyvorvvbyyoyvovbbyrvbovrbyvoyrvbvvooyoryyrrbbbyobovrvvyoyrrbyyrvvbybvyobovbyyvorobrybbrorrbbbrvorvoyyybryrrrrbrobyyyrbbryvvobbbvybvvbrrbbrrrorrvyrbbrrbrrrbvbvbrbbbyvrorvoyovroyyryyvbbyybvoyybbyrobyobrbvbyybyyryrvbyrbrbrbyorybyyorryybrrbrbvyyvbbvyybvyoobyrvbovborbbyoybrrvyyvbyvrborvrbbbryvyryyoyvrvyrvyyrrybrorovovbvvvobooyvrvbyyoyrybrrobbvybvvvbryobboyrbrbyoyvvvboybrbrbbobybyyrbroyvbyvovrvbvbooovovbryobovrrryoryrybrybbvrvyrbvybrbrobobbyovrbbrrbbbryyorrbbvbyyorvvrrbbbborbovvrovvorooorro";

//Step 2
instructions = RearrangeInstructions(instructions);


var totalSteps = 0;
instructions.ToList().ForEach(i =>
{
    var nextIndex = 1 + remainingWaypoints[1..].IndexOf(i);
    totalSteps += nextIndex;
    remainingWaypoints = remainingWaypoints.Substring(nextIndex) + remainingWaypoints.Substring(0, nextIndex);
});

Console.WriteLine($"Total Steps: {totalSteps}");

string RearrangeInstructions(string instructions)
{
    const string waypointOrder = "roygbv";

    return new string(instructions
        .GroupBy(instruction => instruction)
        .OrderByDescending(group =>
        {
            var targetIndex = waypointOrder.IndexOf(group.Key);
            return targetIndex == 0 ? waypointOrder.Length : targetIndex;
        })
        .SelectMany(group => group)
        .ToArray());
}



