
using System.Drawing;
using System.Runtime.CompilerServices;

public class Goal
{
    protected bool _completed = false;
    private string _name = "";
    private string _description;
    private int _points = 100;

    public virtual void initiateGoal()
    {
        setGoalName();
        setGoalDescription();
        setGoalPoints();
    }
    public string getName()
    {
        return _name;
    }
    public string getDescription()
    {
        return _description;
    }
    public void setGoalName()
    {
        Console.WriteLine();
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        _name = name;
    }
    public void setGoalDescription()
    {
        Console.WriteLine();
        Console.Write("What is a short description of your goal? ");
        string description = Console.ReadLine();
        _description = description;
    }
    public void setGoalPoints()
    {
        Console.WriteLine();
        Console.Write("How many points is this goal worth? ");
        int points = int.Parse(Console.ReadLine());
        _points = points;
    }
    public virtual int RecordGoal()
    {
        _completed = true;
        return GetPoints();
    }
    public virtual int GetPoints()
    {
        return _points;
    }
    public bool isCompleted()
    {
        return _completed;
    }
    public void setGoalDataFromLoadData(string name, string description, bool completed, int points)
    {
        _name = name;
        _description = description;
        _completed = completed;
        _points = points;
    }
}