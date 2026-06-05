using System;
using System.Collections.Generic;

namespace LibraryApp
{
    enum BookStatus { InLibrary, Issued }

    class Book
    {
        private string title;
        private string author;
        private int year;
        private BookStatus status;

        public Book(string title, string author, int year)
        {
            this.title = title;
            this.author = author;
            this.year = year;
            this.status = BookStatus.InLibrary;
        }

        public string Title { get { return title; } }
        public string Author { get { return author; } }
        public int Year { get { return year; } }
        public BookStatus Status { get { return status; } set { status = value; } }

        public override string ToString()
        {
            return $"{author}. \"{title}\" ({year} г.) - {(status == BookStatus.InLibrary ? "в библиотеке" : "выдана")}";
        }
    }

    class Reader
    {
        private string name;
        private List<Book> issuedBooks; // Список книг на руках

        public Reader(string name)
        {
            this.name = name;
            this.issuedBooks = new List<Book>();
        }

        public string Name { get { return name; } }

        public bool TakeBook(Book book)
        {
            if (book.Status == BookStatus.InLibrary)
            {
                issuedBooks.Add(book);
                book.Status = BookStatus.Issued;
                return true;
            }
            return false;
        }

        public bool ReturnBook(Book book)
        {
            if (issuedBooks.Contains(book))
            {
                issuedBooks.Remove(book);
                book.Status = BookStatus.InLibrary;
                return true;
            }
            return false;
        }

        public void ShowIssuedBooks()
        {
            if (issuedBooks.Count == 0)
            {
                Console.WriteLine($"У читателя {name} нет книг на руках.");
                return;
            }
            Console.WriteLine($"Книги на руках у {name}:");
            foreach (Book b in issuedBooks)
            {
                Console.WriteLine($"  - {b.Title} ({b.Author})");
            }
        }
    }

    class Library
    {
        static Dictionary<string, Book> books;    
        static Dictionary<string, Reader> readers; 
        static List<Book> allBooksList;

        static Library()
        {
            books = new Dictionary<string, Book>();
            readers = new Dictionary<string, Reader>();
            allBooksList = new List<Book>();
        }

        static void AddBook(string title, string author, int year)
        {
            if (!books.ContainsKey(title))
            {
                Book newBook = new Book(title, author, year);
                books.Add(title, newBook);
                allBooksList.Add(newBook);
                Console.WriteLine($"Книга \"{title}\" добавлена.");
            }
            else
            {
                Console.WriteLine($"Книга с названием \"{title}\" уже существует.");
            }
        }

        static void AddBookInteractive()
        {
            Console.Write("Введите название книги: ");
            string title = Console.ReadLine();
            Console.Write("Введите автора: ");
            string author = Console.ReadLine();
            Console.Write("Введите год издания: ");
            int year = int.Parse(Console.ReadLine());
            AddBook(title, author, year);
        }

        static void AddReader(string name)
        {
            if (!readers.ContainsKey(name))
            {
                Reader r = new Reader(name);
                readers.Add(name, r);
                Console.WriteLine($"Читатель {name} добавлен.");
            }
            else
            {
                Console.WriteLine($"Читатель с именем {name} уже существует.");
            }
        }

        static void AddReaderInteractive()
        {
            Console.Write("Введите имя читателя: ");
            string name = Console.ReadLine();
            AddReader(name);
        }

        static void IssueBook(string bookTitle, string readerName)
        {
            if (!books.ContainsKey(bookTitle))
            {
                Console.WriteLine($"Книги \"{bookTitle}\" нет в библиотеке.");
                return;
            }
            if (!readers.ContainsKey(readerName))
            {
                Console.WriteLine($"Читателя {readerName} не существует.");
                return;
            }

            Book book = books[bookTitle];
            Reader reader = readers[readerName];

            if (reader.TakeBook(book))
                Console.WriteLine($"Книга \"{bookTitle}\" выдана читателю {readerName}.");
            else
                Console.WriteLine($"Книга \"{bookTitle}\" уже выдана кому-то другому.");
        }

