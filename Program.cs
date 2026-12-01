
using System;
using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;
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


//# **Ответы на вопросы по разработке программных модулей на C#**

//**1.Опишите понятие ЖЦ ПО.Назовите этапы ЖЦ ПО.**

//Жизненный цикл программного обеспечения (ЖЦ ПО) — это весь процесс создания и использования программы от идеи до прекращения её поддержки.

//Основные этапы:

//1.Анализ требований.
//2.Проектирование.
//3.Разработка(программирование).
//4.Тестирование.
//5.Внедрение.
//6.Эксплуатация и сопровождение.

//**2.Базовые конструкции структурного программирования.**

//Три основные конструкции:

//-**Следование * * — выполнение команд по порядку.
//- **Ветвление** — выбор действия (`if`, `else`, `switch`).
//- **Цикл** — повторение команд (`for`, `while`, `do while`).

//**3. Понятие блок-схемы. Использование блок-схем.**

//Блок-схема — графическое представление алгоритма с помощью специальных геометрических фигур и стрелок. Используется для наглядного отображения последовательности действий программы.

//**4. Типы данных.**

//Типы данных определяют, какие значения может хранить переменная.

//Основные типы C#:

//- Целые: `int`, `long`, `short`, `byte`.
//- Вещественные: `float`, `double`, `decimal`.
//- Символьные: `char`.
//- Логические: `bool`.
//- Строковые: `string`.
//- Объектные: `object`.

//**5. Коллекции. Виды коллекций: массив и список.**

//Коллекции — структуры для хранения нескольких элементов данных.

//- **Массив (**`Array`**)** — хранит элементы одного типа, имеет фиксированный размер.
//- **Список (**`List<T>`**)** — хранит элементы одного типа, размер которого может изменяться.

//**6. Назовите основные принципы объектно-ориентированного программирования. Дайте их характеристику.**

//Четыре основных принципа ООП:

//1. * *Инкапсуляция * * — объединение данных и методов в классе, ограничение доступа к данным.
//2. **Наследование** — создание нового класса на основе существующего.
//3. **Полиморфизм** — возможность использовать один интерфейс для разных реализаций.
//4. **Абстракция** — выделение главных характеристик объекта без лишних подробностей.

//**7. Понятие класса и объекта. Конструктор класса.**

//- **Класс** — шаблон, описывающий свойства и поведение объектов.
//- **Объект** — конкретный экземпляр класса.
//- **Конструктор** — специальный метод, который вызывается при создании объекта и задаёт начальные значения.

//Пример: `Person person = new Person();`

//**8.Свойства и методы класса.Отличия свойств и методов.**

//- **Свойства** — определяют данные объекта и позволяют получать или изменять их.
//- **Методы** — выполняют определённые действия.

//Отличие: свойства используются для доступа к данным, методы — для выполнения действий.

//**9. Автоматические свойства, их синтаксис и назначение.**

//Автоматические свойства позволяют объявлять свойства без ручного создания поля.

//```
//public string Name { get; set; }
//```

//- `get` — получение значения.
//- `set` — изменение значения.

//**10. Понятие метода. Переопределение и перегрузка методов.**

//Метод — блок кода, выполняющий определённую задачу.

//- **Перегрузка** — несколько методов с одинаковым именем, но разными параметрами.
//- **Переопределение** — изменение реализации унаследованного виртуального метода с помощью `override`.

//**11. Понятия интерфейсы и абстрактные классы. Отличие абстрактных классов от интерфейсов.**

//- **Интерфейс** — определяет набор действий и свойств, которые должен реализовать класс.
//- **Абстрактный класс** — класс, от которого нельзя создать объект напрямую. Может содержать обычные и абстрактные методы.

//Отличия:

//-Класс может реализовать несколько интерфейсов.
//- Класс может наследоваться только от одного класса.
//- Абстрактный класс может содержать поля и конструкторы.

//**12. Понятие обобщений (параметризованных классов).**

//Обобщения позволяют создавать классы и методы, работающие с разными типами данных без дублирования кода.

