using MTPortfolio.Repository.Interfaces;
using PPDB.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPortfolio.Repository.Class
{
    public class ProjectRepository : IProjectRepository
    {
        AutoGenerateContext context;
        public ProjectRepository(AutoGenerateContext context)
        {
            this.context = context;
        }

        public async Task<List<Print>> List()
        {
            List<Print> ret = new List<Print>();
            try
            {
                ret = await Task.FromResult(context.Prints.ToList());
            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
            return ret;
        }

        public async Task<Print> Get(int id)
        {
            Print ret = new Print();
            try
            {
                ret = await Task.FromResult(context.Prints.ToList().First(x => x.Id == id));
            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
            return ret;
        }

        public void Save(Print item)
        {
            try
            {
                if (item.Id == 0) 
                {
                    context.Add(item);
                }
                else
                {
                    context.Update(item);
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
        }
    }
}
