using InventorySystem.Controllers;
using InventorySystem.Helpers;
using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            try
            {
                var currentUser = Login();
                var service = new InventoryService(currentUser);
                var menu = new MenuController(service);
                menu.Run();
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Fatal error: {ex.Message}");
                Environment.Exit(1);
            }
        }

        static User Login()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════════════╗");
            Console.WriteLine("  ║         CLI INVENTORY MANAGEMENT SYSTEM      ║");
            Console.WriteLine("  ║              Welcome! Please Log In          ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            string username = ConsoleHelper.PromptString("Username");
            string fullName = ConsoleHelper.PromptString("Full Name");

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  Select Role:");
            Console.ResetColor();
            Console.WriteLine("    1. Admin");
            Console.WriteLine("    2. Stock Manager");
            Console.WriteLine("    3. Viewer");

            int roleChoice = ConsoleHelper.PromptInt("Role", min: 1, max: 3);
            UserRole role = roleChoice switch
            {
                1 => UserRole.Admin,
                2 => UserRole.StockManager,
                3 => UserRole.Viewer,
                _ => UserRole.Viewer
            };

            var user = new User(username, fullName, role);
            Console.WriteLine();
            ConsoleHelper.PrintSuccess($"Logged in as {fullName} ({role}). Welcome!");
            System.Threading.Thread.Sleep(1200);

            return user;
        }
    }
}
