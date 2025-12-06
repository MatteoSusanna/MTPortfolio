using PPDB.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPortfolio.Manager.Interfaces
{
    public interface IMessageManager
    {
        Task<List<Message>> List();
        Task Save(Message item);
    }
}
