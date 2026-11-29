using System;

class Book
{
    public string Title;
    public string Author;
    public bool Available = true;

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }
}

class Member
{
    public string Name;

    public Member(string name)
    {
        Name = name;
    }
}

class Loan
{
    public Book Book;
    public Member Member;

    public Loan(Book book, Member member)
    {
        Book = book;
        Member = member;
        book.Available = false;
        Console.WriteLine($"{member.Name} borrowed '{book.Title}'");
    }

    public void ReturnBook()
    {
        Book.Available = true;
        Console.WriteLine($"{Member.Name} returned '{Book.Title}'");
    }
}

class Program
{
    static void Main()
    {
        Book book = new Book("Pan Tadeusz", "Adam Mickiewicz");
        Member member = new Member("Anna");

        Loan loan = new Loan(book, member);
        Console.WriteLine("Available: " + book.Available);

        loan.ReturnBook();
        Console.WriteLine("Available: " + book.Available);
    }
}
