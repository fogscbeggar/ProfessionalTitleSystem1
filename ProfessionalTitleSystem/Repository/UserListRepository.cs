using Microsoft.EntityFrameworkCore;
using ProfessionalTitleSystem.Data;
using ProfessionalTitleSystem.Inter;
using ProfessionalTitleSystem.Models;
using System;

namespace ProfessionalTitleSystem.Repository
{
    public class UserListRepository : IUserListRepository
    {
        private readonly SqlServerDbContext _context;

        public UserListRepository(SqlServerDbContext context)
        {
            _context = context;
        }

        public Task<UserList> AddAsync(UserList userlist)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<UserList>> GetAllAsync()
        {
            return await _context.UserLists.ToListAsync();
            //throw new NotImplementedException();
        }

        public Task<UserList> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(UserList usrlist)
        {
            throw new NotImplementedException();
        }
    }
}
