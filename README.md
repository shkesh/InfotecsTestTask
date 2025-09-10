# Timescale Data Parser
## .NET 9 + PostgreSQL
### Usage:
1. Create "launchSettings.json" in Properties directory
2. Configure applicatgion URL and connection string
Example:
```json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "http://YOUSHOST:5555",
      "environmentVariables": {
        "CONNECTION_STRING": "Server=SERVER; Port=PORT; Database=DATABASE; User Id=USER; Password=PASS;"
      }
    }
  }
}
```
3. Build and run project (`dotnet run` via terminal)
4. Open `http://YOURHOST:5555/swagger/index.html` (more details here) 

	
	


