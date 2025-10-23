using Project.BLL.ManagerServices.Abstracts;
using Project.DAL.Repositories.Abstracts;
using Project.ENTITIES.CoreInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Project.BLL.ManagerServices.Concretes
{
    public class BaseManager<T> : IManager<T> where T : class, IEntity
    {

        IRepository<T> _iRep;

        public BaseManager(IRepository<T> iRep)
        {
            _iRep = iRep;
        }
        public string Add(T item)
        {
            item.CreatedDate = item.CreatedDate.AddHours(3);
            _iRep.Add(item);
            return "Ekleme başarılıdır.";
      
        }

        public async Task AddAsync(T item)
        {
            item.CreatedDate = item.CreatedDate.AddHours(3);
            await _iRep.AddAsync(item);
            
           
        }

        public string AddRange(List<T> list)
        {
            if (list.Count > 5) {

                return "En fazla 5 veri girebilirsiniz.";
            }
            
            _iRep.AddRange(list);
            return "Ekleme başarılı.";
        }

        public async Task AddRangeAsync(List<T> list)
        {
            await _iRep.AddRangeAsync(list);

        }

        public bool Any(Expression<Func<T, bool>> exp)
        {
           return  _iRep.Any(exp);
          
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> exp)
        {
            return await _iRep.AnyAsync(exp);
        }

        public void Delete(T item)
        {
            if (item.CreatedDate == default) {

                return;
            }
            _iRep.Delete(item);
        }

        public void DeleteRange(List<T> list)
        {
            _iRep.DeleteRange(list);
        }

        public string Destroy(T item)
        {
            if (item.Status == ENTITIES.Enums.DataStatus.Deleted)
            {
                _iRep.Destroy(item);
            }
            return "Veriyi silemezsiniz çünkü pasif değil";
        }

        public string DestroyRange(List<T> list)
        {
            foreach (T item in list) return  Destroy(item);
            return "Silme işleminde sorunla karşılaşıldı,lütfen veri durumunun pasif olduğundan emin olunuz";
        }

        public async Task<T> FindAsync(int id)
        {
            return await _iRep.FindAsync(id);
        }

        public T FirstOrDefault(Expression<Func<T, bool>> exp)
        {
            return _iRep.FirstOrDefault(exp);
        }

        public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> exp)
        {
            return await _iRep.FirstOrDefaultAsync(exp);
        }

        public List<T> GetActives()
        {
            return _iRep.GetActives();
        }

        public async Task<List<T>> GetActivesAsync()
        {
            return await _iRep.GetActivesAsync();
        }

        public List<T> GetAll()
        {
           return  _iRep.GetAll();
        }

        public List<T> GetFirstDatas(int count)
        {
            return _iRep.GetFirstDatas(count);
        }

        public List<T> GetLastDatas(int count)
        {
            return _iRep.GetLastDatas(count);
        }

        public List<T> GetModifieds()
        {
            return _iRep.GetModifieds();
        }

        public List<T> GetPassives()
        {
            return _iRep.GetPassives();
        }

        public object Select(Expression<Func<T, object>> exp)
        {
            return _iRep.Select(exp);
        }

        public IQueryable<X> Select<X>(Expression<Func<T, X>> exp)
        {
            return _iRep.Select(exp);
        }

        public async  Task UpdateAsync(T item)
        {
             await _iRep.UpdateAsync(item);
        }

        public Task UpdateRangeAsync(List<T> list)
        {
            return _iRep.UpdateRangeAsync(list);
        }

        public List<T> Where(Expression<Func<T, bool>> exp)
        {
            return _iRep.Where(exp);
        }
    }
}
