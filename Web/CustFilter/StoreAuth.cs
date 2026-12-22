using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Web.CustFilter
{
    public class StoreAuth:ActionFilterAttribute,IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        
        {
            if (context.HttpContext.Session.GetString("BookStoreId") == null)
            {
                context.Result = new RedirectToActionResult("SignIn", "ManageStore", new { area = "" });
            }
        }
    }
}
