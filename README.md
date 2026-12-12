## Quick start: run eShopLegacyMVC on Windows 11

1. Install [Git](https://git-scm.com/download/win), then clone this repo and check out the `master/01-start` branch.
2. Install [Visual Studio 2026 Community](https://visualstudio.microsoft.com/) with the **ASP.NET and web development** workload. This includes IIS Express and SQL Server Express LocalDB.
3. In the Visual Studio Installer, go to **Individual components**, search for "4.7.2", and select **.NET Framework 4.7.2 targeting pack**.
4. Open `eShopLegacyMVCSolution\eShopLegacyMVC.sln` and press **F5**. NuGet packages restore and the database is created and seeded automatically on first run.
