using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Oiented_Design
{
    public class ConsoleView
    {
        private static ConsoleView _instance;
        private ConsoleView() { }
        public static ConsoleView Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new ConsoleView();
                }
                return _instance;
            }
        }
        public void WriteLine(int x, int y, string text)
        {
            Console.SetCursorPosition(x, y);
            Console.WriteLine(text);
        }
        public void RenderMap(List<string> map)
        {
            Console.SetCursorPosition(0, 0);
            foreach (string line in map)
            {
                Console.WriteLine(line.PadRight(Console.WindowWidth));
            }
        }
        public void RenderStats(List<string> stats)
        {
            int startY = 21;
            Console.SetCursorPosition(0, startY);
            foreach (string stat in stats)
            {
                Console.WriteLine(stat);
            }
        }
        public void RenderInventory(List<string> inventory)
        {
            int y = 30;
            if (y >= Console.BufferHeight)
            {
                Console.BufferHeight = y + 1;
            }
            Console.SetCursorPosition(0, y);
            Console.SetCursorPosition(0, 30);
            Console.WriteLine("Inventory: " + (inventory.Count == 0 ? "Empty" : string.Join(", ", inventory)));
        }
        public void RenderEquippedItems(List<string> equipped)
        {
            int handX = 42;
            int handY = 20;

            Console.SetCursorPosition(handX, handY);
            Console.WriteLine($"Right Hand: {equipped.ElementAtOrDefault(0) ?? "Empty"}");

            Console.SetCursorPosition(handX, handY + 1);
            Console.WriteLine($"Left Hand: {equipped.ElementAtOrDefault(1) ?? "Empty"}");
        }
        public void RenderActiveEffects(List<string> effects)
        {
            int y = 2;
            Console.SetCursorPosition(75, y);
            Console.WriteLine("🧪 Active Potion Effects:");
            foreach (var effect in effects)
            {
                y++;
                Console.SetCursorPosition(75, y);
                Console.WriteLine(effect);
            }
        }
        public void RenderInstructions(List<string> instructions)
        {

        }
    }
}
