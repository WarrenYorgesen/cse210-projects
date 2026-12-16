
public class FileManage
{
    public void save(string file, string reviewType, string name, string description, string recommendation, string rating, List<QuestionAnswerData> questionList)
    {
        File.WriteAllText(file, "");
        string saveString = $"{reviewType}~@%{name}~@%{description}~@%{recommendation}~@%{rating}" + Environment.NewLine;
        File.AppendAllText(file, saveString);
        foreach (QuestionAnswerData data in questionList)
        {
            string question = data.GetQuestion();
            string answer = data.GetAnswer();
            string questionAndAnswer = $"{question}~@%{answer}" + Environment.NewLine;

            File.AppendAllText(file, questionAndAnswer); 
        }

    }
    public List<List<string>> load(string file)
    {
        if (File.Exists(file))
        {
            List<List<string>> nestedList = new List<List<string>>();
            foreach (string line in File.ReadLines(file))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }
                List<string> list = line.Split("~@%").ToList();
                nestedList.Add(list);
            }
            return nestedList;
        }
        else
        {
            Console.WriteLine($"The file {file} does not exist!");
            return null;
        }
    }
}