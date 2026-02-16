//E- COMMERCE SYSTEM = ASP.NET CORE MVC ASSIGNMENT 2025



//                 Surname & Initials                 Student Number
// Progremmers    : MS Ntiwane                        221044424
//                : ML Mashele                        223057667
//                : DP Nkuna                          222002054
//                : RF Selepe                         220034826
//                : P  Khosa                          222001623
//                : N  Ndlovu                         223038645

using ASPNETCore_DB.Models;

namespace ASPNETCore_DB.Interfaces
{
    public interface IStudent
    {
        IQueryable<Student> GetStudents(string searchString, string sortOrder);
        Student Details(string id);
        Student ByEmail(string id);
        Student Create(Student student);
        Student Edit(Student student);
        bool Delete(Student student);
        bool IsExist(string id);
    }
}
