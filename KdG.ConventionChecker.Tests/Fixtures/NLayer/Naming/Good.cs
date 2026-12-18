namespace Fixtures.NLayer.Naming.Good.BL
{
    public interface IUserManager { }
    public class UserManager : IUserManager { }
}

namespace Fixtures.NLayer.Naming.Good.DAL
{
    public interface IUserRepository { }
    public class UserRepository : IUserRepository { }
    public class DataSeeder { }
}