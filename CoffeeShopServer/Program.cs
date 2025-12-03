using System;
using System.Net.Sockets;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace CoffeeShopServer
{
    internal class Program
    {
        static bool awaitingOrder = false; 
        static string lastOrdered = "";   
        static Dictionary<string, (string emoji, int price)> menu = new Dictionary<string, (string, int)>()
        {
            {"matcha latte", ("🍵", 1300)},
            {"strawberry iced coffee", ("🍵", 1200)},
            {"spanish latte", ("🥛", 1250)},
            {"caramel cold brew", ("🍮", 1150)},
            {"cappuccino", ("☕", 1100)}
        };
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            TcpListener server = new TcpListener(System.Net.IPAddress.Any, 8888);
            server.Start();

            Console.WriteLine("☕ Melbrew Coffee Shop Server Started...");
            Console.WriteLine("Waiting for customer...");

            Socket clientSocket = server.AcceptSocket();

            if (clientSocket.Connected)
            {
                NetworkStream stream = new NetworkStream(clientSocket);
                StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };
                StreamReader reader = new StreamReader(stream);
                writer.WriteLine("Server >> Welcome to Melbrew Coffee Shop! How can I help you today?");

                try
                {
                    bool ordering = true;
                    while (ordering)
                    {
                        string clientMessage = reader.ReadLine();
                        if (clientMessage != null)
                        {
                            Console.WriteLine("Client >> " + clientMessage);

                            string response = CoffeeBotResponse(clientMessage, out ordering);
                            writer.WriteLine("Server >> " + response);
                        }
                        else
                        {
                            Console.WriteLine("Client disconnected.");
                            break;
                        }
                    }
                }
                catch (IOException ex)
                {
                    Console.WriteLine("Error: Client disconnected unexpectedly. " + ex.Message);
                }
                finally
                {
                    writer.Close();
                    reader.Close();
                    stream.Close();
                    clientSocket.Close();
                }
            }

            server.Stop();
        }
        static string CoffeeBotResponse(string message, out bool ordering)
        {
            ordering = true;
            message = message.ToLower().Trim();
            if (message.Contains("coffee") || message.Contains("i want") || message.Contains("i need"))
            {
                awaitingOrder = true;

                string menuList = "Today's menu:\n";
                foreach (var item in menu)
                {
                    string name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(item.Key);
                    menuList += $"- {item.Value.emoji} {name}: {item.Value.price} PKR\n";
                }
                menuList += "Which one would you like?";
                return menuList;
            }
            if (awaitingOrder && menu.ContainsKey(message))
            {
                awaitingOrder = false;
                lastOrdered = message;

                var (emoji, price) = menu[message];
                string name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(message);
                ordering = false;
                return $"{emoji} Your order of {name} has been placed. Thank you for visiting Melbrew Coffee Shop! Have a great day! ☕";
            }
            return "Sorry, I didn't understand. Can you repeat or type 'menu' to see the drinks?";
        }
    }
}
