using System.Net.Http.Headers;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Model.Services;
using Newtonsoft.Json.Linq;
using Shared.Utils;
using Model.Data;
using Model.Utils;

namespace PairServer;
using Microsoft.Extensions.DependencyInjection;
public static class Flow
{
    private static IServiceProvider? _serviceProvider;

    public static bool ExplorerRunning;

    private static readonly Dictionary<string, string> FactoryToContractMap = new()
    {
        {"0x5757371414417b8C6CAad45bAeF941aBc7d3Ab32", "0x04d8390738e5bef4b274950f93591dd8b16d21c4"}, //Quickswap
        {"0xc35DADB65012eC5796536bD9864eD8773aBc74C4", "0x9A7111FAc4C86da0b846Ea0b3205E32BDAb54BEE"} //Sushiswap Polygon
    };

    private static readonly Dictionary<string, IPairServices?> FactoryToPairServiceMap = new();
    
    private static Random rnd = new (); 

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
            var scope = _serviceProvider.CreateScope();
            FactoryToPairServiceMap.Add(factory, (IPairServices)scope.ServiceProvider.GetService(typeof(IPairServices))!);

            Task.Run(() => Start(factory));
            Console.WriteLine(factory);
        }

        return true;
    }
    
    #pragma warning disable CS4014
    public static async Task<bool> Start(string factoryAddr)
    {
        // Inject PairServices
        IPairServices pairServices = FactoryToPairServiceMap[factoryAddr]; // to avoid Singleton on DbContext so we can run concurrent DB operations.
        string contractAddr = FactoryToContractMap[factoryAddr];

        if (string.IsNullOrEmpty(contractAddr))
            return false;
        
        Console.WriteLine("\n Explorer started for factory: " + factoryAddr + "\nWith contract: " + contractAddr + "\n");
        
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

                //string uri = "http://" + Constants.IP + ":" + Constants.WebPort + "/";
                string uri = "https://polygon-rpc.com/";
                
                // HTTP Client
                HttpClient client = new HttpClient {BaseAddress = new Uri(uri)};
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                string request =  StringConverter.ToGoodABI( "0xe86d80d300000000000000000000000000000000000000000000000000000000000000" 
                                  + PolyHex.ToHex(fromIndex) + "00000000000000000000000000000000000000000000000000000000000000" 
                                  + PolyHex.ToHex(toPosition) );
                
                string gas = "0xBA43B7400"; // 800.000

                string jsonPayload = "{\n" +
                                     "\t\"jsonrpc\":\"2.0\",\n" +
                                     "\t\"method\":\"eth_call\",\n" +
                                     "\t\"params\":[\n" +
                                     "        {\n" +
                                     "\"to\": \""+ contractAddr + "\",\n" +
                                     "\"gas\": \""+ gas + "\",\n" +
                                     "\"data\": \""+request+"\"\n" +
                                     "        }, \n" +
                                     "    \"latest\"\n" +
                                     "    ],\n" +
                                     "\t\"id\":" + rnd.Next(10, 200) + "\n" +
                                     "}";
                
                var response = await client.SendAsync(
                    new HttpRequestMessage(HttpMethod.Post, "") 
                        {Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")});
                
                // Request Executed, now we threat the results
                
                JObject jsonObj = JObject.Parse(await response.Content.ReadAsStringAsync());
                
                if (!response.IsSuccessStatusCode || jsonObj.ContainsKey("error"))
                {
                    Console.WriteLine("Error on Flow Request (prob Exec reverted) \n " + "Json Payload: " + jsonPayload +
                                      "\n" + "FromIndex: " + fromIndex + " ToPos: " + toPosition + "\n" + "Contract: "
                                      + contractAddr + "\n \n" +  "Response: " + jsonObj + "\n \n");
                    break; // This factory pairs are now ready to update reserves.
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
                }

                await Flow.SavePairsToDb(fetchedPairs, factoryAddr, pairServices);
                await Task.Delay(30);
            }

        });


        return true;
    }
    #pragma warning restore CS4014


    public static async Task<bool> SavePairsToDb(IEnumerable<string> stringPairs, string factoryAddr, IPairServices pairServices)
    {
        if (stringPairs is null || !stringPairs.Any())
            return false;

        IEnumerable<Pair> readyPairs = Essentials.StringPairsToPairObject(stringPairs, factoryAddr);
        if (!readyPairs.Any())
            return false;

        bool result = await pairServices.SavePairs(readyPairs);
        
        if (result)
            Console.WriteLine(readyPairs.Count() + " Pairs saved for factory: " + factoryAddr + "\n");
        else
            Console.WriteLine(readyPairs.Count() + " (ERROR) Pairs NOT saved for factory: " + factoryAddr + "\n");
        
        return true;
    }
}