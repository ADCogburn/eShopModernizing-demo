## What the .NET 10 port changed

The app was ported in place in `eShopLegacyMVCSolution\src\eShopLegacyMVC`, starting from the `master/01-start` branch. It looks and behaves the same. The port was done with Claude in about 20 prompts, over about 1.5 hours of total time, or about 20 minutes of active dev work.

| Before (.NET Framework 4.7.2) | After (.NET 10) |
| --- | --- |
| ASP.NET MVC 5 and Web API 2, `Global.asax`, `App_Start` | ASP.NET Core MVC, started from `Program.cs` |
| Entity Framework 6 | EF Core 10 on the same LocalDB database |
| Custom hi/lo ID generator and SQL scripts | EF Core's built-in `UseHiLo` on the same `catalog_hilo` sequence |
| Autofac | Built-in dependency injection |
| `Web.config` | `appsettings.json` |
| log4net | `ILogger` |
| `System.Web.Optimization` bundles | Plain static files in `wwwroot` |
| IIS Express | Kestrel, at http://localhost:5100 |

Removed:

- **eShopPorted**, an old, unfinished port to ASP.NET Core 2.2, which this port replaces.
- **eShopLegacy.Utilities**, which only wrapped `BinaryFormatter`. `BinaryFormatter` is insecure and was removed in .NET 9.

Behavior changes:

- `GET /api/files` returns the brands as JSON instead of a `BinaryFormatter` stream.
- A database created by the old app keeps working, because the schema and ID sequence are the same.
