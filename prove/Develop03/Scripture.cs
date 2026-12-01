
public class Scripture
{
    private List<string> _scriptureList;
    private string _displayString;
    private Reference _reference;
    private List<List<int>> _randomPoolList = new List<List<int>>();
    private List<List<Word>> _wordList = new List<List<Word>>();
    public Scripture(List<string> list, Reference refParam)
    {
        _scriptureList = list;
        _reference = refParam;
        string[] splitPoints = {" ", "\r\n", "\n"};

        for (int i = 0; i < _scriptureList.Count(); i++)
        {
            string str = _scriptureList[i];
            string[] words = str.Split(splitPoints, StringSplitOptions.RemoveEmptyEntries);

            _wordList.Add(new List<Word>());
            foreach (string word in words)
            {
                _wordList[i].Add(new Word(word));
            }
        }

        for (int i=0; i < _wordList.Count; i++)
        {
            _randomPoolList.Add(new List<int>());
            for (int w=0; w < _wordList[i].Count; w++)
            {
                _randomPoolList[i].Add(w);
            }
        }
    }
    public void Display()
    {
        _reference.Display();
        for (int i = 0; i < _wordList.Count; i++)
        {
            List<string> temporaryList = new List<string>();
            foreach (Word word in _wordList[i])
            {
                temporaryList.Add(word.GetWordString());
                temporaryList.Add(" ");
            }
            _displayString = string.Concat(temporaryList);
            Console.WriteLine(_displayString);
        }
    }

    public void HideWords(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            int randomScripture = Random.Shared.Next(_wordList.Count);
            if (_randomPoolList[randomScripture].Count > 0)
            {
                
                int index = Random.Shared.Next(_randomPoolList[randomScripture].Count);
                int hideIndex = _randomPoolList[randomScripture][index];
                _randomPoolList[randomScripture].RemoveAt(index);
                _wordList[randomScripture][hideIndex].SetVisibility(false);
            }
            else if (checkList(_randomPoolList) <= 0)
            {
                break;
            }
            else
            {
                i--;
            }
        }
    }
    private int checkList(List<List<int>> list)
    {
        int amountLeft = 0;
        for (int i = 0; i < list.Count; i++)
        {
            amountLeft += list[i].Count;
        }
        return amountLeft;
    }
    
}