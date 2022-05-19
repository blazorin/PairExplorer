using System;
using System.Threading;
using Websocket.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PairServer;

public static class WebSocketHandler
{
    public static bool FirstMessage;
    public static void Start()
    {
        Console.CursorVisible = false;
        
        try
        {
            var exitEvent = new ManualResetEvent(false);
            var url = new Uri($"ws://{Constants.IP}:{Constants.SocketPort}/");
            
            

            using (var client = new WebsocketClient(url))
            {
                client.ReconnectTimeout = TimeSpan.FromSeconds(30);


                client.ReconnectionHappened.Subscribe(info =>
                {
                    Console.WriteLine("Reconnection happened, type: " + info.Type);
                });


                client.MessageReceived.Subscribe(msg =>
                {

                    if (!FirstMessage)
                    {
                        Console.WriteLine("(WS) 1.0 Connected successfully: " + msg);
                        FirstMessage = true;
                    }

                    
                    string data = msg.Text;
                    JObject txObject = JObject.Parse(data);

                    Flow.DoReservesWsLogic(txObject);
                });


                client.Start();
                
                exitEvent.WaitOne();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex);
        }
    }
}