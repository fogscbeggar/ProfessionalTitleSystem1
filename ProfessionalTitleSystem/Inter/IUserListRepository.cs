using ProfessionalTitleSystem.Models;

namespace ProfessionalTitleSystem.Inter
{
    public interface IUserListRepository
    {
        Task<List<UserList>> GetAllAsync();
        Task<UserList> GetByIdAsync(int id);
        Task<UserList> AddAsync(UserList userlist);
        Task UpdateAsync(UserList usrlist);
        Task DeleteAsync(int id);
    }
}
