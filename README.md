# HeatExchangeMvc

ASP.NET Core MVC (.NET 8) application for calculating stationary counter-current heat exchange in a packed bed.

## Features
- Editable input parameters and server-side calculation.
- Temperature table and Chart.js graphs.
- Saving calculation scenarios in SQLite.
- User registration, login and logout using ASP.NET Core Identity.
- Each registered user sees and manages only their own saved calculations.

## Run
1. Install the .NET 8 SDK.
2. Open a terminal in `src/HeatExchangeMvc`.
3. Run `dotnet restore`.
4. Run `dotnet run`.
5. Open the local address printed in the terminal.

The database file `heat-exchange.db` is created automatically. If upgrading an earlier version of this project that already has an old database file, back it up and remove that file once so the new Identity tables can be created.

## Authentication
Use **Регистрация** to create an account, then **Войти**. Saving and viewing the personal calculation archive require authentication.
