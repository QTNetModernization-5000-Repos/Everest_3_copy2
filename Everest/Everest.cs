using System;

// Implementation of the required libraries
class FujiLibrary
{
    public bool Check(string str)
    {
        return str == "fuji";
    }
}

class MatterhornLibrary
{
    public bool Check(string str)
    {
        return str == "matterhorn";
    }
}

class Everest{

    public static bool Check(string str)
    {
        FujiLibrary fuji = new FujiLibrary();
        MatterhornLibrary matterhorn = new MatterhornLibrary();
        return fuji.Check(str) || matterhorn.Check(str) || str == "everest";
    }
    
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("Check: " + Check(args[0]));
        }
        else
        {
            Console.WriteLine("Please provide an input.");
        }
    }
}