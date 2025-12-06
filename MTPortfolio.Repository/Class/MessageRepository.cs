using MTPortfolio.Repository.Interfaces;
using PPDB.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPortfolio.Repository.Class
{
    public class MessageRepository : IMessageRepository
    {
        AutoGenerateContext context;
        public MessageRepository(AutoGenerateContext context)
        {
            this.context = context;
        }
        public async Task<List<Message>> List()
        {
            List<Message> ret = new List<Message>();
            try
            {
                ret = await Task.FromResult(context.Messages.ToList());
            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
            return ret;
        }

        public async Task Save(Message item)
        {
            try
            {
                await Task.FromResult(context.Add(item));
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
        }
    }

}
