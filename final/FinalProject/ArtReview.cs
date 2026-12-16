
public class ArtReview : Review
{
        public ArtReview()
    {
        _reviewType = "Art";
        FillQuestionList();
    }
    public ArtReview(bool fillQuestions)
    {
        _reviewType = "Art";
        if (fillQuestions == true)
        {
            FillQuestionList();
        }
    }

    public override void FillQuestionList()
    {
        base.FillQuestionList();
        _questionStrings.Add("What style of art is it? (i.e. handpainted, computer drawn, pixal art). Did it feel cohesive? ");
        _questionStrings.Add("What colors does it use? Do they blend well? ");
        _questionStrings.Add("Would you hang it on your wall? ");

        foreach (string question in _questionStrings)
        {
            QuestionAnswerData QAD = new QuestionAnswerData();
            QAD.SetQuestion(question);
            AddToQAList(QAD);
        }
    }
    
}