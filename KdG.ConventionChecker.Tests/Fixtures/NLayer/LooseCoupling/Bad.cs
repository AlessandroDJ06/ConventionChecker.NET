namespace Fixtures.NLayer.LooseCoupling.Bad.DAL
{
    public class UserRepository { }
}

namespace Fixtures.NLayer.LooseCoupling.Bad.BL
{
    using Fixtures.NLayer.LooseCoupling.Bad.DAL;

    public class UserManager
    {
        public UserManager(UserRepository repo) { }
    }
}

namespace Fixtures.NLayer.LooseCoupling.Bad.UI.CA
{
    using Fixtures.NLayer.LooseCoupling.Bad.BL;

    public class ConsoleUi
    {
        public ConsoleUi(UserManager mgr) { }
    }
}