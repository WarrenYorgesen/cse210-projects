
public class ChecklistGoal : Goal
{
    private int _completedAmount = 0;
    private int  _finalCompletionAmount = 0;
    private int _bonusPoints = 0;

    public override void initiateGoal()
    {
        base.initiateGoal();
        setfinalCompletionAmount();
        setBonusPoints();
    }

    public override int GetPoints()
    {
        if (_completedAmount == _finalCompletionAmount)
        {
            _completed = true;
            return _bonusPoints;
        }
        else
        {
            return base.GetPoints();
        }
    }

    public override int RecordGoal()
    {
        _completedAmount++;
        return GetPoints();
    }

    public void setfinalCompletionAmount()
    {
        Console.WriteLine("How many times to you have to complete this goal to finish it and get the bonus points?");
        _finalCompletionAmount = int.Parse(Console.ReadLine());
    }
    
    public void setBonusPoints()
    {
        Console.WriteLine("How many bonus points do you earn on completion?");
        _bonusPoints = int.Parse(Console.ReadLine());
    }

    public int getCompletionAmount()
    {
        return _completedAmount;
    }
    public int getFinalCompletionAmount()
    {
        return _finalCompletionAmount;
    }
    public int GetBonusPoints() 
    {
        return _bonusPoints;
    }
    public void setChecklistGoalDataFromLoadData(string name, string description, bool completed, int points, int completedAmount, int finalCompletionAmount, int bonusPoints)
    {
        setGoalDataFromLoadData(name, description, completed, points);
        _completedAmount = completedAmount;
        _finalCompletionAmount = finalCompletionAmount;
        _bonusPoints = bonusPoints;
    }
}