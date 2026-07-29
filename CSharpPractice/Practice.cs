/*
Program to check if a person is eligible to vote based on their age. 
Console.Write("Enter your age:");
int age = int.Parse(Console.ReadLine());

if (age >= 18)
{
  Console.WriteLine("You are eligible to vote.");
}
else
{
  Console.WriteLine("You are not eligible to vote.");
} */

/*
this program calculates the total score of an array of scores.
using System;
class program
{
  static void Main(string[] args)
  {
    int [] scores = { 90, 85, 78, 92, 88};
    int total = 0;
    for (int i = 0; i < scores.Length; i++)
    {
      total += scores[i];
    }
    Console.WriteLine("Total score: " + total);
  }
} */

/*

Factorial of a number is the product of all positive integers less than or equal to that number. For example, the factorial of 5 (denoted as 5!) is calculated as follows:
5! = 5 × 4 × 3 × 2 × 1 = 120
using System;
class Program
{
  static void Main(string[] args)
  {
    int number = 5;
    int factorial = 1;
    while (number > 0)
    {
      factorial *= number;
      number--;
    }
    Console.WriteLine("Factorial: " + factorial);

  }
} */

/*
using for loop and if else statement to check if a student has passed or failed based on their score. A passing score is 50 or above.

using System;
class Program
{
  static void Main(string[] arg)
  {
    int [] studentScores = { 85, 90, 78, 92, 88};

    for (int i = 0; i < studentScores.Length; i++)
    {
    if (studentScores[i] >= 50)
    {
      Console.WriteLine("Pass");
    }
    else
    {
      Console.WriteLine("Fail");
    }
  }
}
}*/

/*
using for loop and switch statement to print out the activities for each day of the week.

using System;
class Program
{
  static void Main(string[] args)
  {
    string [] weekDays = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday"};
  
    for (int i = 0; i < weekDays.Length; i++)
    {
      switch (weekDays[i])
      {
        case "Monday":
          Console.WriteLine("Team meeting.");
          break;

        case "Tuesday":
          Console.WriteLine("Code review.");
          break;

        case "Wednesday":
          Console.WriteLine("Deployment day!");
          break;

        case "Thursday":
          Console.WriteLine("Testing.");
          break;

        case "Friday":
          Console.WriteLine("Deployment day!");
          break;
      }
    }
}   
}
*/

/*
using function to calculate the area of a rectangle based on user input for length and width.
using System;
class Program
{
  static int CalculateArea(int length, int width)
  {
    return length * width;
  }
  static void Main(string[] args)
  {
    Console.Write("Enter Length: ");
    int length = int.Parse(Console.ReadLine());

      Console.Write("Enter Width: ");
      int width = int.Parse(Console.ReadLine());

    int area = CalculateArea(length, width);
    Console.WriteLine("Area: " + area);
  }
}
*/