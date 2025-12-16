using System;

namespace task3;

public class Date
{
    private int _day;
    private int _manth;
    private int _year;

    public Date(int day, int manth, int year)
    {
        _day = day;
        _manth = manth;
        _year = year;
    }

    public int GetDay()
    {
        return _day;
    }
    public int GetMonth()
    {
        return _manth;
    }
    public int GetYear()
    {
        return _year;
    }

    public string ToString()
    {
        return $"{_day}//{_manth}//{_year}";
    }
}