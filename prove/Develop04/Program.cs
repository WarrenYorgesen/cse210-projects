using System;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectingActivity reflectingActivity = new ReflectingActivity();
        ListingActivity listingActivity = new ListingActivity();

        while (running == true)
        {
            Console.Clear();
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflecting Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. Quit");
            string choiceString = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(choiceString) || choiceString.Any(char.IsLetter))
            {
                continue;
            }
            int choice = int.Parse(choiceString);
            if (choice == 1)
            {
                breathingActivity.StartActivity();
            }
            if (choice == 2)
            {
                reflectingActivity.StartActivity();
            }
            if (choice == 3)
            {
                listingActivity.StartActivity();
            }
            if (choice == 4)
            {
                running = false;
            }
            
        }
    }
}