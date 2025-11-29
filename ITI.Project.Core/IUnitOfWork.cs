using ITI.Project.Core.Repositories.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Core
{
    public interface IUnitOfWork
    {
        int Complete();
        IGenericRepository<TEnity>Repository<TEnity>() where TEnity : class;
    }
}
