using WEB_SHOW_LED.Data;
using Microsoft.AspNetCore.Identity;

namespace WEB_SHOW_LED.Core.Repositories
{
    public interface IRoleRepository
    {
        ICollection<IdentityRole> GetRoles();
    }
}
