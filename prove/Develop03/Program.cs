using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        List<string> scriptureList = new List<string>();
        scriptureList.Add(@"45 And charity suffereth long, 
        and is kind, and envieth not, and is not puffed up, 
        seeketh not her own, is not easily provoked, thinketh no evil, 
        and rejoiceth not in iniquity but rejoiceth in the truth, 
        beareth all things, believeth all things, hopeth all things, endureth all things.");
        
        scriptureList.Add(@"46 Wherefore, my beloved brethren, 
        if ye have not charity, ye are nothing, for charity never faileth. 
        Wherefore, cleave unto charity, which is the greatest of all, for all things must fail—");

        scriptureList.Add(@"47 But charity is the pure love of Christ, 
        and it endureth forever; and whoso is found possessed of it at the last day, 
        it shall be well with him.");
        
        Reference reference = new Reference("Moroni", 7, 45, 47);
        Scripture scripture = new Scripture(scriptureList, reference);

        scripture.Display();

        string input;
        bool quitProgram = false;

        while (quitProgram == false)
        {
            Console.WriteLine();
            Console.WriteLine("Press enter to remove 3 words");
            Console.WriteLine("Type quit to end the program");
            Console.WriteLine();
            input = Console.ReadLine();
            if (input != "quit")
            {
                scripture.HideWords(3);
                Console.Clear();
                scripture.Display();
            }
            else
            {
                quitProgram = true;
            }
        }
    }
}