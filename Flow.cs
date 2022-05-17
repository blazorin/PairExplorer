using Model.Services;

namespace PairServer;
using Microsoft.Extensions.DependencyInjection;
public static class Flow
{
    private static IServiceProvider? _serviceProvider;

    private static IPairServices? _pairServices;

    public static bool ExplorerRunning = true;

    public static void ConnectServiceProvider(IServiceCollection serviceCollection)
    {
        _serviceProvider ??= serviceCollection.BuildServiceProvider();
    }
    
    public static async Task Start()
    {
        // Inject PairServices
        _pairServices ??= (IPairServices)_serviceProvider.GetService(typeof(IPairServices));
        
        
    }
}