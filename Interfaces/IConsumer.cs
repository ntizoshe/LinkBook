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
    public interface IConsumer
    {
        Consumer GetByEmail(string email);
        Consumer GetById(int id);
        Consumer Details(string id);
        void Create(Consumer consumer);
        void Edit(Consumer consumer);
        bool Delete(Consumer consumer);
        IQueryable<Consumer> GetConsumers(string searchString, string sortOrder);
    }
}
