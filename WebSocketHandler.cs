using System;
using System.Threading;
using Websocket.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PairServer;

public static class WebSocketHandler
{
    public static bool FirstMessage;
    public static bool InstanceRunning;

    public static void Start()
    {
        if (!InstanceRunning)
            InstanceRunning = true;
        else
            return;


        Console.CursorVisible = false;

        try
        {
            var exitEvent = new ManualResetEvent(false);
            var url = new Uri($"ws://{Constants.IP}:{Constants.SocketPort}/");


            using (var client = new WebsocketClient(url))
            {
                client.ReconnectTimeout = TimeSpan.FromSeconds(15);

                client.ReconnectionHappened.Subscribe(info =>
                {
                    Console.WriteLine("Reconnection happened, type: " + info.Type);
                    Console.WriteLine("Fixing it!");
                    
                    client.Start();

                    if (!FirstMessage)
                    {
                        string data =
                            "{\"id\": 1, \"method\": \"eth_subscribe\", \"params\": [\"logs\", {}]}"; // Register to logs
                        client.Send(data);
                    }

                    exitEvent.WaitOne();
                });


                client.MessageReceived.Subscribe(msg =>
                {
                    if (!FirstMessage)
                    {
                        Console.WriteLine("(WS) 1.0 Connected successfully: " + msg);
                        FirstMessage = true;

                        return;
                    }


                    string data = msg.Text;
                    JObject txObject = JObject.Parse(data);

                    if (!txObject.HasValues)
                    {
                        Console.WriteLine("Untrusted txObject \n \n RAW: " + (txObject?.ToString() ?? "Empty"));
                        return;
                    }

                    string posibleTopic;

                    try
                    {
                        posibleTopic = txObject["params"]?["result"]?["topics"]?[0]?.ToString() ?? "";
                    }
                    catch (Exception _)
                    {
                        Console.WriteLine("Untrusted txObject (2) \n \n RAW: " + (txObject?.ToString() ?? "Empty"));
                        return;
                    }

                    if (string.IsNullOrEmpty(posibleTopic))
                    {
                        Console.WriteLine("TOPICS[0] was empty for txObject: \n \n RAW: " + txObject);
                        return;
                    }

                    //Console.WriteLine("[DEBUG]: Received topic " + txObject["topics"]?[0]);

                    if (String.Equals(posibleTopic, Constants.SwapSignatureFilter,
                            StringComparison.CurrentCultureIgnoreCase))

                        Flow.DoReservesWsLogic(txObject);
                });


                client.Start();

                if (!FirstMessage)
                {
                    string data =
                        "{\"id\": 1, \"method\": \"eth_subscribe\", \"params\": [\"logs\", {}]}"; // Register to logs
                    client.Send(data);
                }

                exitEvent.WaitOne();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex);
        }
    }
}