using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace EmployeeServices.Persistence
{
    public static class PersistenceServiceRegistration
    {
        public static IServiceCollection AddPersistanceServer(this IServiceCollection services)
        {
            const string persistenceAgent = "PostgreSql";

            var persistenceAssemblyName = "EmployeeServices.Persistence";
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

            // Find concrete types in the persistence namespace (PostgreSql)
            var typesToRegister = persistenceAssembly.GetTypes()
                .Where(x => !string.IsNullOrEmpty(x.Namespace))
                .Where(x => x.IsClass && !x.IsAbstract)
                .Where(x => x.Namespace.StartsWith($"EmployeeServices.Persistence.{persistenceAgent}"))
                .ToList();

            foreach (var implType in typesToRegister)
            {
                // register each interface implemented that belongs to the application contracts/namespace
                var interfaces = implType.GetInterfaces()
                    .Where(i => !string.IsNullOrEmpty(i.Namespace) && (
                        i.Namespace.StartsWith("EmployeeServices.Application") ||
                        i.Namespace.StartsWith("EmployeeServices.Application.Contracts") ||
                        i.Namespace.Contains("Contracts")))
                    .ToList();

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
                        // ignore registration failures for edge cases
                    }
                }
            }

            return services;
        }
    }
}
