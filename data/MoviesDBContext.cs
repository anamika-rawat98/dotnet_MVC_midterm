using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoviesApp.Models;

namespace MoviesApp.data
{
    public class MoviesDBContext: DbContext
    {
        public MoviesDBContext(DbContextOptions<MoviesDBContext> options)
        : base(options){ }
        public DbSet<Movie> Movies { get; set; }
    }
}


