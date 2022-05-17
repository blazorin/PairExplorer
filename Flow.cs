using Model.Services;

namespace PairServer;
using Microsoft.Extensions.DependencyInjection;
public static class Flow
{
    private static IServiceProvider? _serviceProvider;

    private static IPairServices? _pairServices;

    public static bool ExplorerRunning = true;

    public static Dictionary<string, string> FactoryToContractMap = new()
    {
        {"0x5757371414417b8C6CAad45bAeF941aBc7d3Ab32", "0x04d8390738e5bef4b274950f93591dd8b16d21c4"}, //Quickswap
        {"0xc35DADB65012eC5796536bD9864eD8773aBc74C4", "0x9A7111FAc4C86da0b846Ea0b3205E32BDAb54BEE"} //Sushiswap Polygon
    };

    public static void ConnectServiceProvider(IServiceCollection serviceCollection)
    {
        _serviceProvider ??= serviceCollection.BuildServiceProvider();
    }

    public static Task StartupStart()
    {
        foreach (var (factory, _) in FactoryToContractMap)
        {
            Task.Run(() => Start(factory));
        }

        return Task.FromResult(true);
    }
    
    #pragma warning disable CS4014
    public static async Task<bool> Start(string factoryAddr)
    {
        // Inject PairServices
        _pairServices ??= (IPairServices)_serviceProvider.GetService(typeof(IPairServices));
        string contractAddr = FactoryToContractMap[factoryAddr];

        if (string.IsNullOrEmpty(contractAddr))
            return false;

        // Guarantee its not running sync
        Task.Run(async () =>
        {
            while (ExplorerRunning)
            {
                HttpClient client = new HttpClient();
                

                await Task.Delay(300);
            }

        });


        return true;
    }
    #pragma warning restore CS4014
    
}