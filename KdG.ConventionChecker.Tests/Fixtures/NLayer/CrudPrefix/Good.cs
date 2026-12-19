namespace Fixtures.NLayer.CrudPrefix.Good.BL
{
    public class UserManager
    {
        public string Name { get; set; } = ""; 

        public void AddUser() { }
        public void GetUser() { }
        public void ChangeUser() { }
        public void RemoveUser() { }
    }

    public class DataSeeder                
    {
        public void Seed() { }
    }
}

namespace Fixtures.NLayer.CrudPrefix.Good.DAL
{
    public class UserRepository
    {
        public void CreateUser() { }
        public void ReadUser() { }
        public void UpdateUser() { }
        public void DeleteUser() { }
    }

    public class DataSeeder
    {
        public void Seed() { }
    }
}