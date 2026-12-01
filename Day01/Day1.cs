#!/usr/bin/env dotnet
//dict to store the IDs
Dictionary<int, int> IDDict = new Dictionary<int, int>();
foreach (string line in File.ReadLines(@"D:\AOC26\Day01\input.txt"))
{
    if (Int32.TryParse(line, out int currentID))
    {
        //if we see an ID we've seen before, increment count
        if (IDDict.ContainsKey(currentID))
        {
            IDDict[currentID]++;
        }
        else
        {
            //or init that ID with 0, so the next increment is not garbo
            IDDict.Add(currentID, 0);
        }
    }
}
Console.WriteLine($"Dictionary has {IDDict.Count} unique entries");
var sortedDict = from entry in IDDict orderby entry.Value ascending select entry;
foreach (var i in sortedDict)
{
    Console.WriteLine($"{i.Key}: {i.Value} instances");
}
Console.WriteLine($"Part 1:");
Console.WriteLine($"Therefore, the three most common IDs are: {sortedDict.ElementAt(IDDict.Count-1)}, {sortedDict.ElementAt(IDDict.Count-2)}, {sortedDict.ElementAt(IDDict.Count-3)}");
Console.WriteLine($"Multiplied, we get: {sortedDict.ElementAt(IDDict.Count-1).Key * sortedDict.ElementAt(IDDict.Count-2).Key * sortedDict.ElementAt(IDDict.Count-3).Key}");
Console.WriteLine($"Part 2:");
Console.WriteLine($"And the three least common IDs are: {sortedDict.ElementAt(0)}, {sortedDict.ElementAt(1)}, {sortedDict.ElementAt(2)}");
Console.WriteLine($"Multiplied, we get: {sortedDict.ElementAt(0).Key * sortedDict.ElementAt(1).Key * sortedDict.ElementAt(2).Key}");