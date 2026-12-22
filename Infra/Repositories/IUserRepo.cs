using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public interface IUserRepo
    {
        
        Task<LoginResultDto> Login(LoginDto rec);
        Task<RepoResultDto> Register(RegistrationDto rec);
        Task<RepoResultDto> ChangePassword(ChangePasswordDto rec, Int64 userid);
        Task<UserProfileDto>GetById(long userid);
        Task<RepoResultDto> EditProfile(UserProfileDto rec, Int64 userid);


    }
}
