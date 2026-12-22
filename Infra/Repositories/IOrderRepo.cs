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
    public interface IOrderRepo
    {
       Task<RepoResultDto> PlaceOrder(Int64 userid, PaymentModeEnum paymentmode);
        Task<List<Order>> GetAll();
        Task<Order> GetOrderById(Int64 id);
        Task<RepoResultDto> DispatchOrder(OrderDispatch rec);
        Task<List<Order>> NewOrders();
        Task<List<Order>> DispatchedOrder();
        Task<List<Order>> NewOrders(Int64 userid);
        Task<List<Order>> DispatchedOrder(Int64 userid);


    }
}
