using System;
using System.Collections.Generic;

namespace Persons.DAL;

public interface ICrud<T>
{
    public IEnumerable<T> GetAll();
    public T GetById(Guid id);

    public void Add(T entity);
    public void Update(T entity);
    public void Delete(Guid id);
}