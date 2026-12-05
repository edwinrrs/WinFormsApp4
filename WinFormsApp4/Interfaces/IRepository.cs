using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    internal interface IRepository<T, TId> : IUnidOfWork where T : class, IFactory<T>, IIdentity<TId>, ISerialize<T>
    {
        void Add(T obj);
        void Update(T obj);
        void Delete(TId id);
        bool Exist(TId id);
        T GetById(TId id);
        IEnumerable<T> GetAll();
        bool IsEmpty();
    }
}
