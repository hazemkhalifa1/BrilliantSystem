# Brilliant System — working rules

## Always stop what you start
Never leave the API or the Web app running after you finish a task. When the work
is done (or before a rebuild), kill them:

```powershell
Get-Process -Name "BrilliantSystem*" -ErrorAction SilentlyContinue | Stop-Process -Force
```

## Running locally
- API: `API\bin\Debug\net8.0\BrilliantSystem.Api.exe` with `-WorkingDirectory "D:\Brilliant System\API"`
  (it must run from `API`, otherwise `The 'JWT' configuration section is missing.`), `ASPNETCORE_URLS=http://*:5027`,
  and no `ASPNETCORE_ENVIRONMENT`.
- Web: `Web\bin\Debug\net8.0\BrilliantSystem.Web.exe` with `-WorkingDirectory "D:\Brilliant System\Web"`
  (needed for `wwwroot`), `ASPNETCORE_URLS=https://*:7208;http://*:5050`.
- Login: `Admin@brilliant-eng.com` / `P@ssw0rd`.

## Database
- Production: `BrilliantSystemDb` (one project `Demo`, one legacy offer `55373`).
- Developer/test: `BrilliantSystemDb_Developer`.
- Apply migrations from `API`:
  `dotnet ef database update --project ..\Infrastructure --startup-project ..\Infrastructure --context AppDbContext`
  (Developer DB: set `ConnectionStrings__DefaultConnection` for that run).
- `dotnet ef migrations add` fails with `Could not load file or assembly 'BrilliantSystem.Api'`
  because of `PlatformTarget x86`. Temporarily switch `API\BrilliantSystem.Api.csproj` to `AnyCPU`,
  add the migration, then switch it back to `x86`.

## Housekeeping
- Clean up QA/test rows (products, offers) after verifying a feature.
- Keep `API/appsettings.Development.json` local edits untouched.
- All UI text lives in `Web/Services/LocalizationService.cs` (English + Arabic).
- Sheet offer documents are intentionally LTR even when the UI is Arabic.
