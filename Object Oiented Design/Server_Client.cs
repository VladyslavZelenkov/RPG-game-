using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Object_Oiented_Design
{
    public class Server
    {
        public TcpListener listener;
        public List<TcpClient> clients = new List<TcpClient>();
        public Dictionary<int, NetworkStream> streams = new();
        public Game_2 game;

        public Server(int port = 5555)
        {
            game = new Game_2();
            game.Initialize();

            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            Task.Run(AcceptClientsAsync);
        }


        private async Task AcceptClientsAsync()
        {
            int clientId = 0;
            while (true)
            {
                TcpClient tcpClient = await listener.AcceptTcpClientAsync();
                clients.Add(tcpClient);

                NetworkStream stream = tcpClient.GetStream();
                streams[clientId] = stream;

                int Id = clientId;
                Player player = game.AddPlayer();
                GameViewDTO dto = game.ToDTO(Id);
                dto.ClientId = clientId;

                string dtoJson = JsonSerializer.Serialize(dto);
                byte[] dtoData = Encoding.UTF8.GetBytes(dtoJson);
                await stream.WriteAsync(dtoData, 0, dtoData.Length);

                Task.Run(() => Receive(Id, stream));
                clientId++;
            }
        }
        public async Task Receive(int clientId, NetworkStream stream)
        {
            var buffer = new byte[4096];
            while (true)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0) break;

                var json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                var input = JsonSerializer.Deserialize<KeyInputMessage>(json);

                if (input != null)
                {
                    ProcessInput(input);
                    game.UpdateEnemies();
                    await Broadcast();
                }
                    
            }
        }
        public void ProcessInput(KeyInputMessage input)
        {
            game.ApplyPlayerAction(input);  
        }

        public async Task Broadcast()
        {


            foreach (var kvp in streams)
            {
                int clientId = kvp.Key;
                NetworkStream stream = kvp.Value;

                try
                {
                    GameViewDTO? dto = game.ToDTO(clientId);
                    dto.ClientId = clientId;
                    string json = JsonSerializer.Serialize(dto);
                    byte[] data = Encoding.UTF8.GetBytes(json);

                    await stream.WriteAsync(data, 0, data.Length);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SERVER] Failed to send to client {clientId}: {ex.Message}");
                }
            }

        }

    }


    public class Client
    {
        public TcpClient client;
        public NetworkStream stream;
        public GameViewDTO game_stats;

        public int id;
        public Client(string serverIp, int port, int id)
        {
            client = new TcpClient();
            client.Connect(serverIp, port);
            stream = client.GetStream();
            this.id = id;
            Receive();
            Obtain_action();
            
        }

        public async void Receive()
        {
            var buffer = new byte[4096];
            while (true)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0) break;

                var json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                game_stats = JsonSerializer.Deserialize<GameViewDTO>(json);
                this.id = game_stats.ClientId;
                if (game_stats != null)
                {
 
                    Console.Clear();
                    ConsoleView.Instance.RenderMap(game_stats.Map);
                    ConsoleView.Instance.RenderStats(game_stats.PlayerStats);
                    ConsoleView.Instance.RenderInventory(game_stats.InventoryItems);
                    ConsoleView.Instance.RenderEquippedItems(game_stats.EquippedItems);
                    ConsoleView.Instance.RenderActiveEffects(game_stats.ActiveEffects);
                    ConsoleView.Instance.RenderInstructions(game_stats.Instructions);
                }
            }
        }

        public void Obtain_action()
        {
            InputHandlerChain inputChain = new InputHandlerChain();
            while (true)
            {
                var key = Console.ReadKey(true).Key;
              
                KeyInputMessage? message = inputChain.HandleInput(key, id, game_stats);

                if (message != null)
                {
                    string json = JsonSerializer.Serialize(message);
                    byte[] data = Encoding.UTF8.GetBytes(json);
                    stream.Write(data, 0, data.Length);
                }
            }
        }

    }

    public static class InventorySelector
    {
        public static int? Select(List<string> options, string prompt = "Inventory:")
        {
            if (options.Count == 0)
            {
                return null;
            }

            int index = 0;
            int menuX = 42;
            int menuY = 2;

            while (true)
            {
                ConsoleView.Instance.WriteLine(menuX, menuY, prompt);

                for (int i = 0; i < options.Count; i++)
                {
                    string line = (i == index ? "> " : "  ") + options[i];
                    ConsoleView.Instance.WriteLine(menuX, menuY + i + 1, line);
                }

                ConsoleKey key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.DownArrow:
                        index = (index + 1) % options.Count;
                        break;
                    case ConsoleKey.UpArrow:
                        index = (index - 1 + options.Count) % options.Count;
                        break;
                    case ConsoleKey.Enter:
                        return index;
                    case ConsoleKey.Escape:
                        return null;
                }
            }
        }
    }

}
