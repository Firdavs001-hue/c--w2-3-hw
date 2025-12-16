using task1;

Console.Write("Enter your favorite book: ");
string title = Console.ReadLine();

Console.Write("Enter your favorite book author: ");
string author = Console.ReadLine();

Console.Write("Enter the year: ");
int year = Convert.ToInt32(Console.ReadLine());

Book book1 = new Book( title, author, year);

Console.WriteLine(book1.GetInfo());
Console.WriteLine(book1.IsPublishedRecently());

