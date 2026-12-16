public class VideogameReview : Review
{
    public VideogameReview()
    {
        _reviewType = "Videogame";
        FillQuestionList();
    }
    public VideogameReview(bool fillQuestions)
    {
        _reviewType = "Videogame";
        if (fillQuestions == true)
        {
            FillQuestionList();
        }
    }

    public override void FillQuestionList()
    {
        base.FillQuestionList();
        _questionStrings.Add("What type of visuals is the game? (i.e. 2d, 3d, pixal art). Were they done well? Why or Why not? ");
        _questionStrings.Add("How long was the game? Did it have good progression? ");
        _questionStrings.Add("Would you play it again? ");

        foreach (string question in _questionStrings)
        {
            QuestionAnswerData QAD = new QuestionAnswerData();
            QAD.SetQuestion(question);
            AddToQAList(QAD);
        }
    }
}