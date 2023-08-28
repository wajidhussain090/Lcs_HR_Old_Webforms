/// <summary>
/// Summary description for ShiftFlags
/// </summary>
using System.Collections.Generic;
public class ShiftFlags
{  
    Dictionary<string, string> statusCollection = new Dictionary<string, string>{ 
     {"RA","Rule Absent"},
     {"N","Normal"},
     {"NO","Not Out"},
     {"A","Absent"},
     {"L","Late"},
     {"E","Early"},
     {"NI","Not In"},
     {"HD","Half Day"},
     {"LE","Leave"}
    };
    string statusValue = "";
    public string this[string statusCode]
    {

        get
        {
            if(statusCollection.TryGetValue(statusCode, out statusValue))
            {
                return statusValue;
            }
            return statusValue;
        }
    }
    public static string Normal
    {
        get { return "N"; }
    
    }

    public static string Late
    {
        get { return "L"; }

    }

    public static string NotIn
    {
        get { return "NI"; }

    }

    public static string NotOut
    {
        get { return "NO"; }

    }

    public static string Early
    {
        get { return "E"; }

    }
    public static string RuleAbsent
    {
        get { return "RA"; }

    }
    public static string Absent
    {
        get { return "A"; }

    }
    public static string HalfDay
    {
        get { return "HD"; }

    }
    public static string Leave
    {
        get { return "LE"; }

    }
}