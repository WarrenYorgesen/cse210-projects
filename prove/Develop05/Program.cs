using System;
using System.Data.Common;
using System.Drawing;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        List<Goal> goalList = new List<Goal>();
        FileManage fileManage = new FileManage();

        string stringChoice = "";
        int choice = 0;
        int totalPoints = 0;
        bool runProgram = true;

        while (runProgram == true)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine($"You currently have {totalPoints} points.");
            Console.WriteLine();
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Goal");
            Console.WriteLine("6. Quit");
            stringChoice = Console.ReadLine();
            if (int.TryParse(stringChoice, out int number))
            {
                choice = number;
            }

            if (choice == 1)
            {
                Console.Clear();
                Console.WriteLine("What type of goal do you wish to make? ");
                Console.WriteLine("1. Simple Goal");
                Console.WriteLine("2. Eternal Goal");
                Console.WriteLine("3. Checklist Goal");

                choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Goal goal = new Goal();
                    goal.initiateGoal();
                    goalList.Add(goal);
                }
                else if (choice == 2)
                {
                    EternalGoal eternalGoal = new EternalGoal();
                    eternalGoal.initiateGoal();
                    goalList.Add(eternalGoal);
                }
                else if (choice == 3)
                {
                    ChecklistGoal checklistGoal = new ChecklistGoal();
                    checklistGoal.initiateGoal();
                    goalList.Add(checklistGoal);
                }
                continue;
            }
            if (choice == 2)
            {
                Console.Clear();
                for (int i = 0; i < goalList.Count; i++)
                {
                    string name = goalList[i].getName();
                    string description = goalList[i].getDescription();
                    string completed = " ";
                    if (goalList[i].isCompleted() == true)
                    {
                        completed = "X";
                    }
                    Console.Write($"[{completed}] {i}. {name} ({description})");
                    if (goalList[i] is ChecklistGoal)
                    {
                        ChecklistGoal checkListGoal = goalList[i] as ChecklistGoal;
                        Console.Write($"-- Currently completed: {checkListGoal.getCompletionAmount()}/{checkListGoal.getFinalCompletionAmount()}");
                    }
                    Console.WriteLine();
                }
                Console.Write("Press enter to return to menu");
                Console.ReadLine();
            }
            if (choice == 3)
            {
                Console.Clear();
                if (goalList.Count == 0)
                {
                    Console.WriteLine("You don't have any loaded goals to save!");
                    Console.Write("Press enter to continue: ");
                    Console.ReadLine();
                }
                else
                {
                    Console.Write("What is the file name you want to save to? : ");
                    string fileName = Console.ReadLine();;
                    fileManage.save(fileName, goalList, totalPoints);
                }
            }
            if (choice == 4)
            {
                Console.Clear();
                Console.WriteLine("Warning: Unsaved data will be lost.");
                Console.Write("What is the file name you want to load from? : ");
                string fileName = Console.ReadLine();
                totalPoints = fileManage.loadPoints(fileName);
                goalList = fileManage.loadGoals(fileName);
            }
            if (choice == 5)
            {
                Console.Clear();
                for (int i = 0; i < goalList.Count; i++)
                {
                    string name = goalList[i].getName();
                    Console.WriteLine($"{i}. {name}");
                }
                if (goalList.Count == 0)
                {
                    Console.WriteLine("You don't have any goals!");
                    Console.Write("Press enter to continue: ");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Which goal did you accomplish?");
                    choice = int.Parse(Console.ReadLine());
                    totalPoints += goalList[choice].RecordGoal();
                }
            }
            if (choice == 6)
            {
                runProgram = false;
            }
        }
    }
}