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
Console.WriteLine($"Dictionary has {IDDict.Capacity} unique entries");
var sortedDict = from entry in IDDict orderby entry.Value ascending select entry;
foreach (var i in sortedDict)
{
    Console.WriteLine($"{i.Key}: {i.Value} instances");
}
