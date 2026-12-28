using System;
using LibraryManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.DataAccess;

public static class DataSeeder
{
  public static async Task SeedAsync(IServiceProvider serviceProvider)
  {
    using var scope = serviceProvider.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

    var authors = new List<Author>();
    var categories = new List<Category>();
    var books = new List<Book>();

    // Check for any Authors data in the database
    if (!await dbContext.Authors.AnyAsync())
    {
      authors = new List<Author>
      {
        new Author { FirstName = "George", LastName = "Orwell", YearOfBirth = 1903 },
        new Author { FirstName = "Jane", LastName = "Austen", YearOfBirth = 1775 },
        new Author { FirstName = "Mark", LastName = "Twain", YearOfBirth = 1835 },
        new Author { FirstName = "J.K.", LastName = "Rowling", YearOfBirth = 1965 },
        new Author { FirstName = "Ernest", LastName = "Hemingway", YearOfBirth = 1899 }
      };
      await dbContext.Authors.AddRangeAsync(authors);
      await dbContext.SaveChangesAsync();
    }

    if (!await dbContext.Categories.AnyAsync())
    {
      categories = new List<Category>
      {
        new Category { Name = "Fiction" },
        new Category { Name = "Non-Fiction" },
        new Category { Name = "Science Fiction" },
        new Category { Name = "Fantasy" },
        new Category { Name = "Biography" }
      };
      await dbContext.Categories.AddRangeAsync(categories);
      await dbContext.SaveChangesAsync();
    }

    var orwell = await dbContext.Authors.FirstAsync(author => author.LastName == "Orwell");
    var austen = await dbContext.Authors.FirstAsync(author => author.LastName == "Austen");
    var twain = await dbContext.Authors.FirstAsync(author => author.LastName == "Twain");
    var rowling = await dbContext.Authors.FirstAsync(author => author.LastName == "Rowling");
    var hemingway = await dbContext.Authors.FirstAsync(author => author.LastName == "Hemingway");

    var fiction = await dbContext.Categories.FirstAsync(category => category.Name == "Fiction");
    var nonFiction = await dbContext.Categories.FirstAsync(category => category.Name == "Non-Fiction");
    var scienceFiction = await dbContext.Categories.FirstAsync(category => category.Name == "Science Fiction");
    var fantasy = await dbContext.Categories.FirstAsync(category => category.Name == "Fantasy");
    var biography = await dbContext.Categories.FirstAsync(category => category.Name == "Biography");

    if (!await dbContext.Books.AnyAsync())
    {
      books = new List<Book>
      {
        new Book { Title = "1984", TotalCopies = 5, AvailableCopies = 5, CategoryId = scienceFiction.Id, Authors = [orwell] },
        new Book { Title = "Animal Farm", TotalCopies = 5, AvailableCopies = 5, CategoryId = fiction.Id, Authors = [orwell] },
        new Book { Title = "Down and Out in Paris and London", TotalCopies = 5, AvailableCopies = 5, CategoryId = nonFiction.Id, Authors = [orwell]},

        new Book { Title = "Pride and Prejudice", TotalCopies = 5, AvailableCopies = 5, CategoryId = fiction.Id, Authors = [austen] },
        new Book { Title = "Sense and Sensibility", TotalCopies = 5, AvailableCopies = 5, CategoryId = fiction.Id, Authors =  [austen]  },
        new Book { Title = "Emma", TotalCopies = 5, AvailableCopies = 5, CategoryId = fiction.Id, Authors =  [austen]  },

        new Book { Title = "The Adventures of Tom Sawyer", TotalCopies = 5, AvailableCopies = 5, CategoryId = fiction.Id, Authors = [twain]  },
        new Book { Title = "The Prince and the Pauper", TotalCopies = 5, AvailableCopies = 5, CategoryId = fiction.Id, Authors = [twain] },
        new Book { Title = "Life on the Mississippi", TotalCopies = 5, AvailableCopies = 5, CategoryId = nonFiction.Id, Authors = [twain] },

        new Book { Title = "Harry Potter and the Philosopher's Stone", TotalCopies = 5, AvailableCopies = 5, CategoryId = fantasy.Id, Authors = [rowling] },
        new Book { Title = "Harry Potter and the Chamber of Secrets", TotalCopies = 5, AvailableCopies = 5, CategoryId = fantasy.Id, Authors = [rowling] },
        new Book { Title = "Harry Potter and the Prisoner of Azkaban", TotalCopies = 5, AvailableCopies = 5, CategoryId = fantasy.Id, Authors = [rowling] },

        new Book { Title = "The Old Man and the Sea", TotalCopies = 5, AvailableCopies = 5, CategoryId = fiction.Id, Authors = [hemingway] },
        new Book { Title = "For Whom the Bell Tolls", TotalCopies = 5, AvailableCopies = 5, CategoryId = fiction.Id, Authors = [hemingway] },
        new Book { Title = "The Sun Also Rises", TotalCopies = 5, AvailableCopies = 5, CategoryId = fiction.Id, Authors = [hemingway] }
      };
      await dbContext.Books.AddRangeAsync(books);
      await dbContext.SaveChangesAsync();
    }
  }
}