//Пример:

//```
//class Box<T>
//{
//    public T Value { get; set; }
//}
//```

//`T` — параметр типа данных.

//**13. Понятие структур. Отличие классов и структур.**

//Структура (`struct`) — тип данных, который объединяет несколько переменных и методов.

//Отличия:

//-Класс — ссылочный тип.
//-Структура — значимый тип.
//-Класс поддерживает наследование от другого класса.
//- Структура не поддерживает наследование от другого класса.

//**14. Модификаторы доступа. Перечислить.**

//- `public` — доступ отовсюду.
//- `private` — доступ только внутри класса.
//- `protected` — доступ внутри класса и его наследников.
//- `internal` — доступ внутри текущей сборки.
//- `protected internal` — доступ внутри сборки или в классах-наследниках.
//- `private protected` — доступ внутри класса и его наследников в той же сборке.

//**15. Принцип наследования. Понятие базового и производного класса. Ключевое слово base.**

//Наследование — механизм создания нового класса на основе существующего.

//- **Базовый класс** — класс, от которого наследуются.
//- **Производный класс** — класс, который наследует свойства и методы базового.

//`base` используется для обращения к конструкторам и членам базового класса.

//**16. Ключевые слова virtual, static.**

//- `virtual` — позволяет переопределять метод или свойство в производном классе с помощью `override`.
//- `static` — означает, что член принадлежит самому классу, а не отдельному объекту.

//**17. Назначение контейнеров компоновки. Перечислите контейнеры компоновки в MAUI.**

//Контейнеры компоновки нужны для размещения и расположения элементов интерфейса.

//Основные контейнеры MAUI:

//- `VerticalStackLayout` — вертикальное расположение.
//- `HorizontalStackLayout` — горизонтальное расположение.
//- `Grid` — размещение по строкам и столбцам.
//- `FlexLayout` — гибкое расположение элементов.
//- `AbsoluteLayout` — размещение по заданным координатам.
//- `ScrollView` — прокручиваемая область.

//**18. Перечислить и описать примеры элементов управления в MAUI. Что такое элементы управления?**

//Элементы управления — компоненты интерфейса, с которыми взаимодействует пользователь.

//Примеры:

//- `Button` — кнопка.
//- `Label` — отображение текста.
//- `Entry` — поле ввода одной строки.
//- `Editor` — многострочное поле ввода.
//- `CheckBox` — флажок.
//- `Switch` — переключатель.
//- `Picker` — выбор значения из списка.
//- `Image` — отображение изображения.
//- `Slider` — ползунок.

//**19. Понятие события.**

//Событие — механизм оповещения программы о каком-либо действии или изменении.

//Например, нажатие кнопки вызывает событие `Clicked`.

//**20. Привязка данных (Binding). Назначение и использование.**

//Binding — механизм автоматической связи данных с элементами интерфейса.

//Позволяет отображать данные в интерфейсе и обновлять их при изменении.

//Пример:

//```
//<Label Text="{Binding Name}" />
//```

//Значение `Name` отображается в элементе `Label`.

//**21. Списки. Операции со списками.**

//Список (`List<T>`) — коллекция элементов, размер которой может изменяться.

//Основные операции:

//- `Add()` — добавить элемент.
//- `Remove()` — удалить элемент.
//- `RemoveAt()` — удалить по индексу.
//- `Clear()` — очистить список.
//- `Contains()` — проверить наличие элемента.
//- `Count` — получить количество элементов.
//- `Sort()` — отсортировать список.

//**22. Ключевое слово new. Разница между ссылочными и значимыми типами данных.**

//`new` используется для создания объектов и вызова конструктора.

//Пример: `Person p = new Person();`

//- **Ссылочные типы** (`class`, `string`, массивы) — переменная хранит ссылку на объект.
//- **Значимые типы** (`int`, `double`, `bool`, `struct`) — переменная хранит само значение.

//Главное отличие: при копировании значимого типа копируется значение, а при копировании ссылочного типа — ссылка на объект.