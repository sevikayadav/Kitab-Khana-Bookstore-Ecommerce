using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class DispatchAgencyRepo:GenericRepo<DispatchAgency>,IDispatchAgencyRepo
    {
        BookContext cntx;
        public DispatchAgencyRepo(BookContext cntx):base(cntx)
        {
            this.cntx = cntx;
        }
    }
}
