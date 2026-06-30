using EduHome.DTOS.Responses;
using EduHome.DTOS.Role;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleService(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<ApiResponse> CreateAsync(string name)
        {
            var role = new IdentityRole { Name = name.ToLower() };
            var result = await _roleManager.CreateAsync(role);
            return !result.Succeeded ? new ApiResponse
            {
                StatusCode = Convert.ToInt32(result.Errors.FirstOrDefault().Code),
                Message = result.Errors.FirstOrDefault().Description
            } :
                new ApiResponse
                {
                    StatusCode = 201,
                    Message = "Created successfully!"
                };

        }

        public async Task<ApiResponse> GetAllAsync()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            var dtos = roles.Select(role => new RoleGetDto { Id = role.Id, Name = role.Name });
            return new ApiResponse { StatusCode = 200, Data = dtos };
        }

        public async Task<ApiResponse> RemoveAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return new ApiResponse { StatusCode = 404, Message = "Role not found!" };
            var result = await _roleManager.DeleteAsync(role);
            return !result.Succeeded ? new ApiResponse
            {
                StatusCode = Convert.ToInt32(result.Errors.FirstOrDefault().Code),
                Message = result.Errors.FirstOrDefault().Description
            } :
            //succeed
                new ApiResponse
                {
                    StatusCode = 204
                };
        }
    }
}
