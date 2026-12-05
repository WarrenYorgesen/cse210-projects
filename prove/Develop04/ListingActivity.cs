
public class ListingActivity : Activity
{

    private List<string> _promtList = new List<string>();
    public ListingActivity()
    {
        SetActivityName("Listing Activity");
        SetDiscription("In this activity you write responses to a prompt to help you recognize several good things in a specific area in your life.");

        _promtList.Add("--- When have you felt the Holy Ghost this month? ---");
        _promtList.Add("--- When did you help someone this week? ---");
        _promtList.Add("--- What did you improve at or learn this week that you didn't last week? ---");
        _promtList.Add("--- What beautiful or noteworthy things did you notice today? ---");
    }
    public void StartActivity()
    {
        DisplayStartActivityMessage();
        Console.WriteLine("Get ready...");
        Wait(2);
        Console.WriteLine();
        Console.WriteLine("List as many responses you can to the following prompt:");
        int randomIndex = Random.Shared.Next(_promtList.Count);
        Console.WriteLine(_promtList[randomIndex]);
        Console.WriteLine();
        Console.Write("You may begin in: ");
        CountDown(5);
        Console.WriteLine();
        int length = GetActivityLength();
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(length);
        int amount = 0;
        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            Console.ReadLine();
            amount++;
        }
        Console.WriteLine();
        Console.WriteLine($"You wrote {amount} items!");
        Console.WriteLine();
        Console.WriteLine("Well done!");
        Wait(5);
        DisplayEndActivityMessage();
    }
}