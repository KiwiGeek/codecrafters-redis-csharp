using System.Reflection;
using CodeCrafters.Redis.Commands;

namespace CodeCrafters.Redis.Helpers;

internal static class CommandHelpers
{
    internal static Dictionary<string, CommandHandler> DiscoverCommands()
    {
        MethodInfo factory = typeof(CommandHelpers).GetMethod(nameof(CreateHandler), BindingFlags.NonPublic | BindingFlags.Static)!;

        List<System.Type> types = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsClass && typeof(ICommand).IsAssignableFrom(type))
            .ToList();
        
        return types.ToDictionary(
            type => type.Name,
            type => { 
                MethodInfo genericFactory = factory.MakeGenericMethod(type);
                return (CommandHandler)genericFactory.Invoke(null, null)!;
            },
            StringComparer.OrdinalIgnoreCase);
    }
    
    internal static CommandHandler CreateHandler<T>() where T : ICommand => new (typeof(T), T.ExecuteAsync, T.ExecuteDuringTransaction, T.ExecuteDuringSubscription);
}