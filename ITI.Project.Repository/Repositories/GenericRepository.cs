using ITI.Project.Core.Repositories.Contract;
using ITI.Project.Repository.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using ProjectITI.MVC.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Project.Repository.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }
        public IEnumerable<TEntity> GetAll()
        {
            if (typeof(TEntity)==typeof(Department))
                {
                return (IEnumerable<TEntity>)_context.Departments.Include(p =>p.Students).ToList();
            }
            return _context.Set<TEntity>().ToList();
        }
        public TEntity Get(int id)
        {
            return _context.Set<TEntity>().Find(id);
        }
        public void Add(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
        }
        public void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
        }
        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);

        } 

        
    }
}
