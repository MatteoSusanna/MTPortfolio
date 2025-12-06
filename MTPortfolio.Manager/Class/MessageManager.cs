using MTPortfolio.Manager.Interfaces;
using MTPortfolio.Repository.Class;
using MTPortfolio.Repository.Interfaces;
using PPDB.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPortfolio.Manager.Class
{
    public class MessageManager : IMessageManager
    {
        public IMessageRepository MessageRepository;
        public MessageManager(IMessageRepository messageRepository)
        {
            this.MessageRepository = messageRepository;
        }

        public async Task<List<Message>> List()
        {
            List<Message> ret = new List<Message>();
            try
            {
                ret = await MessageRepository.List();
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
                await MessageRepository.Save(item);
            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
        }
    }
}
