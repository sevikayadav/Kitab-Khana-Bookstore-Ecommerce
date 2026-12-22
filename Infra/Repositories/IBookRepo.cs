using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public interface IBookRepo:IGeneric<Book>
    {
       public Task<List<Book>> GetByCategory(Int64 cid);
    }
}
