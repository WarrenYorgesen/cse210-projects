
public class BreathingActivity : Activity
{

    public BreathingActivity()
    {
        SetActivityName("Breathing Activity");
        SetDiscription("In this activity you will breath in and out slowly at set intervals. Try to clear your mind as you breath.");
    }
    public void StartActivity()
    {
        DisplayStartActivityMessage();
        Console.Clear();
        Console.WriteLine("Get ready...");
        Wait(2);
        Console.WriteLine();
        int length = GetActivityLength();
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(length);
        while (DateTime.Now < endTime)
        {
            Console.Write("Breath in...");
            CountDown(4);
            Console.WriteLine();
            Console.Write("Breath out...");
            CountDown(6);
            Console.WriteLine();
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine("Well done!");
        Wait(3);
        DisplayEndActivityMessage();

    }
}