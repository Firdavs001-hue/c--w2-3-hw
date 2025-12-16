using System;
namespace task1;

public class Book
{
    private string _title;
    private string _author;
    private int _year;

    public Book(string title, string author, int year)
    {
        _title = title;
        _author = author;
        _year = year;
    }
    public string GetInfo()
    {
        return $"Author of {_title} book is {_author}, and it was writte in {_year}.";
    }

    public bool IsPublishedRecently()
    {
        if(_year >= 2010)
        {
            return true;
        }
        return false;
    }
}