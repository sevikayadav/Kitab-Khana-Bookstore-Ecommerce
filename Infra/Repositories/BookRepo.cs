using Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class BookRepo:GenericRepo<Book>,IBookRepo
    {
        BookContext cntx;
        public BookRepo(BookContext cntx):base(cntx)
        {
            this.cntx = cntx;
        }
        public async Task<List<Book>> GetByCategory(long cid)
        {
            
            return await this.cntx.Books.Where(p => p.SubCategoryId == cid).ToListAsync();
        }
        

    }
}
