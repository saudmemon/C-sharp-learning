/*using System;
using System.Collections.Generic;

class Program
{
  static void Main(string[] args)
  {
    List<Animal> animals = new List<Animal>();
    
    Dog tommy = new Dog();
    Cat Lily = new Cat();

    animals.Add(tommy);
    animals.Add(Lily);

    foreach (Animal animal in animals)
    {
      animal.MakeSound();
      animal.Eat();
    }

  }
  interface IAnimal          // interface creates rules for classes to follow
  {
    void Eat();
  }
  class Animal : IAnimal //: this means animal implements the IAnimal interface
  {
    public virtual void MakeSound()    // virtual allows child classes to change methods
    {
      Console.WriteLine("Animal makes a sound");
    }
    public virtual void Eat()
    {
      Console.WriteLine("Animal is eating");
    }
  }
  class Dog : Animal
  {
    public override void MakeSound()
    {
      Console.WriteLine("Dog says: Woof!");
    }
    public override void Eat()
    {
      Console.WriteLine("Dog is eating meat");
    }
  }
  class Cat : Animal
  {
    public override void MakeSound()
    {
      Console.WriteLine("Cat says: Meow!");
    }
    public override void Eat()
    {
      Console.WriteLine("Cat is eating fish");
    } 
  }

}
*/

using System;
using System.Collections.Generic;

class program
{
  static void Main(string[] args)
  {
    Students s1 = new Students("SAud", 101, 2.8)
  }
}
class Student
{
  public string name;
  public int rollnum;
  public double gpa;

  public Student(string name, int rollnum, double gpa)
  {
    name = name;
    rollnum = rollnum;
    gpa = gpa;
  }
  public void Displayinfo()
  {
    Console.WriteLine("Name": +name);
    C
  }
}