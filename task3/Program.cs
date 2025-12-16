using task3;

Console.Write("Enter the day: ");
int day = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the manth: ");
int manth = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the year: ");
int year = Convert.ToInt32(Console.ReadLine());

Date date1 = new Date(day, manth, year);

Console.WriteLine(date1.GetDay());

Console.WriteLine(date1.GetMonth());

Console.WriteLine(date1.GetYear());

Console.WriteLine(date1.ToString());