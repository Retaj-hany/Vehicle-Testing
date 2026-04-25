using VehicleSystem.Models;

namespace VehicleSystem.Repos.Interface
{
    public interface IUser
    {
        List<User> GetAll();
        List<User> GetUser(string Name);
        User GetById(int id);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
    }
}
