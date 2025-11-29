using ITI.Project.Core;
using ITI.Project.Core.Repositories.Contract;
using ITI.Project.Repository.Data.Contexts;
using ITI.Project.Repository.Repositories;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly Hashtable _repositories;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            _repositories = new Hashtable();
        }
        public int Complete()
        {
           return _context.SaveChanges();
        }

        public IGenericRepository<TEnity> Repository<TEnity>() where TEnity : class
        {
            var type = typeof(TEnity).Name;
            if (!_repositories.ContainsKey(type))
            {
                var repository = new GenericRepository<TEnity>(_context);
                _repositories.Add(type, repository);
            }
            return _repositories[type] as IGenericRepository<TEnity>;
        }
    }
}
