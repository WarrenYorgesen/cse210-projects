
public class QuestionAnswerData
{
    private string _question = "";
    private string _answer = "";


    public void SetQuestion(string question)
    {
        _question = question;
    }
    public string GetQuestion()
    {
        return _question;
    }


    public void SetAnswer(string answer)
    {
        _answer = answer;
    }
    public string GetAnswer()
    {
        return _answer;
    }
}