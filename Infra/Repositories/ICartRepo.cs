using Core;
using Infra.Dtos;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public interface ICartRepo
    {
        Task<RepoResultDto> AddtoCart(Int64 userid,Int64 bookid);
        public Task<int> GetCartCount(Int64 userid);
        public Task<List<Cart>> GetCart(Int64 userid);
        public Task<RepoResultDto> RemoveCart(Int64 carid);
        //public Task<RepoResultDto> PlaceOrder(Int64 userid, PaymentModeEnum paymentmode);

    }
}
