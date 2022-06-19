using System.Net.Http.Headers;
using System.Text;
using Model.Data;
using Shared.Dto;
using Microsoft.Extensions.DependencyInjection;

namespace PairServer;

public class HeartbeatHandler
{
    public static bool ThreadRunning;

    public const string WebhookURL =
        "https://discord.com/api/webhooks/986757203618852964/vvyAeKfSkXeX9S77KgabTrVa6D7DEyZiItO6bWELauzassBaZnhhUJFh9VfzEiwRIS-7";

    /*
    public const string ReconnectedMessage =
        "Hey, Pedrito tiene noticias @everyone.\n\nReporta: Server (USA) \nID: 001\n\n**Estado:** Heartbeat recibido después de > 15 segundos.\n\nCualquier duda a la agencia tributaria, gracias.";
    */

    public static string ReconnectedMessageBuilder(Server server)
        =>
            $"Hey, Pedrito tiene noticias @everyone.\n\nReporta: {server.Location} \nID: {server.ServerID}\n\n**Estado:** Heartbeat recibido, servidor online.\n\nCualquier duda, como siempre, a la agencia tributaria, gracias.";

    public static string DroppedMessageBuilder(Server server)
        =>
            $"Hey, Pedrito tiene noticias @everyone.\n\nReporta: {server.Location} \nID: {server.ServerID}\n\n**Estado:** Heartbeat **PERDIDO** después de > 15 segundos.\n\nAvisen a Tania Palumbo.";

    public static IReadOnlyList<Server> ServerList = new List<Server>
    {
        new()
        {
            ServerID = "0000000000000000000000000000000000000000000000000000000000000006",
            LastHeartbeat = DateTime.Now,
            Location = "(AWS) Corea-Seul",
            NotifiedStatus = true // avoid startup spam
        },
        new()
        {
            ServerID = "0000000000000000000000000000000000000000000000000000000000000005",
            LastHeartbeat = DateTime.Now,
            Location = "(AWS) Stockholm",
            NotifiedStatus = true // avoid startup spam
        },
        new()
        {
            ServerID = "0000000000000000000000000000000000000000000000000000000000000004",
            LastHeartbeat = DateTime.Now,
            Location = "(AWS) London",
            NotifiedStatus = true // avoid startup spam
        },
        new()
        {
            ServerID = "0000000000000000000000000000000000000000000000000000000000000003",
            LastHeartbeat = DateTime.Now,
            Location = "(AWS) North California",
            NotifiedStatus = true // avoid startup spam
        },
        new()
        {
            ServerID = "0000000000000000000000000000000000000000000000000000000000000002",
            LastHeartbeat = DateTime.Now,
            Location = "(AWS) Ashbourg-Virginia",
            NotifiedStatus = true // avoid startup spam
        },
        new()
        {
            ServerID = "0000000000000000000000000000000000000000000000000000000000000001",
            LastHeartbeat = DateTime.Now,
            Location = "(Sim-Networks) Frankfurt am Main, Germany",
            NotifiedStatus = true // avoid startup spam
        }
    };

    public static async Task HeartStatusThread()
    {
        if (ThreadRunning)
        {
            Console.WriteLine("Heartbeat thread alreadyry running exiting...");
            return;
        }

        await Task.Delay(1500); // Delay this a bit before starting it.

        ThreadRunning = true;
        Console.WriteLine("Info: Heartbeat thread is now running.");

        while (ThreadRunning)
        {
            foreach (Server server in ServerList)
            {
                if (server.NotifiedStatus)
                    continue;

                DateTime datetime_copy = server.LastHeartbeat;

                if (server.Online)
                {
                    if (datetime_copy.AddSeconds(15) <
                        DateTime.Now) // Add returns new Datetime instance, no worries.
                    {
                        Console.WriteLine("Lost connection to Server: " + server.Location + "    (" + server.ServerID +
                                          ")");

                        server.Online = false;
                        server.NotifiedStatus = true;

                        try
                        {
                            await SendHook(HookBuilder(server));
                        }
                        catch (Exception _ex)
                        {
                            Console.WriteLine("Sendhook request has returned an exception: " + _ex.Message);
                        }
                    }
                }
                else
                {
                    if (datetime_copy.AddSeconds(15) >
                        DateTime.Now)
                    {
                        Console.WriteLine("Successfully received heartbeat from Server: " + server.Location + "    (" +
                                          server.ServerID +
                                          ")");

                        server.Online = true;
                        server.NotifiedStatus = false; // from first time, disconnection is being listened.

                        try
                        {
                            await SendHook(HookBuilder(server));
                        }
                        catch (Exception _ex)
                        {
                            Console.WriteLine("Sendhook request has returned an exception: " + _ex.Message);
                        }
                    }
                }
            }

            await Task.Delay(2000);
        }
    }

    private static async Task SendHook(DiscordHook hook)
    {
        HttpClient client = new HttpClient { BaseAddress = new Uri(WebhookURL) };
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        string jsonPayload = System.Text.Json.JsonSerializer.Serialize(hook);

        var response = await client.SendAsync(
            new HttpRequestMessage(HttpMethod.Post, "")
                { Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json") });

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("SendHook response was not successful");
        }
    }

    private static DiscordHook HookBuilder(Server server)
    {
        DiscordHook hook = new();
        hook.content = server.Online ? ReconnectedMessageBuilder(server) : DroppedMessageBuilder(server);

        return hook;
    }
}