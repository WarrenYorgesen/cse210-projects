public class MovieReview : Review
{
    public MovieReview()
    {
        _reviewType = "Movie";
        FillQuestionList();
    }
    public MovieReview(bool fillQuestions)
    {
        _reviewType = "Movie";
        if (fillQuestions == true)
        {
            FillQuestionList();
        }
    }

    public override void FillQuestionList()
    {
        base.FillQuestionList();
        _questionStrings.Add("What type of visuals is the movie? (i.e. animated, live action). Were they done well? Why or Why not? ");
        _questionStrings.Add("How long was the movie? Do you think it was paced well? ");
        _questionStrings.Add("Would you watch it again? ");

        foreach (string question in _questionStrings)
        {
            QuestionAnswerData QAD = new QuestionAnswerData();
            QAD.SetQuestion(question);
            AddToQAList(QAD);
        }
    }
    
}