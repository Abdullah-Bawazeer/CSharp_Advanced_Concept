using System;
using System.Diagnostics;
public class Program
{
    static void Main(string[] args)
    {
        string SourceName = "Abdullah Bawazeer";

        if(!EventLog.SourceExists(SourceName))
        {
            EventLog.CreateEventSource(SourceName, "Application");
            Console.WriteLine("Event Source is created.");
        }

        // log an Inforamtion event
        EventLog.WriteEntry(SourceName, "This is an information event", EventLogEntryType.Information);
        EventLog.WriteEntry(SourceName, "This is my Warning", EventLogEntryType.Warning);
        EventLog.WriteEntry(SourceName, "this is my error", EventLogEntryType.Error);

        Console.WriteLine("Event written in the log.");
        Console.ReadKey();
    }
}

