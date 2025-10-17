
using System;
class Program
{
    static void Main()
    {
        TimeZone zone = TimeZone.CurrentTimeZone;
        DateTime local = zone.ToLocalTime(DateTime.Now);
        Console.WriteLine("I topiki ora einai: {0}", local);
        Console.ReadLine();
    }
}
