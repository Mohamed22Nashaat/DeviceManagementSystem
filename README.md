# Device Management System

An ASP.NET Core MVC web app (C#, .NET 8) for keeping an inventory of devices. Each device belongs to a category, and each category has its own set of properties.

## What it does

- List, create, edit and delete devices.
- Each device stores a name, a category, an acquisition date and an optional memo.
- Each category defines which properties apply to it (for example IP, Brand, Processor, Ram). The device form asks for the values of those properties.
- Seeds starter data on first run: the categories Printer, Laptop, Switch, Screen and PC, and a set of properties such as IP, Is Color, Brand, Processor, HD, Ram, Display, Current User, Ports, Speed, MAC Address, Operating System and Dimensions.

## Structure

- `Controllers/DevicesController.cs`: the MVC actions for the device pages.
- `Services1/`: `IDeviceService` and `DeviceService`, the logic behind the controller.
- `Models/`: `Device`, `Category`, `PropertyItem`, `CategoryProperty`, `DevicePropertyValue`.
- `Data/`: `ApplicationDbContext` (Entity Framework Core) and `DataSeeder`.
- `Migrations/`: the initial EF Core migration.
- `Views/`: Razor views.

## Run it

Needs the .NET 8 SDK and SQL Server LocalDB (the default connection string in `appsettings.json` points to `(localdb)\mssqllocaldb`).

```bash
cd DeviceManagementSystem
dotnet ef database update   # creates the database from the migration
dotnet run
```

Change the connection string in `appsettings.json` to use a different SQL Server.

## Status

A practice project. It has no automated tests and no authentication.
