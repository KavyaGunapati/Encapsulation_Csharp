using System;

class Student
{
    private int rollNumber;
    private string name;
    private int age;
    private float[] marks = new float[5];

    public int RollNumber
    {
        get { return rollNumber; }
        set { rollNumber = value; }
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value > 0)
                age = value;
            else
                Console.WriteLine("Age must be positive.");
        }
    }

    public float[] Marks
    {
        get { return marks; }
        set
        {
            if (value.Length == 5)
                marks = value;
            else
                Console.WriteLine("Exactly 5 marks required.");
        }
    }

    public Student(int roll, string name, int age, float[] marks)
    {
        RollNumber = roll;
        Name = name;
        Age = age;
        Marks = marks;
    }

    public void ShowReport()
    {
        float total = 0;
        foreach (float mark in marks)
        {
            total += mark;
        }
        float average = total / marks.Length;

        Console.WriteLine($"\nStudent Report:");
        Console.WriteLine($"Roll No: {RollNumber}, Name: {Name}, Age: {Age}");
        Console.WriteLine($"Total Marks: {total}, Average: {average}");
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter Roll Number: ");
        int roll = int.Parse(Console.ReadLine());

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Age: ");
        int age = int.Parse(Console.ReadLine());

        float[] marks = new float[5];
        Console.WriteLine("Enter 5 marks:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Mark {i + 1}: ");
            marks[i] = float.Parse(Console.ReadLine());
        }

        Student s1 = new Student(roll, name, age, marks);
        s1.ShowReport();
    }
}