using task2;

Console.Write("Enter the radius of circle: ");
double radius = Convert.ToDouble(Console.ReadLine());

Circle circle1 = new Circle(radius);

Console.WriteLine(circle1.GetArea());
Console.WriteLine(circle1.GetDiameter());
Console.WriteLine(circle1.GetCircumference());