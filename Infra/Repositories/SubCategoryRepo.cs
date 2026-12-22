using Core;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class SubCategoryRepo:GenericRepo<SubCategory>,ISubCategoryRepo
    {
        BookContext cntx;
        public SubCategoryRepo(BookContext cntx):base(cntx)
        {
            this.cntx = cntx;
        }

        public async Task<List<SubCategoryDto>>GetByMainCategory(long mainCategoryId)
        {
            var res = await (from t in this.cntx.SubCategories
                             where t.MainCategoryId == mainCategoryId
                             select new SubCategoryDto
                             {
                                 SubCategoryId = t.SubCategoryId,
                                 SubCategoryName = t.SubCategoryName,
                             }).ToListAsync();
                          return res;
        }
    }
}
