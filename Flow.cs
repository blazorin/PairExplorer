using System.Collections;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Model.Services;
using Newtonsoft.Json.Linq;
using Shared.Utils;
using Model.Data;
using Model.Utils;
using Shared.Dto;

namespace PairServer;

using Microsoft.Extensions.DependencyInjection;

public static class Flow
{
    private static IServiceProvider? _serviceProvider;

    public static bool ExplorerRunning; // Global Switch

    public static bool UpdatingReserves; // Global Switch
    public static bool GettingDecimals; // Global Switch

    private static readonly Dictionary<string, (string, string)> FactoryToContractMap = new()
    {
        {
            "0x5757371414417b8C6CAad45bAeF941aBc7d3Ab32",
            ("0xb8b3f33938f6b62e28df6a4d7060fb88e90db68f", "0xa5e0829caced8ffdd4de3c43696c57f7d7a678ff")
        }, //{Factory, Contract, Router}
        {
            "0xc35DADB65012eC5796536bD9864eD8773aBc74C4",
            ("0x869e50f28e59d4996f7042cf9ee8991b2cb96a97", "0x1b02da8cb0d097eb8d57a175b88c7d8b47997506")
        } //Sushiswap Polygon
    };

    private static readonly Dictionary<string, IPairServices?> FactoryToPairServiceMap = new();

    public static List<(string, IPairServices?)> PairServicesForReservesTuple = new();
    public static Dictionary<string, bool> FactoryReservesStatusMap = new();

    private static int CurrentWsPairServiceIndex = 0;

    private static Random rnd = new();

    public static void ConnectServiceProvider(IServiceCollection serviceCollection)
    {
        _serviceProvider ??= serviceCollection.BuildServiceProvider();
    }

    public static async Task<bool> StartupStart()
    {
        ExplorerRunning = true;
        await Task.Delay(2000); // Delay for startup proccesses.

        foreach (var (factory, _) in FactoryToContractMap)
        {
            if (FactoryToPairServiceMap.Count < FactoryToContractMap.Count)
            {
                var scope = _serviceProvider.CreateScope();

                FactoryToPairServiceMap.Add(factory,
                    (IPairServices)scope.ServiceProvider.GetService(typeof(IPairServices))!);
            }

            Task.Run(() => Start(factory));
            //Console.WriteLine(factory);
        }

        return true;
    }

