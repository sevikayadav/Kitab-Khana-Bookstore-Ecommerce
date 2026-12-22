using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public interface IStoreRepo
    {
        
        Task<LoginResultDto> Login(LoginDto rec);
        Task<RepoResultDto> ChangePassword(ChangePasswordDto rec, Int64 storeId);
        Task<RepoResultDto> EditProfile(EditProfileDto rec, Int64 storeId);
        Task<EditProfileDto> GetById(Int64 storeId);
    }
}
