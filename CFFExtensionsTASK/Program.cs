using System;
using CFFExtensionsTASK;

class Program
{
    static void Main(string[] args) // 🔹 
    {
        int number = 6;
        bool oddResult = number.IsOdd(); 
        Console.WriteLine($"Odd metodu netice :{oddResult}");
        bool evenResult = number.IsEven();   
        Console.WriteLine($"Even metodu netice :{evenResult}");
        string str = "salam necesen";
        Console.WriteLine("Hasdigit metodu: "+str.HasDigit());
        string pass = "salamnecesen12332";
        Console.WriteLine("CheckPassword: "+pass.CheckPassword());
        string newstr = "salamnecesen12332";
        Console.WriteLine("Capitalize: "+newstr.Capitalize());
        string newpass = "salamnecesen12332";
        Console.WriteLine("CustomSubstring "+newpass.CustomSubstring(5));
        string sentence = "Asiman Muellim bal yazin :)";
        Console.WriteLine("CustomSubstring: "+ sentence.CustomContains("lam"));


    }
}