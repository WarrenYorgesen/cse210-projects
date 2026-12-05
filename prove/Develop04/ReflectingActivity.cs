
public class ReflectingActivity : Activity
{
    private List<string> _experiencePromptList = new List<string>();
    private List<string> _promptList = new List<string>();
    public ReflectingActivity()
    {
        SetActivityName("Reflecting Activity");
        SetDiscription("In this activity you relfect on good things in your life.");
        
        _experiencePromptList.Add("--- Think of a time when you did something really difficult. ---");
        _experiencePromptList.Add("--- Think of a time when you did something kind for someone. ---");
        _experiencePromptList.Add("--- Think of a time when you forgave someone. ---");
        _experiencePromptList.Add("--- Think of a time when you did an important task. ---");


        _promptList.Add("> How did you feel after you did it?  ");
        _promptList.Add("> How did you feel during it?  ");
        _promptList.Add("> If given the opportunity, would you do it again? Why?  ");
        _promptList.Add("> What would you do differently if you could go back in time and do it over again?  ");
        _promptList.Add("> What was your favorite thing about this experience?  ");
    }

    public void StartActivity()
    {
        DisplayStartActivityMessage();
        Console.Clear();
        Console.WriteLine("Get ready...");
        Wait(2);
        Console.WriteLine();
        int length = GetActivityLength();

        Console.WriteLine("Consider the following prompt:");
        int randomIndex = Random.Shared.Next(_experiencePromptList.Count);
        Console.WriteLine();
        Console.WriteLine(_experiencePromptList[randomIndex]);
        Console.WriteLine();
        
        Console.WriteLine("When you have something in mind, press enter to continue");
        Console.ReadLine();
        Console.Clear();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(length);
        List<string> tempList = [.. _promptList];

        while (DateTime.Now < endTime)
        {
            if (tempList.Count <= 0)
            {
                tempList = [.. _promptList];
            }
            int index = Random.Shared.Next(tempList.Count);
            Console.Write(tempList[index]);
            tempList.RemoveAt(index);
            Wait(10);
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine("Well done!");
        Wait(2);
        DisplayEndActivityMessage();

    }
}