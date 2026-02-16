//E- COMMERCE SYSTEM = ASP.NET CORE MVC ASSIGNMENT 2025



//                 Surname & Initials                 Student Number
// Progremmers    : MS Ntiwane                        221044424
//                : ML Mashele                        223057667
//                : DP Nkuna                          222002054
//                : RF Selepe                         220034826
//                : P  Khosa                          222001623
//                : N  Ndlovu                         223038645

using ASPNETCore_DB.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCore_DB.Data
{
    public class SQLiteDBContext : DbContext
    {
        public SQLiteDBContext(DbContextOptions<SQLiteDBContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Consumer> Consumers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().ToTable("Student");
            modelBuilder.Entity<Consumer>().ToTable("Consumer");
         
        }

    }
}
