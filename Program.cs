using System;
using System.Collections.Generic;
using System.Linq;

namespace PracticalWork3
{
    // 1. Модель даних
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public override string ToString() => $"ID: {Id} | Назва: \"{Title}\" | Автор: {Author}";
    }

    // 2. Інтерфейс репозиторію (Узагальнення / Generics)
    public interface IRepository<T> where T : class
    {
        void Add(T item);
        void Remove(T item);
        IEnumerable<T> GetAll();
        T GetById(int id);
    }

    // 3. Реалізація репозиторію
    public class BookRepository : IRepository<Book>
    {
        private readonly List<Book> _books = new List<Book>();

        public void Add(Book item) => _books.Add(item);
        public void Remove(Book item) => _books.Remove(item);
        public IEnumerable<Book> GetAll() => _books;
        public Book GetById(int id) => _books.FirstOrDefault(b => b.Id == id);
    }

    // 4. Головний клас застосунку (UI логіка)
    class Program
    {
        static void Main(string[] args)
        {
            // Встановлюємо кодування для коректного відображення кирилиці
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            IRepository<Book> myLibrary = new BookRepository();

            // Додаємо дані
            myLibrary.Add(new Book { Id = 1, Title = "Десять негренят", Author = "Агата Крісті" });
            myLibrary.Add(new Book { Id = 2, Title = "Володар перснів", Author = "Джордж Толкін" });

            Console.WriteLine("--- Вміст репозиторію ---");
            foreach (var book in myLibrary.GetAll())
            {
                Console.WriteLine(book);
            }

            // Пошук
            Console.WriteLine("\n--- Пошук книги з ID 2 ---");
            var foundBook = myLibrary.GetById(2);
            Console.WriteLine(foundBook?.ToString() ?? "Не знайдено");

            // Видалення
            if (foundBook != null)
            {
                myLibrary.Remove(foundBook);
                Console.WriteLine("\n[Книгу видалено]");
            }

            Console.WriteLine("\n--- Список після видалення ---");
            foreach (var book in myLibrary.GetAll())
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}