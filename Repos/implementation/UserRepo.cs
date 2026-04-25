using VehicleSystem.Data;
using VehicleSystem.Models;
using VehicleSystem.Repos.Interface;

namespace VehicleSystem.Repos.implementation
{
    public class UserRepo : IUser
    {
        public readonly VehicleContext context;
        public UserRepo(VehicleContext context)
        {
            this.context = context;
        }
        public void Add(User user)
        {
            context.Users.Add(user);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            var s = context.Users.Find(id);
            if (s != null)
            {
                context.Users.Remove(s);
                context.SaveChanges() ;
            }
        }

        public List<User> GetAll()
        {
            return context.Users.ToList();
        }

        public User GetById(int id)
        {
            return context.Users.Find(id);
        }

        public List<User> GetUser(string Name)
        {
            var d = context.Users.Where(x => x.Name.Contains(Name)).ToList();
            return d;
        }

        public void Update(User user)
        {
           context.Update(user);
            context.SaveChanges();
        }
    }
}
