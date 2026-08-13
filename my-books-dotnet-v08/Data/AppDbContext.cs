using Microsoft.EntityFrameworkCore;
using my_books_dotnet_v08.Data.Models;

namespace my_books_dotnet_v08.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }

        public DbSet<Book> Books { get; set; }
    }
}
