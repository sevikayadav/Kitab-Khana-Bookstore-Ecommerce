using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class StoreRepo:IStoreRepo
    {
        BookContext cntx;
        public StoreRepo(BookContext cntx)
        {
            this.cntx = cntx;
        }
        public async Task<LoginResultDto> Login(LoginDto rec)
        {
            LoginResultDto res = new LoginResultDto();
            var urec = await this.cntx.BookStores.SingleOrDefaultAsync(p => p.EmailId == rec.EmailId && p.Password == rec.Password);
            if (urec != null)
            {
                res.IsLoggedIn = true;
                res.LoggedInId = urec.BookStoreId;
                res.LoggedInName = urec.StoreName;

            }
            else
            {
                res.IsLoggedIn = false;
                res.Message = "Invalid EmailId or Password! ";
            }
            return res;
        }
        public async Task<RepoResultDto> ChangePassword(ChangePasswordDto rec, Int64 storeId)
        {
            RepoResultDto res = new RepoResultDto();
            var srec = await this.cntx.BookStores.FindAsync(storeId);
            if (srec == null)
            {
                res.IsSuccess = false;
                res.Message = "Store Not Found!";
                return res;
            }
            if (srec.Password == rec.OldPassword)
            {
                srec.Password = rec.NewPassword;
                await this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                res.Message = "Password changes successfully";
                return res;
            }
            else
            {
                res.IsSuccess = false;
                res.Message = "Invalid Old Password";
                return res;
            }
        }
        public async Task<RepoResultDto>EditProfile(EditProfileDto rec,Int64 storeId)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
                var srec = await this.cntx.BookStores.FindAsync(storeId);
                srec.Address = rec.Address;
                srec.WebsiteUrl = rec.WebsiteUrl;
                srec.MobileNo = rec.MobileNo;
                await this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                res.Message = "Profile Update Successfully";
            }
            catch(Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }
            return res;
        }
        public async Task<EditProfileDto>GetById(Int64 storeId)
        {
            var rec = from t in this.cntx.BookStores
                      where t.BookStoreId == storeId
                      select new EditProfileDto
                      {
                          Address = t.Address,
                          EmailId=t.EmailId,
                          MobileNo=t.MobileNo,
                          Password=t.Password,
                          StoreName=t.StoreName,
                          WebsiteUrl=t.WebsiteUrl
                      };
            return rec.FirstOrDefault();


        }
            
    }
}
