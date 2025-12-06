using PPDB.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPortfolio.Repository.Interfaces
{
    public interface IProjectRepository
    {
        Task<List<Print>> List();
        Task<Print> Get(int id);
        void Save(Print item);
    }
}
