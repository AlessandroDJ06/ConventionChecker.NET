namespace Fixtures.NLayer.LooseCoupling.Good.DAL
{
    public interface IUserRepository { }
    public class UserRepository : IUserRepository { }
}

namespace Fixtures.NLayer.LooseCoupling.Good.BL
{
    using Fixtures.NLayer.LooseCoupling.Good.DAL;

    public interface IUserManager { }
    public class UserManager : IUserManager
    {
        public UserManager(IUserRepository repo, string name) { }
    }
}

namespace Fixtures.NLayer.LooseCoupling.Good.UI.CA
{
    using Fixtures.NLayer.LooseCoupling.Good.BL;

    public class ConsoleUi
    {
        public ConsoleUi(IUserManager mgr) { }
    }
}