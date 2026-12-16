public class SongReview : Review
{
        public SongReview()
    {
        _reviewType = "Song";
        FillQuestionList();
    }
    public SongReview(bool fillQuestions)
    {
        _reviewType = "Song";
        if (fillQuestions == true)
        {
            FillQuestionList();
        }
    }

    public override void FillQuestionList()
    {
        base.FillQuestionList();
        _questionStrings.Add("What type of instruments did the song use? (i.e. violins, guitar, synths). Were they used well? Why or Why not? ");
        _questionStrings.Add("How long was the song? Did it drag on in a bad way, or did it feel like a good length? ");
        _questionStrings.Add("Would you listen it often? ");

        foreach (string question in _questionStrings)
        {
            QuestionAnswerData QAD = new QuestionAnswerData();
            QAD.SetQuestion(question);
            AddToQAList(QAD);
        }
    }
    
}