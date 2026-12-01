
public class Word
{
    //Can change between _storeWord and underscores depending on if visible is true or false
    private string _wordString;
    
    //Stores the original string so you can always set it back to defualt.
    private string _storeWord;
    private bool visible = true;

    public Word()
    {
        _storeWord = "";
    }
    public Word(string word)
    {
        _storeWord = word;
        _wordString = _storeWord;
    }

    public void SetVisibility(bool boolian)
    {
        visible = boolian;
        if (visible == true)
        {
            _wordString = _storeWord;
        }
        else
        {
            _wordString = "__";       
        }
    }
    public string GetWordString()
    {
        return _wordString;
    }

}