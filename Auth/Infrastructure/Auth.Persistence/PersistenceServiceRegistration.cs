using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Auth.Persistence
{
    public static class PersistenceServiceRegistration
    {
        public static IServiceCollection AddPersistenceServer(this IServiceCollection services)
        {
            const string persistenceAgent = "PostgreSql";

            var persistenceAssemblyName = "Auth.Persistence";
            Assembly persistenceAssembly;
            try
            {
                persistenceAssembly = Assembly.Load(persistenceAssemblyName);
            }
            catch
            {
                // fallback to current assembly
                persistenceAssembly = Assembly.GetExecutingAssembly();
            }

            // Find ONLY valid repository classes
            var typesToRegister = persistenceAssembly.GetTypes()
                .Where(t => t.IsClass)
                .Where(t => !t.IsAbstract)
                .Where(t => !t.IsNested)   // ❗ avoid async state machine nested types
                .Where(t => !Attribute.IsDefined(t, typeof(CompilerGeneratedAttribute))) // ❗ avoid compiler generated types
                .Where(t => t.Namespace != null &&
                            t.Namespace.StartsWith($"Auth.Persistence.{persistenceAgent}"))
                .ToList();

            
            foreach (var implType in typesToRegister)
            {
                //register each interface implemented that belongs to the application contracts/namespace
               var interfaces = implType.GetInterfaces()
                    .Where(i => !string.IsNullOrEmpty(i.Namespace)
                    && 
                    (
                        i.Namespace.StartsWith("Auth.Application")
                        || i.Namespace.StartsWith("Auth.Application.Contracts")
                        || i.Namespace.Contains("Contracts")
                        )
                        ).ToList();

    //var interfaces = implType.GetInterfaces()
    //        .Where(i => i.Namespace != null && i.Namespace.StartsWith("Auth.Application"))
    //        .ToList();
                foreach (var iface in interfaces)
                {
                    try
                    {
                        // If both the implementation and interface are open generic type definitions,
                        // register as open generic (e.g. IAsyncWriterRepository<> -> BaseWriterRepository<>)
                        if (iface.IsGenericType && iface.IsGenericTypeDefinition && implType.IsGenericTypeDefinition)
                        {
                            var serviceGeneric = iface.GetGenericTypeDefinition();
                            var implGeneric = implType.GetGenericTypeDefinition();
                            services.AddScoped(serviceGeneric, implGeneric);
                        }
                        else if (iface.IsGenericType && implType.IsGenericTypeDefinition)
                        {
                            // Interface is closed (rare) but implementation is open generic; register open generic service -> impl
                            var serviceGeneric = iface.GetGenericTypeDefinition();
                            var implGeneric = implType.GetGenericTypeDefinition();
                            services.AddScoped(serviceGeneric, implGeneric);
                        }
                        else
                        {
                            services.AddScoped(iface, implType);
                        }
                    }
                    catch
                    {
                        // log registration failure
                    }
                }
            }
            return services;
        }
    }
}
