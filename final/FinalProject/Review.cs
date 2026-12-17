
using System.Security.Cryptography;

public class Review
{
    protected string _reviewType = "";
    private string _mediaName = "";
    private string _description = "";
    private string _recommendation = "";
    private string _rating = "";
    protected List<string> _questionStrings = new List<string>();
    private List<QuestionAnswerData> _questionList = new List<QuestionAnswerData>();


    public Review()
    {
        _reviewType = "media";
    }

    
    public virtual void FillQuestionList()
    {
        _questionStrings.Add($"Was there a discernible message to the {_reviewType}? If so, what was it? ");

        // foreach (string question in _questionStrings)
        // {
        //     QuestionAnswerData QAD = new QuestionAnswerData();
        //     QAD.SetQuestion(question);
        //     _questionList.Add(QAD);
        // }
    }

    
    public void StartReview()
    {
        Console.Clear();
        Console.WriteLine($"What is the name of the {_reviewType}? ");
        _mediaName = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("What is a brief description? ");
        _description = Console.ReadLine();

        Console.WriteLine();
        AskQuestions();
        FinalReviewQuestions();
    }


    public void AskQuestions()
    {
        foreach (QuestionAnswerData data in _questionList)
        {
            Console.Clear();
            Console.WriteLine(data.GetQuestion());
            data.SetAnswer(Console.ReadLine());
        }
    }

    
    public void FinalReviewQuestions()
    {
        Console.Clear();
        Console.WriteLine($"Would you recommend {_mediaName} to others? (yes) or (no)");
        bool loop = true;
        while (loop == true)
        {
            string answer = Console.ReadLine();
            if (answer.ToLower() == "yes")
            {
                _recommendation = "Would recommend";
                loop = false;
                continue;
            }
            else if (answer.ToLower() == "no")
            {
                _recommendation = "Would not recommend";
                loop = false;
                continue;
            }

            Console.WriteLine("Whoops, what you typed in was not a (yes) or a (no)!");
        }
        Console.Clear();
        Console.WriteLine("What would you rate it out of 10?");
        _rating = Console.ReadLine();
    }


    public void AddToQAList(QuestionAnswerData QAD)
    {
        _questionList.Add(QAD);
    }

    public List<QuestionAnswerData> GetQAList()
    {
        return _questionList;
    }

    public void DisplayFinishedReview()
    {
        Console.Clear();
        Console.Write("\x1b[3J"); //Had to add this since there was a weird bug where stuff that I cleared using Console.clear() would come back when displaying a second review in one session.
        Console.WriteLine(_mediaName);
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();
        Console.WriteLine($"Rating: {_rating}/10");
        Console.WriteLine(_recommendation);
        Console.WriteLine();
        Console.WriteLine();

        foreach (QuestionAnswerData data in _questionList)
        {
            Console.WriteLine(data.GetQuestion());
            Console.WriteLine(data.GetAnswer());
            Console.WriteLine();
        }
    }


    public string GetReviewType()
    {
        return _reviewType;
    }

    public string GetMediaName()
    {
        return _mediaName;
    }

    public string GetDescription()
    {
        return _description;
    }

    public string GetRecommendation()
    {
        return _recommendation;
    }

    public string GetRating()
    {
        return _rating;
    }




    public void SetMediaName(string mediaName)
    {
        _mediaName = mediaName;
    }

    public void SetDescription(string description)
    {
        _description = description;
    }

    public void SetRecommendation(string recommendation)
    {
        _recommendation = recommendation;
    }

    public void SetRating(string rating)
    {
        _rating = rating;
    }

}