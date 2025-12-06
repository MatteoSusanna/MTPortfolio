using MTPortfolio.Manager.Interfaces;
using MTPortfolio.Repository.Interfaces;
using PPDB.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPortfolio.Manager.Class
{
    public class UserManager : IUserManager
    {
        public IUserRepository UserRepository;
        public UserManager(IUserRepository userRepository)
        {
            this.UserRepository = userRepository;
        }

        public async Task<User> Get(string userName)
        {
            User ret = new User();
            try
            {
                ret = await UserRepository.Get(userName);
            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
            return ret;
        }

    }
}
