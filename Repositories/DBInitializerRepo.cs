//E- COMMERCE SYSTEM = ASP.NET CORE MVC ASSIGNMENT 2025



//                 Surname & Initials                 Student Number
// Progremmers    : MS Ntiwane                        221044424
//                : ML Mashele                        223057667
//                : DP Nkuna                          222002054
//                : RF Selepe                         220034826
//                : P  Khosa                          222001623
//                : N  Ndlovu                         223038645

using ASPNETCore_DB.Data;
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;

namespace ASPNETCore_DB.Repositories
{
    public class DBInitializerRepo : IDBInitializer
    {
        public void Initialize(SQLiteDBContext context)
        {
            context.Database.EnsureCreated();

            if (context.Students.Any())
            {
                return;   // DB has been seeded
            }

            var students = new Student[]
            {
                new Student{StudentNumber="2021000001",FirstName="Alexander",Surname = "May",
                EnrollmentDate=DateTime.Parse("2021-02-03"), Photo = "DefaultPic.png", Email = "DefaultEmail@gmail.com"},
                            new Student{StudentNumber="2012000002",
                FirstName="Meredith",Surname="Alonso",EnrollmentDate=DateTime.Parse("2021-02-01"), Photo = "DefaultPic.png", Email = "DefaultEmail@gmail.com"},
                            new Student{StudentNumber="2021000003",
                FirstName="Arturo",Surname="Anand",EnrollmentDate=DateTime.Parse("2021-02-04"), Photo = "DefaultPic.png", Email = "DefaultEmail@gmail.com"}
            };
            foreach (Student s in students)
            {
                context.Students.Add(s);
            }
            context.SaveChanges();
        }
    }
}
