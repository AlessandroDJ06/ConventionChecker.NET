// ReSharper disable All
#pragma warning disable CS0169, CS0414, IDE0051

namespace KdG.ConventionChecker.Tests.Fixtures.Fundamentals.CSharpNaming.Bad
{
    public class badType { }

    public class BadMembers
    {
        private string BadField = "";
        public string badProperty { get; set; } = "";

        private void doStuff() { }

        public void Save(string UserName) { }
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.Fundamentals.CSharpNaming.Good
{
    public class GoodMembers
    {
        private const string DefaultName = "default";
        private readonly string _manager;
        private string name = "";

        public GoodMembers(string initialName)
        {
            _manager = initialName;
        }

        public string Name { get; set; } = "";

        public void Save(string userName)
        {
            Func<int, int> nonCapturing = x => x + 1;
            Func<int, int> capturing = x => x + userName.Length;
            name = DefaultName + _manager + nonCapturing(1) + capturing(1);
        }

        private static void Helper() { }
    }

    public interface IGoodContract
    {
        void Execute(string commandName);
    }

    public enum GoodEnum { First, Second }
}