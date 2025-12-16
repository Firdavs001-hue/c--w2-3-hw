using System;
using System.Net.NetworkInformation;
namespace task2;

public class Circle
{
    private double _radius;
    private const double Pi = 3.14159;

    public Circle(double radius)
    {
        _radius = 0.0;
    }
    public void SetRadius(double _radius)
    {
        this._radius = _radius;
    }

    public double GetRadius()
    {
        return _radius;
    }

    public double GetArea()
    {
        return Pi*_radius*_radius;
    }

    public double GetDiameter()
    {
        return 2*_radius;
    }

    public double GetCircumference()
    {
        return 2*Pi*_radius;
    }

}
