using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities.Identity;

namespace ByWay.Core.Services.Contracts
{
    public interface IAuthService
    {
        Task<string> GenerateToken(AppUser user);
    }
}
