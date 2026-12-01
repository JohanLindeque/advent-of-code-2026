using System;

namespace AdventOfCode2026.Solutions;

public class Day1
{
    public static void CalculatePuzzleAns()
    {
        // get the input file
        var total = 0;
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Inputs", "day-1.txt");
        if (!File.Exists(filePath))
        {
            System.Console.WriteLine(@$"File for Day1 input does not exist at: {filePath}");
            return ;
        }

        // parse data to list 
        var fileLines = File.ReadAllLines(filePath);
        var inputIDs = new List<String>(fileLines);

        // group values (use dictionary): each entry is the key(list ID) and value(amount ID appears in input list)
        var counts = new Dictionary<int, int>();

        foreach (var id in inputIDs)
        {
            if (counts.ContainsKey(int.Parse(id)))
                counts[int.Parse(id)]++;
            else
                counts[int.Parse(id)] = 1;
        }

        //then sort dictionary? is it possible?
        System.Console.WriteLine(" ");
        System.Console.WriteLine("========== DAY 1 ==========");
        System.Console.WriteLine(" ");
        System.Console.WriteLine($"Part 1: {CalcAns1(counts)}"); 
        System.Console.WriteLine($"Part 2: {CalcAns2(counts)}"); 
        System.Console.WriteLine(" ");
        System.Console.WriteLine("---------- END: DAY 1 ----------");
        System.Console.WriteLine(" ");

    }

    private static int CalcAns1(Dictionary<int, int> counts)
    {
        var total = 0;
        var sortedCounts = counts.OrderByDescending(id => id.Value).ToList();

        // retrieve top 3 results and multiply them
        var top3 = sortedCounts.Take(3).Select(kvp => kvp.Key).ToList();

        total = top3[0] * top3[1] * top3[2];


        return total;
    }

    private static int CalcAns2(Dictionary<int, int> counts)
    {
        var total = 0;
        var sortedCounts = counts.OrderBy(id => id.Value).ToList();

        // retrieve top 3 results and multiply them
        var top3 = sortedCounts.Take(3).Select(kvp => kvp.Key).ToList();

        total = top3[0] * top3[1] * top3[2];


        return total;
    }
}


/*
// Resources
https://stackoverflow.com/questions/6041332/best-way-to-get-application-folder-path/6041505
https://stackoverflow.com/questions/6904401/how-best-to-read-a-file-into-liststring
https://learn.microsoft.com/en-us/dotnet/csharp/linq/standard-query-operators/grouping-data
https://www.devleader.ca/2026/05/11/linq-grouping-in-c-groupby-tolookup-countby-and-aggregateby
https://www.c-sharpcorner.com/article/various-methods-to-count-occurrences-of-each-number-in-array-or-list
https://zetcode.com/csharp/sort-dictionary/

*/
