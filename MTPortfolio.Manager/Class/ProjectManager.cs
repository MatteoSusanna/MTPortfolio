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
    public class ProjectManager : IProjectManager
    {
        public IProjectRepository ProjectRepository;
        public ProjectManager(IProjectRepository projectRepository)
        {
            this.ProjectRepository = projectRepository;
        }

        public async Task<List<Print>> List()
        {
            List<Print> ret = new List<Print>();
            try
            {
                ret = await ProjectRepository.List();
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
                ret = await ProjectRepository.Get(id);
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
                ProjectRepository.Save(item);
            }
            catch (Exception ex)
            {
                throw new Exception(message: ex.Message);
            }
        }
    }
}
