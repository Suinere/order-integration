docker compose up -d
Start-Process powershell -ArgumentList "-NoExit", "-Command", "dotnet run --project src/Orders.Worker"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "dotnet run --project src/Orders.Api"