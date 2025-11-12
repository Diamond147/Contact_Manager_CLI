// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using Application.Services.Interfaces;
using Application.Services.Implementations;

namespace Presentation.CLI;

internal static class Program
{
    private static void Main()
    {
        // Composition root - manual DI (no container)
        IContactRepository repository = new InMemoryContactRepository();
        IContactService service = new ContactService(repository);
        var app = new ConsoleApp(service);

        app.Run();
    }
}
