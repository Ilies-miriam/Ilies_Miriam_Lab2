using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ilies_Miriam_Lab2.Models;

namespace Ilies_Miriam_Lab2.Data
{
    public class Ilies_Miriam_Lab2Context : DbContext
    {
        public Ilies_Miriam_Lab2Context (DbContextOptions<Ilies_Miriam_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Ilies_Miriam_Lab2.Models.Book> Book { get; set; } = default!;
    }
}
