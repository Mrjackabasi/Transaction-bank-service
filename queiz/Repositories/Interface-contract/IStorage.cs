using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Interface_contract
{
   public  interface IStorage<T>
    {
        void save(List<T> Entity);
        List<T> GetAll();
    }
}
