$ErrorActionPreference = "Stop"
git init
git add README.md .gitignore HeatExchangeMvc.sln src/HeatExchangeMvc/HeatExchangeMvc.csproj src/HeatExchangeMvc/Program.cs src/HeatExchangeMvc/appsettings.json
git commit -m "chore: create ASP.NET Core MVC project"
git add src/HeatExchangeMvc/Models src/HeatExchangeMvc/Services
git commit -m "feat: implement counter-current heat exchange model"
git add src/HeatExchangeMvc/Data src/HeatExchangeMvc/Controllers
git commit -m "feat: persist calculation scenarios in SQLite"
git add src/HeatExchangeMvc/Views src/HeatExchangeMvc/wwwroot
git commit -m "feat: add editable interface and temperature charts"
git add README.md scripts
git commit -m "docs: add run instructions and commit workflow"