    /**
     * This method needs to be started from API controller
     */
    public static async Task<bool> StartReservesTask()
    {
        UpdatingReserves = true;
        await Task.Delay(1000);

        foreach (var (factory, _) in FactoryToContractMap)
        {
            (string, IPairServices?) possiblePreviousFactory =
                PairServicesForReservesTuple.FirstOrDefault(e => e.Item1 == factory);

            if (string.IsNullOrEmpty(possiblePreviousFactory.Item1))
            {
                int reservesThreads = Constants.ReservesThreads / FactoryToContractMap.Count;

                Console.WriteLine($"Hey, no PairServices for StartReservesTask, creating {reservesThreads} for each\n");

                for (int i = 0; i < reservesThreads; i++)
                {
                    var scope = _serviceProvider.CreateScope();

                    (string, IPairServices?) tuple = (factory,
                        (IPairServices)scope.ServiceProvider.GetService(typeof(IPairServices))!);

                    PairServicesForReservesTuple.Add(tuple);

                    Console.WriteLine($"PairServicesForReservesMap for: {factory} at: {i}\n");
                    await Task.Delay(50); // Breathe air
                }
            }

            Task.Run(() => UpdateReservesHard(factory));
        }

        return true;
    }

#pragma warning disable CS4014
    private static async Task<bool> Start(string factoryAddr)
    {
        // Inject PairServices
        IPairServices?
            pairServices =
                FactoryToPairServiceMap[
                    factoryAddr]; // to avoid Singleton on DbContext so we can run concurrent DB operations.
        string contractAddr = FactoryToContractMap[factoryAddr].Item1;

        if (string.IsNullOrEmpty(contractAddr) || pairServices is null)
            return false;

        Console.WriteLine("\nExplorer has started for factory: " + factoryAddr + "\nWith contract: " + contractAddr +
                          "\n");

        // Guarantee its not running sync
        Task.Run(async () =>
        {
            while (ExplorerRunning)
            {
                // for security in case of a mess up.
                int fromIndex = (await pairServices.GetPairsCount(factoryAddr));
                int toPosition = fromIndex + 10;

                // IEnumerable<string> asci = StringConverter.ASCIIClean(StringConverter.hexToASCII("0000000000000000000000000000000000000000000000000000000000000020000000000000000000000000000000000000000000000000000000000000000a000000000000000000000000000000000000000000000000000000000000014000000000000000000000000000000000000000000000000000000000000001e00000000000000000000000000000000000000000000000000000000000000280000000000000000000000000000000000000000000000000000000000000032000000000000000000000000000000000000000000000000000000000000003c00000000000000000000000000000000000000000000000000000000000000460000000000000000000000000000000000000000000000000000000000000050000000000000000000000000000000000000000000000000000000000000005a0000000000000000000000000000000000000000000000000000000000000064000000000000000000000000000000000000000000000000000000000000006e0000000000000000000000000000000000000000000000000000000000000007f3078326366373235326537343033366431646138333164313130383964333236323936653634613732382f30783237393162636131663264653436363165643838613330633939613761393434396161383431373430786332313332643035643331633931346138376336363131633130373438616562303462353865386600000000000000000000000000000000000000000000000000000000000000007f3078316234316361646562366165653335323536346163326161333163326239383234323432616566662f30783064353030623164386538656633316532316339396431646239613634343464336164663132373030786131633039633866346635643033666363323762343536343735643533643938386539386437633500000000000000000000000000000000000000000000000000000000000000007f3078356538656530363637666537363138633436643531623833633337313535613238373362633733342f30783237393162636131663264653436363165643838613330633939613761393434396161383431373430786462336233623134376130333066303332363333663663346265626639613266623561383832623500000000000000000000000000000000000000000000000000000000000000007f3078616333313465626565353661376230663630363063326435643761666434663635353434306263632f30783465626465353462613430346265313538323632656465383031373434623932623938373863363130786233336561616438643932326231303833343436646332336636313063323536376662353138306600000000000000000000000000000000000000000000000000000000000000007f3078633063653765353539633934326264313361366233376436313638653137353366353138613335352f30786233336561616438643932326231303833343436646332336636313063323536376662353138306630786663333937343266653934323061376166323337353766633765373864316333616534613934373400000000000000000000000000000000000000000000000000000000000000007f3078313031613334353032653562353364643334363539363564663638626264326530616433333838612f30786131633039633866346635643033666363323762343536343735643533643938386539386437633530786233336561616438643932326231303833343436646332336636313063323536376662353138306600000000000000000000000000000000000000000000000000000000000000007f3078663663396165623832316137333232383463343931346233346631623039306235636338326461332f30786233336561616438643932326231303833343436646332336636313063323536376662353138306630786332313332643035643331633931346138376336363131633130373438616562303462353865386600000000000000000000000000000000000000000000000000000000000000007f3078303139626130333235663139383832313364343438623334373266613163663864303736313864372f30783064353030623164386538656633316532316339396431646239613634343464336164663132373030783833313735336464373038376361633631616235363434623330383634326363316333336463313300000000000000000000000000000000000000000000000000000000000000007f3078346234633631346239323139333937633032323936663666346532333531323539383430623363372f30783833313735336464373038376361633631616235363434623330383634326363316333336463313330786233336561616438643932326231303833343436646332336636313063323536376662353138306600000000000000000000000000000000000000000000000000000000000000007f3078346262373635663332666537636365646565333232366263396562613534363233376365386537332f30783064353030623164386538656633316532316339396431646239613634343464336164663132373030783465626465353462613430346265313538323632656465383031373434623932623938373863363100"));
                // string hexDemo = PolyHex.ToHex(20);
                //string deemo = StringConverter.Remove0x("0xaababab");

                //string uri = $"http://{Constants.IP}:{Constants.WebPort}/";
                string uri = $"https://polygon-rpc.com";

                // HTTP Client
                HttpClient client = new HttpClient { BaseAddress = new Uri(uri) };
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                string request = StringConverter.ToGoodABI(
                    $"0xe86d80d300000000000000000000000000000000000000000000000000000000000000"
                    + PolyHex.ToHex(fromIndex) + "00000000000000000000000000000000000000000000000000000000000000"
                    + PolyHex.ToHex(toPosition));

                string gas = "0xBA43B7400"; // 800.000

                string jsonPayload = "{\n" +
                                     "\t\"jsonrpc\":\"2.0\",\n" +
                                     "\t\"method\":\"eth_call\",\n" +
                                     "\t\"params\":[\n" +
                                     "        {\n" +
                                     "\"to\": \"" + contractAddr + "\",\n" +
                                     "\"gas\": \"" + gas + "\",\n" +
                                     "\"data\": \"" + request + "\"\n" +
                                     "        }, \n" +
                                     "    \"latest\"\n" +
                                     "    ],\n" +
                                     "\t\"id\":" + rnd.Next(10, 200) + "\n" +
                                     "}";

                var response = await client.SendAsync(
                    new HttpRequestMessage(HttpMethod.Post, "")
                        { Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json") });

                // Request Executed, now we threat the results

                JObject jsonObj = JObject.Parse(await response.Content.ReadAsStringAsync());

                if (!response.IsSuccessStatusCode || jsonObj.ContainsKey("error"))
                {
                    Console.WriteLine("Error on Flow Request (prob Exec reverted) \n " + "Json Payload: " +
                                      jsonPayload +
                                      "\n" + "FromIndex: " + fromIndex + " ToPos: " + toPosition + "\n" + "Contract: "
                                      + contractAddr + "\n \n" + "Response: " + jsonObj + "\n \n");
                }

                string abiResponse = StringConverter.Remove0x(jsonObj["result"]?.ToString());
                if (string.IsNullOrEmpty(abiResponse) || abiResponse.Length < 10)
                {
                    Console.WriteLine("Error on ABI decode: " + abiResponse);
                    break;
                }

                IEnumerable<string> fetchedPairs = StringConverter.ASCIIClean(StringConverter.hexToASCII(abiResponse));

                if (!fetchedPairs.Any() || fetchedPairs.Count() != 10)
                {
                    Console.WriteLine("Error cleaning ASCII, fetchedPairs.Count: " + fetchedPairs.Count() + "\n");
                    break;
                }

                await Flow.SavePairsToDb(fetchedPairs, factoryAddr, pairServices, fromIndex, toPosition);
                await Task.Delay(30);
            }
        });

        Console.WriteLine("\nAll Explorers launched.\n");

        return true;
    }

    private static async Task<bool> UpdateReservesHard(string factoryAddr)
    {
        await Task.Delay(5000); // 5S delay between each.

        // Inject PairServices
        IPairServices? firstPairServices =
            PairServicesForReservesTuple.FirstOrDefault(e => e.Item1 == factoryAddr)
                .Item2; // first is used to fetch all Pairs for this factory address
        string contractAddr = FactoryToContractMap[factoryAddr].Item1;

        if (string.IsNullOrEmpty(contractAddr) || firstPairServices is null)
            return false;

        string[]? everyPairAddrForFactory = await firstPairServices.GetAllPairs(factoryAddr);
        if (everyPairAddrForFactory is null)
        {
            Console.WriteLine($"Hm? everyPairForFactory was empty for {factoryAddr} ,exiting this proccess...\n");
            return false;
        }


        Console.WriteLine("\nUpdateReservesHard has started for factory: " + factoryAddr + "\nAmount: " +
                          everyPairAddrForFactory.Length + "\n");
        FactoryReservesStatusMap.Add(factoryAddr, true);

        await Task.Delay(2000);

        if (Constants.ReservesWSMode)
        {
            Console.WriteLine("WS mode enabled \n");

            Task.Run(WebSocketHandler.Start);

            return true;
        }

        // Hard mode (ReservesWSMode is false)
        int currentPairAddrIndex = 0;

        foreach ((string factoryInside, IPairServices? pairServices) in PairServicesForReservesTuple)
        {
            if (factoryInside != factoryAddr) // (not for this factory)
                continue;

            // Guarantee its not running sync
            Task.Run(async () =>
            {
                while (UpdatingReserves && FactoryReservesStatusMap[factoryAddr])
                {
                    if (currentPairAddrIndex >= everyPairAddrForFactory.Length - 1)
                        currentPairAddrIndex = 0; // Start over!

                    string
                        pairAddr = everyPairAddrForFactory[
                            currentPairAddrIndex++]; // Best way to avoid using incorrect index bc of this amount of concurrency.

                    //string uri = $"http://{Constants.IP}:{Constants.WebPort}/";
                    string uri = $"https://polygon-rpc.com";

                    // HTTP Client
                    HttpClient client = new HttpClient { BaseAddress = new Uri(uri) };
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                    string request = $"0x2923a16d000000000000000000000000{StringConverter.Remove0x(pairAddr)}";

                    string gas = "0xBA43B7400"; // 800.000

                    string jsonPayload = "{\n" +
                                         "\t\"jsonrpc\":\"2.0\",\n" +
                                         "\t\"method\":\"eth_call\",\n" +
                                         "\t\"params\":[\n" +
                                         "        {\n" +
                                         "\"to\": \"" + contractAddr + "\",\n" +
                                         "\"gas\": \"" + gas + "\",\n" +
                                         "\"data\": \"" + request + "\"\n" +
                                         "        }, \n" +
                                         "    \"latest\"\n" +
                                         "    ],\n" +
                                         "\t\"id\":" + rnd.Next(10, 600) + "\n" +
                                         "}";

                    var response = await client.SendAsync(
                        new HttpRequestMessage(HttpMethod.Post, "")
                            { Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json") });

                    // Request Executed, now we threat the results

                    JObject jsonObj = JObject.Parse(await response.Content.ReadAsStringAsync());

                    if (!response.IsSuccessStatusCode || jsonObj.ContainsKey("error"))
                    {
                        Console.WriteLine("Error on Flow Request (prob Exec reverted) \n " + "Json Payload: " +
                                          jsonPayload +
                                          "\n" + "PairAddr: " + pairAddr + "\n" + "Contract: "
                                          + contractAddr + "\n \n" + "Response: " + jsonObj + "\n \n");
                        break; // This factory pairs are now ready to update reserves.
                    }

                    string abiResponse = StringConverter.Remove0x(jsonObj["result"]?.ToString());
                    if (string.IsNullOrEmpty(abiResponse) || abiResponse.Length < 10)
                    {
                        Console.WriteLine("Error on ABI decode: " + abiResponse);
                        break;
                    }

                    List<string> parsedReserves = ParseReservesABI(abiResponse);

                    if (!parsedReserves.Any())
                    {
                        Console.WriteLine("Error cleaning ASCII, parsedReserves.Length: " + parsedReserves.Count() +
                                          "\n");
                        continue;
                    }

                    bool result = await pairServices?.UpdatePairReserves(pairAddr, parsedReserves);
                    if (!result)
                    {
                        Console.WriteLine("HEY! Something went wrong on UpdatePairReserves");
                        continue;
                    }

                    await Task.Delay(50);

                    Console.WriteLine(
                        $"Updated reserves for: {pairAddr} , T0: {parsedReserves[0]} , T1: {parsedReserves[1]} , currentPairAddrIndex: {currentPairAddrIndex}\n");
                }
            });
        }

        Console.WriteLine("\nAll Reserves Tasks launched.\n");

        return true;
    }

    public static Task DoReservesWsLogic(JObject txObject)
    {
        if (!UpdatingReserves)
            return Task.FromResult(false);

        Task.Run(async () =>
        {
            if (!PairServicesForReservesTuple.Any())
            {
                Console.WriteLine("PairServicesForReservesTuple is empty\n");
                return;
            }

            // Pair and Router addresses

            string? pairAddr = txObject["params"]?["result"]?["address"]?.ToString().ToLower();
            if (string.IsNullOrEmpty(pairAddr) || pairAddr.Length < 5)
            {
                Console.WriteLine("pairAddr was not valuable\n");
                return;
            }


            string? routerAddr = txObject["params"]?["result"]?["topics"]?[1]?.ToString().ToLower();
            if (string.IsNullOrEmpty(routerAddr) || routerAddr.Length < 5)
            {
                Console.WriteLine("routerAddr was not valuable\n");
                return;
            }

            routerAddr = StringConverter.CleanWsAddress(routerAddr);


            // Assign PairService

            if (CurrentWsPairServiceIndex >= PairServicesForReservesTuple.Count - 1)
                CurrentWsPairServiceIndex = 0; // back to zero

            IPairServices? pairServices = PairServicesForReservesTuple[CurrentWsPairServiceIndex++].Item2;

            // Find possible Mapped Router

            KeyValuePair<string, (string, string)> kvp = FactoryToContractMap.FirstOrDefault(e =>
                string.Equals(e.Value.Item2, routerAddr, StringComparison.CurrentCultureIgnoreCase));


            if (kvp.Equals(default(KeyValuePair<string, (string, string)>)))
            {
                Console.WriteLine($"\nkvp.Key was not found with routerAddr: {routerAddr}\n" +
                                  $"Attempting to fetch on known routers.\n");

                bool knownRouterSuccesss = false;

                foreach (var unused in FactoryToContractMap)
                {
                    PairDto? possiblePair = await pairServices.GetPairDataFromAddr(pairAddr);

                    if (possiblePair is null)
                        continue;

                    kvp = FactoryToContractMap.FirstOrDefault(e =>
                        string.Equals(e.Key, possiblePair.RouterFactoryAddr,
                            StringComparison.CurrentCultureIgnoreCase));

                    if (kvp.Equals(default(KeyValuePair<string, (string, string)>)))
                        return;


                    // Successfully recovered pair
                    Console.WriteLine($"kvp.Key was recovered!! Found on the known routerAddr: {kvp.Value.Item2}\n");
                    knownRouterSuccesss = true;

                    break;
                }

                if (!knownRouterSuccesss)
                    return;
            }

            if (pairServices is null)
            {
                Console.WriteLine("pairServices on WebSocket was null\n");
                return;
            }

            // Find contract addr
            string contractAddr = kvp.Value.Item1;

            //string uri = $"http://{Constants.IP}:{Constants.WebPort}/";
            string uri = $"https://polygon-rpc.com";

            // HTTP Client
            HttpClient client = new HttpClient { BaseAddress = new Uri(uri) };
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


            string request = $"0x2923a16d000000000000000000000000{StringConverter.Remove0x(pairAddr)}";

            string gas = "0xBA43B7400"; // 800.000

            string jsonPayload = "{\n" +
                                 "\t\"jsonrpc\":\"2.0\",\n" +
                                 "\t\"method\":\"eth_call\",\n" +
                                 "\t\"params\":[\n" +
                                 "        {\n" +
                                 "\"to\": \"" + contractAddr + "\",\n" +
                                 "\"gas\": \"" + gas + "\",\n" +
                                 "\"data\": \"" + request + "\"\n" +
                                 "        }, \n" +
                                 "    \"latest\"\n" +
                                 "    ],\n" +
                                 "\t\"id\":" + rnd.Next(10, 600) + "\n" +
                                 "}";

            var response = await client.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "")
                    { Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json") });

            // Request Executed, now we threat the results

            JObject jsonObj = JObject.Parse(await response.Content.ReadAsStringAsync());

            if (!response.IsSuccessStatusCode || jsonObj.ContainsKey("error"))
            {
                Console.WriteLine("Error on Flow Request (prob Exec reverted) \n " + "Json Payload: " + jsonPayload +
                                  "\n" + "PairAddr: " + pairAddr + "\n" + "Contract: "
                                  + contractAddr + "\n \n" + "Response: " + jsonObj + "\n \n");
                return; // This factory pairs are now ready to update reserves.
            }

            string abiResponse = StringConverter.Remove0x(jsonObj["result"]?.ToString());
            if (string.IsNullOrEmpty(abiResponse) || abiResponse.Length < 10)
            {
                Console.WriteLine("Error on ABI decode: " + abiResponse);
                return;
            }

            List<string> parsedReserves = ParseReservesABI(abiResponse);

            if (!parsedReserves.Any())
            {
                Console.WriteLine("Error cleaning ASCII, parsedReserves.Length: " + parsedReserves.Count() + "\n");
                return;
            }

            bool result = await pairServices.UpdatePairReserves(pairAddr, parsedReserves);
            if (!result)
            {
                Console.WriteLine("HEY! Something went wrong on UpdatePairReserves");
                return;
            }

            Console.WriteLine(
                $"Updated WS reserves for: {pairAddr} , T0: {parsedReserves[0]} , T1: {parsedReserves[1]} , currentWsPairAddrIndex: {CurrentWsPairServiceIndex}\n");
        });

        return Task.FromResult(true);
    }

    public static Task JustGetDecimals()
    {
        if (!GettingDecimals)
            return Task.FromResult(false);

        foreach (var kvp in FactoryToContractMap)
        {
            Task.Run(async () =>
            {
                IPairServices? pairServices = FactoryToPairServiceMap[kvp.Key];
                if (pairServices is null)
                    return;

                string[]? allPairs = await pairServices.GetAllPairs(kvp.Key);
                //string[]? allPairs = { "0x59153f27eefe07e5ece4f9304ebba1da6f53ca88" };

                if (allPairs is null || allPairs.Length == 0)
                {
                    Console.WriteLine("\nallPairs was empty, null or lenght equals to zero.\n\n");
                    return;
                }

                Console.WriteLine(
                    $"\n \nStarting to fetch {allPairs.Length} pairs for its decimals. Factory: {kvp.Key}\n \n");

                int count = 0;
                foreach (string pairAddr in allPairs)
                {
                    if (!GettingDecimals)
                        break;

                    //string uri = $"http://{Constants.IP}:{Constants.WebPort}/";
                    string uri = $"https://polygon-rpc.com";

                    // HTTP Client
                    HttpClient client = new HttpClient { BaseAddress = new Uri(uri) };
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                    string request = $"0xe3f28bf9000000000000000000000000{StringConverter.Remove0x(pairAddr)}";

                    string gas = "0xBA43B7400"; // 800.000

                    string jsonPayload = "{\n" +
                                         "\t\"jsonrpc\":\"2.0\",\n" +
                                         "\t\"method\":\"eth_call\",\n" +
                                         "\t\"params\":[\n" +
                                         "        {\n" +
                                         "\"to\": \"" + kvp.Value.Item1 + "\",\n" +
                                         "\"gas\": \"" + gas + "\",\n" +
                                         "\"data\": \"" + request + "\"\n" +
                                         "        }, \n" +
                                         "    \"latest\"\n" +
                                         "    ],\n" +
                                         "\t\"id\":" + rnd.Next(600, 1200) + "\n" +
                                         "}";

                    var response = await client.SendAsync(
                        new HttpRequestMessage(HttpMethod.Post, "")
                            { Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json") });

                    // Request Executed, now we threat the results

                    JObject jsonObj = JObject.Parse(await response.Content.ReadAsStringAsync());

                    if (!response.IsSuccessStatusCode || jsonObj.ContainsKey("error"))
                    {
                        Console.WriteLine("Error on Flow Request (prob Exec reverted) \n " + "Json Payload: " +
                                          jsonPayload +
                                          "\n" + "PairAddr: " + pairAddr + "\n" + "Contract: "
                                          + kvp.Value.Item1 + "\n \n" + "Response: " + jsonObj + "\n \n");
                        continue; // skip ownable (poopy erc20 token)
                    }

                    string abiResponse = StringConverter.Remove0x(jsonObj["result"]?.ToString());
                    if (string.IsNullOrEmpty(abiResponse) || abiResponse.Length < 10)
                    {
                        Console.WriteLine("Error on ABI decode: " + abiResponse);
                        return;
                    }

                    TempDecimals? decimals = ParseDecimalsABI(abiResponse);
                    if (decimals is null)
                    {
                        Console.WriteLine($"\nParseDecimalsABI error\n ABI: {abiResponse}\n");
                        continue;
                    }

                    bool result = await pairServices.UpdatePairDecimals(pairAddr, decimals);
                    if (!result)
                    {
                        Console.WriteLine("HEY! Something went wrong on UpdatePairReserves");
                        return;
                    }

                    count++;
                    Console.WriteLine($"Updated Decimals for: {pairAddr}  => {count}");
                }
            });
        }

        return Task.FromResult(true);
    }

#pragma warning restore CS4014

    private static async Task<bool> SavePairsToDb(IEnumerable<string> stringPairs, string factoryAddr,
        IPairServices pairServices, int fromPos, int toPos)
    {
        if (stringPairs is null || !stringPairs.Any())
            return false;

        IEnumerable<Pair> readyPairs = Essentials.StringPairsToPairObject(stringPairs, factoryAddr);
        if (!readyPairs.Any())
            return false;

        bool result = await pairServices.SavePairs(readyPairs);

        if (result)
            Console.WriteLine(readyPairs.Count() + " Pairs saved for factory: " + factoryAddr +
                              $" => {fromPos}/{toPos}\n");
        else
            Console.WriteLine(readyPairs.Count() + " (ERROR) Pairs NOT saved for factory: " + factoryAddr + "\n");

        return true;
    }

    private static List<string> ParseReservesABI(string abi)
    {
        List<string> splittedElems = StringConverter.Split(abi, 64);

        if (!splittedElems.Any() || splittedElems.Count != 2)
            return new();


        splittedElems[0] = PolyHex.FromHex(splittedElems[0]); // Reserve0
        splittedElems[1] = PolyHex.FromHex(splittedElems[1]); // Reserve1

        return splittedElems;
    }

    private static TempDecimals? ParseDecimalsABI(string abi)
    {
        List<string> splittedElems = StringConverter.Split(abi, 64);

        if (!splittedElems.Any() || splittedElems.Count != 3)
            return null;

        TempDecimals decimals = new()
        {
            Token0Decimals = int.Parse(PolyHex.FromHex(splittedElems[0])),
            Token1Decimals = int.Parse(PolyHex.FromHex(splittedElems[1])),
            PairDecimals = int.Parse(PolyHex.FromHex(splittedElems[2]))
        };

        return decimals;
    }
}