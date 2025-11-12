using Application.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.CLI
{
    public sealed class ConsoleApp
    {
        private readonly IContactService _service;
        private bool _exitRequested;

        public ConsoleApp(IContactService service) => _service = service;

        public void Run()
        {
            PrintHeader();
            while (!_exitRequested)
            {
                Console.Write("\n> ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                var parts = input.Split(' ', 2, StringSplitOptions.TrimEntries);
                var cmd = parts[0].ToLowerInvariant();
                var arg = parts.Length > 1 ? parts[1] : string.Empty;

                try
                {
                    switch (cmd)
                    {
                        case "help":
                            PrintHelp();
                            break;
                        case "add":
                            CommandAdd();
                            break;
                        case "list":
                            CommandList();
                            break;
                        case "remove":
                            CommandRemove(arg);
                            break;
                        case "search":
                            CommandSearch(arg);
                            break;
                        case "exit":
                        case "quit":
                            _exitRequested = true;
                            break;
                        default:
                            Console.WriteLine("Unknown command. Type 'help'.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            Console.WriteLine("Goodbye.");
        }

        private static void PrintHeader() =>
            Console.WriteLine("Contact Manager CLI (type 'help' for commands)");

        private static void PrintHelp()
        {
            Console.WriteLine("Commands:");
            Console.WriteLine("  add            - Add a new contact interactively");
            Console.WriteLine("  list           - List all contacts");
            Console.WriteLine("  search <term>  - Search contacts by name/email/phone");
            Console.WriteLine("  remove <id>    - Remove contact by Id");
            Console.WriteLine("  help           - Show this help");
            Console.WriteLine("  exit|quit      - Exit application");
        }

        private void CommandAdd()
        {
            Console.Write("First name: ");
            var first = Console.ReadLine() ?? string.Empty;
            Console.Write("Last name: ");
            var last = Console.ReadLine() ?? string.Empty;
            Console.Write("Email: ");
            var email = Console.ReadLine() ?? string.Empty;
            Console.Write("Phone: ");
            var phone = Console.ReadLine() ?? string.Empty;

            var contact = _service.Add(first, last, email, phone);
            Console.WriteLine("Added: " + contact);
        }

        private void CommandList()
        {
            var all = _service.ListAll().ToList();
            if (!all.Any())
            {
                Console.WriteLine("No contacts.");
                return;
            }

            foreach (var c in all) Console.WriteLine(c);
        }

        private void CommandRemove(string arg)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                Console.WriteLine("Usage: remove <id>");
                return;
            }

            if (!Guid.TryParse(arg, out var id))
            {
                Console.WriteLine("Invalid id format.");
                return;
            }

            if (_service.Remove(id))
                Console.WriteLine("Removed.");
            else
                Console.WriteLine("Contact not found.");
        }

        private void CommandSearch(string arg)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                Console.WriteLine("Usage: search <term>");
                return;
            }

            var results = _service.Search(arg).ToList();
            if (!results.Any())
            {
                Console.WriteLine("No matches.");
                return;
            }

            foreach (var c in results) Console.WriteLine(c);
        }
    }
}
