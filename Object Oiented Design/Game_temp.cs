using System;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime;
using System.Text;
using System.Timers;

namespace Object_Oiented_Design
{
    public class Game_2
    {
        public const int height = 20;
        public const int width = 40;
        public List<Player> players = new List<Player>();
        public char[,] map = new char[height, width];

        public List<IItem> items = new List<IItem>();
        public List<Enemy> enemies = new List<Enemy>();
        public List<Potion> potions = new List<Potion>();
        public static List<string> instructions;
        public Game_2()
        {
            players = new List<Player>();
        }

        public static Dungeon dungeon { get; set; }
        public static System.Timers.Timer enemyTimer;
        public static bool enemyMoved = false;

        public void Initialize()
        {
            dungeon = DungeonBuilder.BuildEmptyDungeon()
                    .SetSize(width, height)
                    .BuildFilledDungeon()
                    .Maze()
                    .Chambers(3)
                    .ConnectRooms()
                    .AddItems()
                    .AddPotions()
                    .AddEnemies()
                    .Build();

            map = dungeon.map;
            items = dungeon.items;
            enemies = dungeon.enemies;
            potions = dungeon.potions;

            instructions = InstructionsBuilder.Build_empty_instructions()
                .Move()
                .Items_to_pick(items)
                .Items_eqipable(items)
                .Warnings(enemies)
                .Build();
        }
        public Player AddPlayer(int startX = 1, int startY = 1)
        {
            Player player = new Player(startX, startY);
            players.Add(player);
            return player;
        }

        public void ApplyPlayerAction(KeyInputMessage key_message)
        {
            if (key_message.ClientId < 0 || key_message.ClientId >= players.Count)
            {
                return;
            }

            KeyHandlerChain chain = new KeyHandlerChain(dungeon);
            chain.HandleInput(key_message, this);

            players[key_message.ClientId].UpdateCombatStats();
        }
        public void UpdateEnemies()
        {
            foreach (var enemy in enemies)
            {

                enemy.Act(players, map);
            }
        }


        public GameViewDTO ToDTO(int playerId)
        {
            var dto = new GameViewDTO
            {
                Map = Generate_map_list()
            };

            Fill_dto(dto, playerId);

            return dto;
        }
        public List<string> Generate_map_list()
        {
            var mapLines = new List<string>();

            for (int y = 0; y < height; y++)
            {
                var line = new StringBuilder();
                for (int x = 0; x < width; x++)
                {
                    Player? playerHere = players.FirstOrDefault(p => p.x == x && p.y == y);
                    Enemy? enemyHere = enemies.FirstOrDefault(e => e.x == x && e.y == y);
                    IItem? itemHere = items.FirstOrDefault(i => i.x == x && i.y == y);
                    Potion? potionHere = potions.FirstOrDefault(p => p.x == x && p.y == y);

                    if (playerHere != null)
                        line.Append('#');
                    else if (enemyHere != null)
                        line.Append(enemyHere.Symbol);
                    else if (itemHere != null)
                        line.Append(itemHere.Symbol);
                    else if (potionHere != null)
                        line.Append(potionHere.Symbol);
                    else
                        line.Append(map[y, x]);
                }

                mapLines.Add(line.ToString());
            }

            return mapLines;
        }
        public void Fill_dto(GameViewDTO dto, int player_index)
        {
            Player? player = players[player_index];
            if (player == null) 
            {
                return;
            }
            else
            {
                string stance = "Normal";
                switch (players[player_index].CurrentAttackVisitor)
                {
                    case NormalAttack: stance = "Normal"; break;
                    case StealthAttack: stance = "Stealth"; break;
                    case MagicAttack: stance = "Magic"; break;
                    default: break;
                }
                dto.PlayerStats = new List<string>
                {
                    $"Health: {player.Health}",
                    $"Strength: {player.Strength}",
                    $"Dexterity: {player.Dexterity}",
                    $"Luck: {player.Luck}",
                    $"Wisdom: {player.Wisdom}",
                    $"Aggression: {player.Aggression}",
                    $"Coins: {player.Coins}",
                    $"Gold: {player.Gold}",
                    $"Damage: {player.Damage}",
                    $"Defence: {player.Defence}",
                    $"Stance: {stance}" 
                };
                dto.InventoryItems = player.Inventory.Select(i => i.Name).ToList();

                dto.EquippedItems = new List<string>
                {
                    player.right_hand?.Name ?? "Empty",
                    player.left_hand?.Name ?? "Empty"
                };
                dto.ActiveEffects = player.activePotions.Select(p => $"{p.Key.Name}: {p.Value} turns left").ToList();
                dto.Instructions = instructions;
            }
        }

    }
}
