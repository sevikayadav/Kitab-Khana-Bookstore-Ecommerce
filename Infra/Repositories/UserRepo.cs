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
    public class UserRepo: IUserRepo
    {
        BookContext cntx;
        public UserRepo(BookContext cntx)
        {
            this.cntx = cntx;
        }
        public async Task<LoginResultDto> Login(LoginDto rec)
        {
            LoginResultDto res = new LoginResultDto();
            var urec = await this.cntx.Users.SingleOrDefaultAsync(p => p.EmailId == rec.EmailId && p.Password == rec.Password);
            if (urec != null)
            {
                res.IsLoggedIn = true;
                res.LoggedInId = urec.UserId;
                res.LoggedInName = urec.FullName;
                  
            }
            else
            {
                res.IsLoggedIn = false;
                res.Message = "Invalid EmailId or Password! ";
            }
            return res;
        }

        public async Task<RepoResultDto>Register(RegistrationDto rec)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
                var existingUser = await this.cntx.Users
           .FirstOrDefaultAsync(x => x.EmailId == rec.EmailId);

                if (existingUser != null)
                {
                    res.IsSuccess = false;
                    res.Message = "Email already registered. Please use another email.";
                    return res;
                }
                var userrec = new User()
                {
                    FirstName = rec.FirstName,
                    LastName = rec.LastName,
                    EmailId = rec.EmailId,
                    Password = rec.Password,
                    MobileNo = rec.MobileNo,

                };
              await this.cntx.Users.AddAsync(userrec);
                await this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                res.Message = "User Registerd Successfully";

                
            }
            catch(Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }
            return res;
        }
        public async Task<RepoResultDto> ChangePassword(ChangePasswordDto rec, Int64 userid)
        {
            RepoResultDto res = new RepoResultDto();
            var srec = await this.cntx.Users.FindAsync(userid);
            if (srec == null)
            {
                res.IsSuccess = false;
                res.Message = "User Not Found!";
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
        public async Task<RepoResultDto>EditProfile(UserProfileDto rec, Int64 userid)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
                var srec = await this.cntx.Users.FindAsync(userid);
                srec.Address = rec.Address;
                srec.Occupation = rec.Occuption;
                srec.MobileNo = rec.MobileNo;
                srec.GenderEnum = rec.Gender;
                await this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                res.Message = "Profile Update Successfully";
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }
            return res;
        }
        public async Task<UserProfileDto>GetById(Int64 userid)
        {
            var rec = from t in this.cntx.Users
                      where t.UserId == userid
                      select new UserProfileDto
                      {
                          Address = t.Address,
                          EmailId = t.EmailId,
                          MobileNo = t.MobileNo,
                          FirstName = t.FirstName,
                          LastName = t.LastName,
                          Occuption = t.Occupation,
                          Gender = t.GenderEnum,
                      };
            return   await rec.FirstOrDefaultAsync();


        }
    }
}
