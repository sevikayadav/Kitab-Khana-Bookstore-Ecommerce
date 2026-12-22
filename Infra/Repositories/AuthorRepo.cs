using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class AuthorRepo:GenericRepo<Author>,IAuthorRepo
    {
        BookContext cntx;
        public AuthorRepo(BookContext cntx):base(cntx)
        {
            this.cntx = cntx;
        }
    }
}