        static void IssueBookInteractive()
        {
            Console.Write("Введите название книги: ");
            string title = Console.ReadLine();
            Console.Write("Введите имя читателя: ");
            string reader = Console.ReadLine();
            IssueBook(title, reader);
        }  

        static void ReturnBook(string bookTitle, string readerName)
        {
            if (!books.ContainsKey(bookTitle))
            {
                Console.WriteLine($"Книги \"{bookTitle}\" не существует в библиотеке.");
                return;
            }
            if (!readers.ContainsKey(readerName))
            {
                Console.WriteLine($"Читателя {readerName} не существует.");
                return;
            }

            Book book = books[bookTitle];
            Reader reader = readers[readerName];

            if (reader.ReturnBook(book))
                Console.WriteLine($"Книга \"{bookTitle}\" возвращена читателем {readerName}.");
            else
                Console.WriteLine($"У читателя {readerName} нет книги \"{bookTitle}\".");
        }

        static void ReturnBookInteractive()
        {
            Console.Write("Введите название книги: ");
            string title = Console.ReadLine();
            Console.Write("Введите имя читателя: ");
            string reader = Console.ReadLine();
            ReturnBook(title, reader);
        }

        static void ShowReaderBooks(string readerName)
        {
            if (!readers.ContainsKey(readerName))
            {
                Console.WriteLine($"Читателя {readerName} не существует.");
                return;
            }
            readers[readerName].ShowIssuedBooks();
        }

        static void ShowReaderBooksInteractive()
        {
            Console.Write("Введите имя читателя: ");
            string name = Console.ReadLine();
            ShowReaderBooks(name);
        }

        static void ShowAllBooks()
        {
            if (allBooksList.Count == 0)
            {
                Console.WriteLine("В библиотеке нет книг.");
                return;
            }
            Console.WriteLine("\n=== Список всех книг в библиотеке ===");
            foreach (Book b in allBooksList)
            {
                Console.WriteLine(b.ToString());
            }
        }

        static void ShowAllReaders()
        {
            if (readers.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных читателей.");
                return;
            }
            Console.WriteLine("\n=== Список читателей ===");
            foreach (var pair in readers)
            {
                Console.WriteLine(pair.Key);
            }
        }

        static void Main()
        {
            // Предварительное заполнение тестовыми данными (как в примере с банком)
            AddBook("Война и мир", "Л.Н. Толстой", 1869);
            AddBook("Преступление и наказание", "Ф.М. Достоевский", 1866);
            AddBook("Мастер и Маргарита", "М.А. Булгаков", 1967);
            AddReader("Иванов Иван");
            AddReader("Петрова Мария");

            int choice = -1;
            do
            {
                Console.WriteLine("\n╔════════════════════════════════════╗");
                Console.WriteLine("║       БИБЛИОТЕКА - ГЛАВНОЕ МЕНЮ     ║");
                Console.WriteLine("╠════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить книгу                ║");
                Console.WriteLine("║  2 - Добавить читателя             ║");
                Console.WriteLine("║  3 - Выдать книгу читателю         ║");
                Console.WriteLine("║  4 - Вернуть книгу                 ║");
                Console.WriteLine("║  5 - Книги на руках у читателя     ║");
                Console.WriteLine("║  6 - Показать все книги            ║");
                Console.WriteLine("║  7 - Показать всех читателей       ║");
                Console.WriteLine("║  0 - Выйти из программы            ║");
                Console.WriteLine("╚════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddBookInteractive(); break;
                    case 2: AddReaderInteractive(); break;
                    case 3: IssueBookInteractive(); break;
                    case 4: ReturnBookInteractive(); break;
                    case 5: ShowReaderBooksInteractive(); break;
                    case 6: ShowAllBooks(); break;
                    case 7: ShowAllReaders(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}
