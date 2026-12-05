
public class Spinner
{
    private List<string> symbols = new List<string>();
    private int _currentRotation = 0;
    public Spinner(){
        symbols.Add("|");
        symbols.Add("/");
        symbols.Add("—");
        symbols.Add("\\");
    }
    
    public void NextRotation()
    {
        Console.Write("\b \b");
        Console.Write(symbols[_currentRotation]);
        _currentRotation += 1;
        if (_currentRotation >= 4)
        {
            _currentRotation = 0;
        }
    }
    public void clearSpinner()
    {
        Console.Write("\b \b");
    }
}