public class BookReview : Review
{
        public BookReview()
    {
        _reviewType = "Book";
        FillQuestionList();
    }
    public BookReview(bool fillQuestions)
    {
        _reviewType = "Book";
        if (fillQuestions == true)
        {
            FillQuestionList();
        }
    }

    public override void FillQuestionList()
    {
        base.FillQuestionList();
        _questionStrings.Add("What genre is the book? (i.e. nonfiction, fantasy, romance). Did the storyline fit the genre? ");
        _questionStrings.Add("How long was the book? Do you think it was paced well? ");
        _questionStrings.Add("Would you read it again? ");

        foreach (string question in _questionStrings)
        {
            QuestionAnswerData QAD = new QuestionAnswerData();
            QAD.SetQuestion(question);
            AddToQAList(QAD);
        }
    }
    
}