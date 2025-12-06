using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PPDB.Model.Entity;

namespace MTPortfolio.Repository.Interfaces
{
    public interface IMessageRepository
    {
        Task<List<Message>> List();
        Task Save(Message item);
    }
}
