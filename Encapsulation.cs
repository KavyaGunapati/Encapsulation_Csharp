using System;
class Book
{
    // Auto-implemented properties
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    // Manual property with validation
    private float price;
    public float Price
    {
        get { return price;}
        set
        {
            if (value > 0)
            {
                price = value;
            }
            else
            {
                Console.WriteLine("The price must be greater than 0");
            }
        }
    }

    // Default constructor
    public Book()
    {
        Title = "Unknown";
        Author = "Unknown";
        ISBN = "000000";
        Price = 0.0f;
    }
    // parameterized constructor
    public Book(string title, string author, string iSBN, float price)
    {
        Price = price;
        Title = title;
        Author = author;
        ISBN = iSBN;
    }

    public void ShowDetails()
    {
        Console.WriteLine($"Title: {Title}, Author: {Author}, ISBN: {ISBN}, Price: ₹{Price}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Book b1 = new Book();//default
        Book b2 = new Book("C# Basics", "Kavya", "1234567890", 499.99f);//parameterized
        b1.ShowDetails();
        b2.ShowDetails();
        b1.Price = -100;
    }
}