using WEB_SHOW_LED.Data;
using WEB_SHOW_LED.Core.Repositories;
using Microsoft.AspNetCore.Identity;

namespace WEB_SHOW_LED.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly UserLoginContext _context;

        public RoleRepository(UserLoginContext context)
        {
            _context = context;
        }

        public ICollection<IdentityRole> GetRoles()
        {
            return _context.Roles.ToList();
        }
    }
}
