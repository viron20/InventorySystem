namespace InventorySystem.Helpers
{
    public static class ConsoleHelper
    {
        // ─── Colors ───────────────────────────────────────────────
        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✔  {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✖  {message}");
            Console.ResetColor();
        }

        public static void PrintWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠  {message}");
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  ℹ  {message}");
            Console.ResetColor();
        }

        // ─── Headers ──────────────────────────────────────────────
        public static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string border = new string('═', title.Length + 6);
            Console.WriteLine($"  ╔{border}╗");
            Console.WriteLine($"  ║   {title.ToUpper()}   ║");
            Console.WriteLine($"  ╚{border}╝");
            Console.ResetColor();
        }

        public static void PrintSectionTitle(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ── {title} ──");
            Console.ResetColor();
        }

        public static void PrintDivider()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 70));
            Console.ResetColor();
        }

        // ─── Inputs ───────────────────────────────────────────────
        public static string PromptString(string label, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write($"  {label}: ");
                string? input = Console.ReadLine()?.Trim();

                if (allowEmpty) return input ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(input)) return input;

                PrintError("Input cannot be empty. Please try again.");
            }
        }

        public static string PromptOptionalString(string label, string currentValue)
        {
            Console.Write($"  {label} [{currentValue}] (press Enter to keep): ");
            string? input = Console.ReadLine()?.Trim();
            return string.IsNullOrWhiteSpace(input) ? currentValue : input;
        }

        public static int PromptInt(string label, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write($"  {label}: ");
                string? input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int value))
                {
                    if (value >= min && value <= max) return value;
                    PrintError($"Value must be between {min} and {max}.");
                }
                else
                {
                    PrintError("Invalid number. Please enter a valid integer.");
                }
            }
        }

        public static decimal PromptDecimal(string label, decimal min = 0)
        {
            while (true)
            {
                Console.Write($"  {label}: ");
                string? input = Console.ReadLine()?.Trim();

                if (decimal.TryParse(input, out decimal value) && value >= min) return value;

                PrintError($"Invalid value. Must be a number greater than or equal to {min}.");
            }
        }

        public static bool Confirm(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"  {message} (y/n): ");
            Console.ResetColor();
            string? input = Console.ReadLine()?.Trim().ToLower();
            return input == "y" || input == "yes";
        }

        public static void PauseForUser()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}
