using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Rating = "R",
                    Price = 7.99M
                },
                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    Genre = "Comedy",
                    Rating = "PG",
                    Price = 8.99M
                },
                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    Genre = "Comedy",
                    Rating = "PG",
                    Price = 9.99M
                },
                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    Genre = "Western",
                    Rating = "R",
                    Price = 3.99M
                },
                new Movie
                {
                    Title = "Beverly Hills Chihuahua",
                    ReleaseDate = DateTime.Parse("2008-3-14"),
                    Genre = "Family",
                    Rating = "PG",
                    Price = 5.99M
                },
                new Movie
                {
                    Title = "Alice in Wonderland",
                    ReleaseDate = DateTime.Parse("2010-3-14"),
                    Genre = "Family",
                    Rating = "PG",
                    Price = 6.99M
                },

                new Movie
                {
                    Title = "Top Gun: Maverick",
                    ReleaseDate = DateTime.Parse("2022-5-27"),
                    Genre = "Action",
                    Rating = "PG-13",
                    Price = 14.99M
                },

                new Movie
                {
                    Title = "John Wick",
                    ReleaseDate = DateTime.Parse("2014-10-24"),
                    Genre = "Action",
                    Rating = "R",
                    Price = 14.99M
                }

            );
            context.SaveChanges();
        }
    }
}

// dotnet ef migrations add InitialCreate 
// dotnet ef database update