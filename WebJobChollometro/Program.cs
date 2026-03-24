using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebJobChollometro.Data;
using WebJobChollometro.Repository;

string connectionString = "la de azure";
Console.WriteLine("Bienvenido a chollos");
var provider = new ServiceCollection().AddTransient<RepositoryChollometro>()
                                    .AddDbContext<ChollometroContext>(opt => opt.UseSqlServer(connectionString))
                                    .BuildServiceProvider();

RepositoryChollometro repo = provider.GetService<RepositoryChollometro>();
//Console.WriteLine("Pulse ENTER para comenzar...");
//Console.ReadLine();
await repo.PopulateChollosAzureAsync();
//Console.WriteLine("Proceso completado");