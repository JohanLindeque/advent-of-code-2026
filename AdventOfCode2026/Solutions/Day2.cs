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
            return ;
        }

        // parse data to list 
        var waypoints = File.ReadAllText(filePath);
        var program = waypoints.ToList();

        var count = 0;
        var pointer = 0;

        //Main loop : loop through program steps
        foreach (var instruction in program)
        {
            var found= false;
            var step = 0;

            // loop through infinite sequence of waypoints untill instruction found
            while (!found)
            {
                // loop through waypoints from pointer (last known location)
                for (int i = pointer +1; i < waypointsSplit.Count(); i++)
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

        

        System.Console.WriteLine(" ");
        System.Console.WriteLine("========== DAY 2 ==========");
        System.Console.WriteLine(" ");
        System.Console.WriteLine($"Part 1: {count}"); 
        // System.Console.WriteLine($"Part 2: {CalcAns2(counts)}"); 
        System.Console.WriteLine(" ");
        System.Console.WriteLine("---------- END: DAY 2 ----------");
        System.Console.WriteLine(" ");


    }
}


/*
// Resources
https://www.reddit.com/r/adventofcode/comments/1yb13ev/2026_day_2_part_1_no_code_yet_dont_understand_the/

*/
