using PPDB.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPortfolio.Manager.Interfaces
{
    public interface IUserManager
    {
        Task<User> Get(string userName);
    }
}
