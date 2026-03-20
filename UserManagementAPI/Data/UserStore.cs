using UserManagementAPI.Models;

namespace UserManagementAPI.Data
{
    public static class UserStore
    {
        public static List<User> Users = new List<User>()
        {
            new User { Id = 1, Name = "Demo", Email = "demo@test.com", Age = 25 }
        };
    }
}