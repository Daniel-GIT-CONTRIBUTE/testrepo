using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class DataLogger
{

    string[] headers =
    {
        "ParticipantID",
        "Condition",
        "Virtuality",
        "IconSet",
        "Sequence",
        "Block",
        "Trial",
        "ObjectToSelect",
        "ObjectSelected",
        "Correct",
        "TimeStart",
        "TimeEnd",
        "ReadableTimeStamp"
    };

    public DataLogger() { } 

    public void SaveResultsToCSV(Result result)
    {

        string path = Path.Combine(Application.persistentDataPath, "SpatialMemoryResults"+result.Pid+".csv");
        bool fileExists = File.Exists(path);

        using (StreamWriter writer = new StreamWriter(path, true))
        {
            if (!fileExists)
            {
                writer.WriteLine(string.Join(",", headers));
            }

            writer.WriteLine($"{result.Pid}," +
                 $"{result.Condition}," +
                 $"{result.Virtuality}," +
                 $"{result.IconSet}," +
                 $"{result.Sequence}," +
                 $"{result.Block}," +
                 $"{result.Trial}," +
                 $"{result.ObjectToSelect}," +
                 $"{result.ObjectSelected}," +
                 $"{result.Correct}," +
                 $"{result.TimeStart}," +
                 $"{result.TimeEnd}," + 
                 $"{result.ReadableTimeStamp}");
        }

        Debug.Log("Results saved to CSV for block " + result.Block + " trial " + result.Trial);
    }


}