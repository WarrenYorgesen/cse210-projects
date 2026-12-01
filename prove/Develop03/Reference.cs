
using System.ComponentModel.DataAnnotations;

public class Reference
{
    private string _book;
    private int _chapter;
    private int _startverse;
    private int _endVerse;

    public Reference(string bookStr, int chapterInt, int startVerseInt)
    {
        _book = bookStr;
        _chapter = chapterInt;
        _startverse = startVerseInt;
        _endVerse = startVerseInt;
    }
    public Reference(string bookStr, int chapterInt, int startVerseInt, int endVerseInt)
    {
        _book = bookStr;
        _chapter = chapterInt;
        _startverse = startVerseInt;
        _endVerse = endVerseInt;
    }

    public void Display()
    {
        if (_startverse == _endVerse)
        {
            Console.WriteLine($"{_book} {_chapter}: {_startverse}");
        }
        else
        {
            Console.WriteLine($"{_book} {_chapter}: {_startverse}-{_endVerse}");
        }
    }
}