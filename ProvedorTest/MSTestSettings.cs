[assembly: DoNotParallelize]

namespace ProvedorTest
{
    [TestClass]
    public class MSTestSettings
    {
        [AssemblyInitialize]
        public static void Inicializar(TestContext context)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
    }
}
