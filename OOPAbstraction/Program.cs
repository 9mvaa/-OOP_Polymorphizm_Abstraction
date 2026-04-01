//using OOPAbstraction;

//Test t = new();

//var result1 = t.Calculate(2.5, 3.2);
//var result2 = t.Calculate(3, 4);
//Console.WriteLine(result1);
//Console.WriteLine(result2);


//Animal a = new ();
//Dog d = new ();

//a.Speak();
//d.Speak();

//Teacher teacher = new();
//Student stu = new()
//{
//    Id = 1,
//    Name = "Ibrahim",
//    Surname = "Inciyev",
//    Age = 19
//};
//Console.WriteLine($"{stu.Id} {stu.Name} {stu.Surname}");

//stu.ShowText();
//teacher.ShowText();

using OOPAbstraction.Controllers;
ProductControllers productControllers = new();

 while (true)
{
    Console.WriteLine("----Menu----");
    Console.WriteLine("1-Create Product");
    Console.WriteLine("2-Show All Product");
    Console.WriteLine("3-Search");
    Console.WriteLine("0-Close");

    string operation = Console.ReadLine();

    switch (operation)
    {
        case "1":
            Console.WriteLine("Enter product name");
            string name = Console.ReadLine();

            Console.WriteLine("Enter product color");
            string color = Console.ReadLine();

            Console.WriteLine("Enter product price");
            double price = Convert.ToDouble(Console.ReadLine());

            productControllers.Create(name, color, price);
            break;

        case "2":
            Console.WriteLine("Products");
            productControllers.ShowProducts();
            break;


        case "3":
            Console.WriteLine("Enter text for searching");
            string text = Console.ReadLine();
            productControllers.Search(text);
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Invalid input");
            break;
    }
}