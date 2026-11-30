
using System;
//1
class BankAccount
{
    private string accountNumber;
    private double balance;

    public BankAccount(string number, double money)
    {
        accountNumber = number;
        balance = money;
    }

    public virtual void Replenishment(double money)
    {
        if (money > 0)
        {
            balance += money;
            Console.WriteLine("Счет пополнен на " + money);
        }
    }

    public virtual void Withdrawal(double money)
    {
        if (money > 0 && money <= balance)
        {
            balance -= money;
            Console.WriteLine("Снято: " + money);
        }
        else
        {
            Console.WriteLine("Недостаточно средств!");
        }
    }

    public void ShowBalance()
    {
        Console.WriteLine("Счет: " + accountNumber);
        Console.WriteLine("Баланс: " + balance);
    }
}

class CreditAccount : BankAccount
{
    private double limit;

    public CreditAccount(string number, double money, double creditLimit)
        : base(number, money)
    {
        limit = creditLimit;
    }

    public override void Withdrawal(double money)
    {
        if (money > 0 && money <= limit)
        {
            base.Withdrawal(money);
        }
        else
        {
            Console.WriteLine("Превышен лимит снятия!");
        }
    }
}

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount("12345", 1000);

        account.Replenishment(500);
        account.Withdrawal(200);
        account.ShowBalance();

        Console.WriteLine();

        CreditAccount credit = new CreditAccount("67890", 1000, 1500);

        credit.Withdrawal(1200);
        credit.ShowBalance();
    }
}

//2

using System;
using System.Collections.Generic;

class Product
{
    public string Name;
    public double Price;

    public Product(string name, double price)
    {
        Name = name;
        Price = price;
    }
}

class DiscountedProduct : Product
{
    private double discount;

    public DiscountedProduct(string name, double price, double discount)
        : base(name, price)
    {
        this.discount = discount;
    }

    public double GetDiscountPrice()
    {
        return Price - (Price * discount / 100);
    }
}

class Program
{
    static void Main()
    {
        List<DiscountedProduct> products =
            new List<DiscountedProduct>();

        products.Add(new DiscountedProduct("Телефон", 30000, 10));
        products.Add(new DiscountedProduct("Ноутбук", 60000, 15));
        products.Add(new DiscountedProduct("Наушники", 5000, 20));

        foreach (DiscountedProduct product in products)
        {
            Console.WriteLine("Товар: " + product.Name);
            Console.WriteLine("Полная цена: " + product.Price);
            Console.WriteLine("Цена со скидкой: " +
                product.GetDiscountPrice());

            Console.WriteLine();
        }
    }
}


//3

using System;
using System.Collections.Generic;

interface IMovable
{
    void Move();
}

class Point : IMovable
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Move(int dx, int dy)
    {
        X += dx;
        Y += dy;
    }

    public void Move()
    {
        Move(1, 1);
    }

    public void Show()
    {
        Console.WriteLine("Точка: X = " + X + ", Y = " + Y);
    }
}

class Line : IMovable
{
    public int X1, Y1;
    public int X2, Y2;

    public Line(int x1, int y1, int x2, int y2)
    {
        X1 = x1;
        Y1 = y1;
        X2 = x2;
        Y2 = y2;
    }

    public void Move(int dx1, int dy1, int dx2, int dy2)
    {
        X1 += dx1;
        Y1 += dy1;

        X2 += dx2;
        Y2 += dy2;
    }

    public void Move()
    {
        Move(1, 1, 1, 1);
    }

    public void Show()
    {
        Console.WriteLine("Линия: (" + X1 + ", " + Y1 + ") - (" +
            X2 + ", " + Y2 + ")");
    }
}

class Program
{
    static void Main()
    {
        List<IMovable> objects = new List<IMovable>();

        Point point = new Point(2, 3);
        Line line = new Line(0, 0, 5, 5);

        objects.Add(point);
        objects.Add(line);

        point.Move(3, 2);
        line.Move(1, 2, 3, 4);

        point.Show();
        line.Show();
    }
}

//4

using System;
using System.Collections.Generic;

class Book
{
    public string Name;
    public string Author;

    public Book(string name, string author)
    {
        Name = name;
        Author = author;
    }
}

class Library
{
    private List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public Book FindBook(string name)
    {
        foreach (Book book in books)
        {
            if (book.Name == name)
            {
                return book;
            }
        }

        return null;
    }
}

class Program
{
    static void Main()
    {
        Library library = new Library();

        library.AddBook(new Book("Война и мир", "Лев Толстой"));
        library.AddBook(new Book("Преступление и наказание",
            "Федор Достоевский"));
        library.AddBook(new Book("Мастер и Маргарита",
            "Михаил Булгаков"));

        Book foundBook = library.FindBook("Война и мир");

        if (foundBook != null)
        {
            Console.WriteLine("Книга найдена!");
            Console.WriteLine("Название: " + foundBook.Name);
            Console.WriteLine("Автор: " + foundBook.Author);
        }
        else
        {
            Console.WriteLine("Книга не найдена!");
        }
    }
}

//5

using System;
using System.Collections.Generic;

class Song
{
    public string Name;
    public string Artist;
    public int Duration;

    public Song(string name, string artist, int duration)
    {
        Name = name;
        Artist = artist;
        Duration = duration;
    }
}

class Playlist
{
    private List<Song> songs = new List<Song>();

    public void AddSong(Song song)
    {
        songs.Add(song);
    }

    public int GetTotalDuration()
    {
        int total = 0;

        foreach (Song song in songs)
        {
            total += song.Duration;
        }

        return total;
    }

    public void ShowSongs()
    {
        foreach (Song song in songs)
        {
            Console.WriteLine("Название: " + song.Name);
            Console.WriteLine("Исполнитель: " + song.Artist);
            Console.WriteLine("Длительность: " + song.Duration +
                " сек.");

            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        Playlist playlist = new Playlist();

        playlist.AddSong(new Song("Believer", "Imagine Dragons", 204));
        playlist.AddSong(new Song("Numb", "Linkin Park", 185));
        playlist.AddSong(new Song("Bones", "Imagine Dragons", 165));

        Console.WriteLine("Список песен:");
        playlist.ShowSongs();

        int total = playlist.GetTotalDuration();

        Console.WriteLine("Общая длительность: " +
            total / 60 + " мин. " + total % 60 + " сек.");
    }
}
