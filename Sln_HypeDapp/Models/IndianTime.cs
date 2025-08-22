using System;
using System.Data;
using System.Configuration;
using System.Web;


/// <summary>
/// Summary description for IndianTime
/// </summary>
public class IndianTime
{
    public static DateTime GetIndianTime()
    {
        return DateTime.UtcNow.AddMinutes(330);
    }
}
