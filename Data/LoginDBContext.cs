//E- COMMERCE SYSTEM = ASP.NET CORE MVC ASSIGNMENT 2025



//                 Surname & Initials                 Student Number
// Progremmers    : MS Ntiwane                        221044424
//                : ML Mashele                        223057667
//                : DP Nkuna                          222002054
//                : RF Selepe                         220034826
//                : P  Khosa                          222001623
//                : N  Ndlovu                         223038645

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCore_DB.Data
{
    public class LoginDBContext : IdentityDbContext
    {
        public LoginDBContext(DbContextOptions<LoginDBContext> options) : base(options)
        {
        }
    }
}
