using ProfessionalTitleSystem.Inter;
using ProfessionalTitleSystem.Models;

namespace ProfessionalTitleSystem.Services
{
    // 实现类
    public class UserListService : IUserListService
    {
        private readonly IUserListRepository _userListRepository;

        // 依赖注入仓储
        public UserListService(IUserListRepository userListRepository)
        {
            _userListRepository = userListRepository;
        }

        public Task<UserList> CreateProductAsync(UserList userlist)
        {
            throw new NotImplementedException();
        }

        public Task<UserList> CreateUserListAsync(UserList userlist)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task DeleteUserListAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<UserList>> GetAllUserListsAsync()
        {
            return _userListRepository.GetAllAsync();
            //throw new NotImplementedException();
        }

        public Task<UserList> GetUserListByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateUserListAsync(UserList userlist)
        {
            throw new NotImplementedException();
        }
    }
}
