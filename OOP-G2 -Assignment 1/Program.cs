using Common.UserDefined;
using System.ComponentModel;
using System.Xml.Linq;


namespace OOP_G2__Assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            //Create an enum called "WeekDays" with the days of the week (Monday to Sunday)
            //as its members. Then, write a C# program that prints out all the days of the week using this enum.

            //foreach(string name in Enum.GetNames(typeof(WeekDays)))
            //{
            //    Console.WriteLine(name);
            //}

            #endregion

            #region Q2
            //Define a struct "Person" with properties "Name" and "Age".
            //Create an array of three "Person" objects and populate it with data.Then,
            //write a C# program to display the details of all the persons in the array.

            //Person[] persons = new Person[3]
            //{
            //    new Person{Name = "Karim",Age = 30 } ,
            //    new Person{Name ="Gamal",Age = 70 } ,
            //    new Person{Name = "Ali",Age = 55 }
            //};

            //for (int i = 0; i < persons.Length; i++)
            //{
            //    Console.WriteLine($"Name: {persons[i].Name} and Age: {persons[i].Age}");
            //}
            #endregion

            #region Q3
            //Create an enum called "Seas on" with the four seasons(Spring, Summer, Autumn, Winter)
            //as its members.Write a C# program that takes a season name as input from the user and
            //displays the corresponding month range for that season. Note range for seasons
            //( spring march to may , summer june to august , autumn September to November , winter December to February)

            //Console.WriteLine("Enter your season : ");
            //Seasons season;
            //bool isParsed = Enum.TryParse<Seasons>(Console.ReadLine(), out season);

            //if (isParsed)
            //{
            //    switch (season)
            //    {
            //        case Seasons.spring:
            //            Console.WriteLine("march to may");
            //            break;
            //        case Seasons.summer:
            //            Console.WriteLine("june to august");
            //            break;
            //        case Seasons.autumn:
            //            Console.WriteLine("September to November");
            //            break;
            //        case Seasons.winter:
            //            Console.WriteLine("December to February");
            //            break;
            //    }
            //}
            #endregion

            #region Q4
            //Permissions userPermission = new Permissions();
            //userPermission = (Permissions)3;
            //Console.WriteLine(userPermission);
            //userPermission ^= Permissions.Read;
            //Console.WriteLine(userPermission);

            //if ((userPermission & Permissions.Read) == Permissions.Read)
            //{
            //    Console.WriteLine("User Has Read Permission");
            //}
            //if ((userPermission & Permissions.Write) == Permissions.Write)
            //{
            //    Console.WriteLine("User Has write Permission");
            //}
            //if ((userPermission & Permissions.Delete) == Permissions.Delete)
            //{
            //    Console.WriteLine("User Has delete Permission");
            //}
            //if ((userPermission & Permissions.Execute) == Permissions.Execute)
            //{
            //    Console.WriteLine("User Has execute Permission");
            //}

            #endregion

            #region Q5
            //Create an enum called "Colors" with the basic colors(Red, Green, Blue)
            //as its members.Write a C# program that takes a color name as input
            //from the user and displays a message indicating whether the input color is a primary color or not.

            //string c = Console.ReadLine();
            //bool isParsed;
            //isParsed = Enum.TryParse(c, true, out Color color);

            //if (isParsed)
            //{
            //    if (color == Color.red || color == Color.blue || color == Color.green)
            //    {
            //        Console.WriteLine("The color is primary");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("the color is not primary color");
            //}

            #endregion

            #region Q6
            //Create a struct called "Point" to represent a 2D point with properties "X" and "Y".
            //Write a C# program that takes two points as input from the user and calculates the distance between them.

            //Point p1, p2;

            //Console.Write($"enter x1 : ");
            //double.TryParse(Console.ReadLine(), out double x1);
            //Console.Write($"enter y1 : ");
            //double.TryParse(Console.ReadLine(), out double y1);
            //p1 = new Point(x1,y1);

            //Console.Write($"enter x2 : ");
            //double.TryParse(Console.ReadLine(), out double x2);
            //Console.Write($"enter y2 : ");
            //double.TryParse(Console.ReadLine(), out double y2);
            //p2 = new Point(x2, y2);

            //double xAxis = p2.X - p1.X;
            //double yAxis = p2.Y - p1.Y;

            //double result = Math.Pow(xAxis,2) + Math.Pow(yAxis,2);
            //Console.WriteLine(result);
            #endregion

            #region Q7
            //Person[] person = new Person[3];

            //for (int i = 0; i < person.Length; i++)
            //{
            //    Console.Write($"enter person number {i} Name :");
            //    string name1 = Console.ReadLine();
            //    Console.Write($"enter person number {i} age :");
            //    int.TryParse(Console.ReadLine(), out int age1);

            //    person[i] = new Person(name1, age1);
            //}

            //string name = person[0].Name;
            //int age = person[0].Age;

            //for (int i = 1; i < person.Length; i++)
            //{


            //    if (person[i].Age > age)
            //    {
            //         name = person[i].Name;
            //         age = person[i].Age;
            //    }
            //}

            //Console.WriteLine($"Name: {name} Age : {age}");
            #endregion
        }
    }
}
