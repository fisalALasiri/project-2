using System;

abstract class Person
{
    public string Name { get; set; }

    public abstract void PrintInfo();
}

class Student : Person
{
    private int age;

    public void SetAge(int value)
    {
        if (value > 0)
            age = value;
    }

    public int GetAge()
    {
        return age;
    }

    public override void PrintInfo()
    {
        Console.WriteLine("Student name: " + Name);
        Console.WriteLine("Age: " + age);
    }
}

class Program
{
    static void Main()
    {
        Person p = new Student(); 

        p.Name = "Ali";

        Student s = (Student)p;
        s.SetAge(20);

        p.PrintInfo();
    }
}
