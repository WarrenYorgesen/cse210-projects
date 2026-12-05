
using System.ComponentModel.DataAnnotations;
using System.Dynamic;

public class Activity
{
    private int _length;
    private string _activityName = "";
    private string _discription = "";
    private Spinner spinner = new Spinner();

    public string GetActivityName()
    {
        return _activityName;
    }
    public void SetActivityName(string activityName)
    {
        _activityName = activityName;
    }
    public string GetDiscription()
    {
        return _discription;
    }
        public void SetDiscription(string discription)
    {
        _discription = discription;
    }
    public int GetActivityLength()
    {
        return _length;
    }


    public void DisplayStartActivityMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_activityName}");
        Console.WriteLine();
        Console.WriteLine(_discription);
        Console.WriteLine();
        _length = RequestSetActivityLength();
    }

    public void DisplayEndActivityMessage()
    {
        Console.WriteLine();
        Console.WriteLine($"You have completed {_length} seconds of the {_activityName}");
        Wait(5);
    }

    public int RequestSetActivityLength()
    {
        Console.Write("How long, in seconds, would you like for your session? ");
        return int.Parse(Console.ReadLine());
    }

    public void Wait(int time)
    {
        DateTime startTime = DateTime.Now;
        DateTime endtime = startTime.AddSeconds(time);
        while (DateTime.Now < endtime)
        {
            spinner.NextRotation();
            Thread.Sleep(250);
        }
        spinner.clearSpinner();
    }

    public void CountDown(int number)
    {
        while (number > 0)
        {
            Console.Write(number);
            Thread.Sleep(1000);
            number -= 1;
            Console.Write("\b \b");
        }
    }

}