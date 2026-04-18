using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore_Session01
{
    internal class EfcoreDbContext: DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database=EF01G01; Trusted_Connection=True; TrustServerCertificate=True");
        }

        public  DbSet<Book>  Books { get; set; }
        public DbSet<Author> Authors { get; set; }

    }
}
