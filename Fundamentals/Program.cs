namespace Fundamentals;

internal class Program
{
    static void Main(string[] args)
    {
        var library = new Library
        {
            Name = "Central Library",
            Address = "Tashkent",
            Established = new DateTime(1995, 1, 1)
        };

        var author = new Author
        {
            FirstName = "Robert",
            LastName = "Martin",
            Country = "USA",
            DateOfBirth = new DateTime(1952, 12, 5)
        };

        var book1 = new Book
        {
            Title = "Clean Code",
            Author = author,
            Genre = Genre.History,
            ISBN = "111",
            Pages = 450,
            PublicationYear = 2008,
            Status = BookStatus.Available
        };

        var book2 = new Book
        {
            Title = "Clean Architecture",
            Author = author,
            Genre = Genre.History,
            ISBN = "222",
            Pages = 350,
            PublicationYear = 2017,
            Status = BookStatus.Available
        };

        library.AddBook(book1);
        library.AddBook(book2);

        var member = new Member
        {
            Name = "Abbos",
            Email = "abbos@mail.com",
            Phone = "99890xxxxxxx"
        };

        member.BorrowBook(book1);

        member.ReturnBook(book1);

        Console.WriteLine(library.ToString());
        Console.WriteLine(member.ToString());
    }
}


public class Library
{
    public string Name { get; set; }
    public string Address { get; set; }
    public DateTime Established { get; set; }
    public List<Book> Books { get; set; } = new();


    public void AddBook(Book book)
    {
        if (Books.Any(b => b.ISBN == book.ISBN))
        {
            Console.WriteLine($"Book with same ISBN already exists");
            return;
        }

        Books.Add(book);
    }

    public void RemoveBook(Book book)
    {
        if (book.Status != BookStatus.Available)
        {
            Console.WriteLine($"Book '{book.Title}' is not available for removing.");
            return;
        }

        Books.Remove(book);
    }

    public Book? FindBookByTitle(string title)
    {
        return Books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    }

    public List<Book> GetAvailableBooks()
    {
        return Books.Where(b => b.Status == BookStatus.Available).ToList();
    }

    public override string ToString()
    {
        return $"Library Name: {Name}, Address: {Address}, Established: {Established.ToShortDateString()}, Total Books: {Books.Count}";
    }
}

public class Author
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Country { get; set; }
    public List<Book> Books { get; set; } = new();
 
    public override string ToString()
    {
        return $"Author: {FirstName} {LastName}, Born: {DateOfBirth.ToShortDateString()}, Country: {Country}, Total Books: {Books.Count}";
    }
}

public class Book
{
    public string Title { get; set; }
    public Genre Genre { get; set; }
    public BookStatus Status { get; set; }
    public Author Author { get; set; }
    public int PublicationYear { get; set; }
    public string ISBN { get; set; }
    public int Pages { get; set; }

    public override string ToString()
    {
        return $"Book: {Title}, Genre: {Genre}, Author: {Author.FirstName} {Author.LastName}, Published: {PublicationYear}, ISBN: {ISBN}, Pages: {Pages}, Status: {Status}";
    }
}

public class Member
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public List<Borrowing> Borrowings { get; set; } = new();

    public void BorrowBook(Book book)
    {
        if (book.Status != BookStatus.Available)
        {
            Console.WriteLine($"Book '{book.Title}' is not available for borrowing.");
            return;
        }

        var borrowing = new Borrowing
        {
            Member = this,
            Book = book,
            BorrowedDate = DateTime.Now,
            ReturnDate = DateTime.Now.AddDays(14),
            IsReturned = false
        };

        Borrowings.Add(borrowing);

        book.Status = BookStatus.Borrowed;
    }

    public void ReturnBook(Book book)
    {
        var borrowing = Borrowings.FirstOrDefault(b => b.Book == book && !b.IsReturned);
        if (borrowing == null)
        {
            Console.WriteLine($"No active borrowing found for book '{book.Title}'.");
            return;
        }
        borrowing.IsReturned = true;
        borrowing.ActualReturnDate = DateTime.Now;
        book.Status = BookStatus.Available;
    }

    public override string ToString()
    {
        return $"Member: {Name}, Email: {Email}, Phone: {Phone}, Total Borrowings: {Borrowings.Count}";
    }
}

public class Borrowing
{
    public Member Member { get; set; }
    public Book Book { get; set; }
    public DateTime BorrowedDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public DateTime ActualReturnDate { get; set; }
    public bool IsReturned { get; set; }

    public override string ToString()
    {
        return $"Borrowing: Member: {Member.Name}, Book: {Book.Title}, Borrowed: {BorrowedDate.ToShortDateString()}, Due: {ReturnDate.ToShortDateString()}, Returned: {(IsReturned ? ActualReturnDate.ToShortDateString() : "Not yet")}";
    }
}


public enum BookStatus
{
    Available,
    Borrowed,
    Lost
}

public enum Genre
{
    Fantasy,
    Biography,
    History,
    Romance
}