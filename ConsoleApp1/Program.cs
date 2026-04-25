using System;
using Microsoft.EntityFrameworkCore;
using ReadMoreBooks.Models;

namespace ConsoleApp1
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //Assignment 1
            Console.WriteLine("Hello World!");

            using var context = new BooksDbContext();
          
            // context.Database.Migrate(); 

            var author = new Author
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Biography = "John Doe is a prolific author known for his thrilling novels.",
                DateOfBirth = new DateTime(1970, 1, 1)
            };

            var category = new Category
            {
                Name = "Fiction",
                Description = "Fictional books that tell imaginative stories.",
                IsActive = true
            };

            var book = new Book
            {
                Title = "The Great Adventure",
                ISBN = "123-4567890123",
                Price = 19.99m,
                Pages = 350,
                YearPublished = 2020,
                InStock = true,
                Author = author,
                Category = category
            };

            context.Books.Add(book);
            context.SaveChanges();

            Console.WriteLine("Book added successfully!");
            //6. Demonstrate that the database is created correctly
            var books = context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToList();
            foreach (var b in books)
            { Console.WriteLine($"Title: {b.Title}, Author: {b.Author.FirstName} {b.Author.LastName}, Category: {b.Category.Name}");
            };



            //----------------------
         
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("Assignment 2");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
