using MTPortfolio.Repository.Interfaces;
using PPDB.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPortfolio.Repository.Class
{
    public class UserRepository : IUserRepository
    {
        AutoGenerateContext context;
        public UserRepository(AutoGenerateContext context) 
        { 
            this.context = context;
        }

        public async Task<User> Get(string userName)
        {
            User ret = new User();
            try
            {
                ret = await Task.FromResult(context.Users.Where(a => a.Username == userName).First());
            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
            return ret;
        }
    }
}
