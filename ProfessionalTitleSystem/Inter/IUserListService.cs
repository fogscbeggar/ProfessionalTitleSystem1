using ProfessionalTitleSystem.Models;

namespace ProfessionalTitleSystem.Inter
{
    public interface IUserListService
    {
        Task<List<UserList>> GetAllUserListsAsync();
        Task<UserList> GetUserListByIdAsync(int id);
        Task<UserList> CreateUserListAsync(UserList userlist);
        Task UpdateUserListAsync(UserList userlist);
        Task DeleteUserListAsync(int id);
    }
}
