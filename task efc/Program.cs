using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace task_efc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new LibraryContext();

            while (true)
            {
                Console.WriteLine(" library system :");
                Console.WriteLine("1 Add Author");
                Console.WriteLine("2 List Authors");
                Console.WriteLine("3 Update Author");
                Console.WriteLine("4 Delete Author");
                Console.WriteLine("0 Exit");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        AddAuthor(context);
                        break;
                    case "2":
                        ListAuthors(context);
                        break;
                    case "3":
                        UpdateAuthor(context);
                        break;
                    case "4":
                        DeleteAuthor(context);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid ");
                        break;
                }
            }
        }

        static void AddAuthor(LibraryContext context)
        {
            Console.Write("enter author name ");
            string name = Console.ReadLine();
            Console.Write("enter birth date : ");
            DateTime birthDate = DateTime.Parse(Console.ReadLine());

            var author = new Author { Name = name, BirthDate = birthDate };
            context.Authors.Add(author);
            context.SaveChanges();

            Console.WriteLine("author added");
        }

        static void ListAuthors(LibraryContext context)
        {
            var authors = context.Authors.ToList();
            Console.WriteLine("author list");
            foreach (var a in authors)
            {
                Console.WriteLine($"{a.Id}. {a.Name} ({a.BirthDate.ToShortDateString()})");
            }
        }

        static void UpdateAuthor(LibraryContext context)
        {
            Console.Write("enter author id ");
            int id = int.Parse(Console.ReadLine());
            var author = context.Authors.Find(id);

            if (author == null)
            {
                Console.WriteLine("not found");
                return;
            }

            Console.Write("enter new name");
            author.Name = Console.ReadLine();
            context.SaveChanges();

            Console.WriteLine("author updated");
        }

        static void DeleteAuthor(LibraryContext context)
        {
            Console.Write("enter author id ");
            int id = int.Parse(Console.ReadLine());
            var author = context.Authors.Find(id);

            if (author == null)
            {
                Console.WriteLine("not found");
                return;
            }

            context.Authors.Remove(author);
            context.SaveChanges();

            Console.WriteLine(" Author deleted");
        }
    }
}
