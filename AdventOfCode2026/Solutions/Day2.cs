using System;
using System.Reflection;

namespace AdventOfCode2026.Solutions;

public class Day2
{
    public static void CalcRobotTravelDistance()
    {
        // get program input
        var points = "roygbv";
        var waypointsSplit = points.ToList();

        // get puzzle inputs

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Inputs", "day-2.txt");
        if (!File.Exists(filePath))
        {
            System.Console.WriteLine(@$"File for Day1 input does not exist at: {filePath}");
            return;
        }

        // parse data to list 
        var waypoints = File.ReadAllText(filePath);
        var program = waypoints.ToList();

        var part1 = CalcDistance(waypointsSplit, program);

        var optimizedProgram = RearrangeInstuctions(waypointsSplit, program);
        var part2 = CalcDistance(waypointsSplit, optimizedProgram);
        
        ;
        System.Console.WriteLine(" ");
        System.Console.WriteLine("========== DAY 2 ==========");
        System.Console.WriteLine(" ");
        System.Console.WriteLine($"Part 1: {part1}");
        System.Console.WriteLine($"Part 2: {part2}");
        System.Console.WriteLine(" ");
        System.Console.WriteLine("---------- END: DAY 2 ----------");
        System.Console.WriteLine(" ");


    }

    private static int CalcDistance(List<char> waypointsSplit, List<char> program)
    {
        var count = 0;
        var pointer = 0;


        //Main loop : loop through program steps
        foreach (var instruction in program)
        {
            var found = false;
            var step = 0;

            // loop through infinite sequence of waypoints untill instruction found
            while (!found)
            {
                // loop through waypoints from pointer (last known location)
                for (int i = pointer + 1; i < waypointsSplit.Count(); i++)
                {
                    step++;

                    if (waypointsSplit[i] == instruction)
                    {
                        pointer = i;
                        count += step;
                        found = true;

                        break;
                    }
                }
                if (!found)
                {
                    // if we need to start looping through waypoints again, reset pointer
                    pointer = -1;
                }

                // debug - catch infinite loops
                if (step == 20)
                    throw new Exception("infinity on its way bro");

            }
        }

        return count;
    }

    private static List<char> RearrangeInstuctions(List<char> waypointsSplit, List<char> program)
    {
        var toArrange = waypointsSplit.ToList();

        // reverse waypoints but keep 'r' first - as it is starting point
        toArrange.Reverse(1, toArrange.Count() - 1);

        var optimizedProgram = new List<char>();

        foreach (var instruct in toArrange)
        {
            var appears = program.Count(p => p == instruct);

            for (int i = 0; i < appears; i++)
            {
             optimizedProgram.Add(instruct);   
            }
        }

        return optimizedProgram;
    }
}


/*
// Resources
https://www.reddit.com/r/adventofcode/comments/1yb13ev/2026_day_2_part_1_no_code_yet_dont_understand_the/
https://algomaster.io/learn/dsa/counting-sort
https://stackoverflow.com/questions/16978734/how-can-i-count-the-number-of-the-same-value-on-list-in-c-sharp
https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.reverse?view=net-10.0
https://www.tutorialspoint.com/article/how-to-join-two-lists-in-chash
https://stackoverflow.com/questions/34990924/what-is-the-quickest-way-to-create-an-independent-duplicate-of-a-list-not-the-o

*/



/*
NOTES

    Part 2:
    // roygbv roygbvroygbvroygbvroygbvroygbvroygbvroygbv
    // idea:
        1. build dictionary: key [instruction] : value [count it appears]    
        2. take first instruction in program, 
            > populate new list with key the amount of times it appears
            > determine next instruction furthest away != instruction. (instruct next apearance -1)
            > if next instuction has a count >= 1 use it, if 0 skip and continue search 
        3. start loop again  
*/


