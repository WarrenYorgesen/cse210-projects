
public class FileManage
{

    public void save(string file, List<Goal> goalList, int points)
    {
        File.WriteAllText(file, "");
        int totalPoints = points;
        File.AppendAllText(file, totalPoints.ToString() + Environment.NewLine);

        foreach (Goal goal in goalList)
        {
            //string convertedList = string.Join("~@%", itemString) + Environment.NewLine;

            string itemString = "";
            if (goal is EternalGoal)
            {
                itemString += "EternalGoal";
            }
            else if (goal is ChecklistGoal)
            {
                itemString += "ChecklistGoal";
            }
            else if (goal is Goal)
            {
                itemString += "Goal";
            }
            itemString += "~@%";
            itemString += goal.getName();
            itemString += "~@%";
            itemString += goal.getDescription();
            itemString += "~@%";
            itemString += goal.isCompleted();
            itemString += "~@%";
            itemString += goal.GetPoints();
            if (goal is ChecklistGoal)
            {
                ChecklistGoal checkListGoal = goal as ChecklistGoal;
                itemString += "~@%";
                itemString += checkListGoal.getCompletionAmount();
                itemString += "~@%";
                itemString += checkListGoal.getFinalCompletionAmount();
                itemString += "~@%";
                itemString += checkListGoal.GetBonusPoints();
            }

            File.AppendAllText(file, itemString + Environment.NewLine); 
        }

    }
    public List<Goal> loadGoals(string file)
    {
        if (File.Exists(file))
        {
            List<Goal> goalList = new List<Goal>();
            foreach (string line in File.ReadLines(file))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }
                List<string> list = line.Split("~@%").ToList();
                if (int.TryParse(list[0], out _))
                {
                    continue;
                }
                else if (list[0] == "Goal")
                {
                    Goal goal = new Goal();
                    Boolean boolean = false;
                    if (list[3] == "True")
                    {
                        boolean = true;
                    }
                    goal.setGoalDataFromLoadData(list[1], list[2], boolean, int.Parse(list[4]));
                    goalList.Add(goal);
                }
                else if (list[0] == "EternalGoal")
                {
                    EternalGoal eternalGoal = new EternalGoal();
                    Boolean boolean = false;
                    eternalGoal.setGoalDataFromLoadData(list[1], list[2], boolean, int.Parse(list[4]));
                    goalList.Add(eternalGoal);
                }
                else if (list[0] == "ChecklistGoal")
                {
                    ChecklistGoal checklistGoal = new ChecklistGoal();
                    Boolean boolean = false;
                    if (list[3] == "True")
                    {
                        boolean = true;
                    }
                    checklistGoal.setChecklistGoalDataFromLoadData(list[1], list[2], boolean, int.Parse(list[4]), int.Parse(list[5]), int.Parse(list[6]), int.Parse(list[7]));
                    goalList.Add(checklistGoal);
                }
                
            }
            return goalList;
        }
        else
        {
            Console.WriteLine($"The file {file} does not exist!");
            return null;
        }
    }

    public int loadPoints(string file)
    {
        if (File.Exists(file))
        {
            string firstLine = File.ReadLines(file).FirstOrDefault();
            if (int.TryParse(firstLine, out int number))
                {
                    return number;
                }
            else
            {
                return 0;
            }
        }
        else
        {
            Console.WriteLine($"The file {file} does not exist!");
            return 0;
        }
    }
}