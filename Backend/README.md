# Space Shooter API - .NET Core Backend

RESTful API backend for the Space Shooter Galaxy game, providing player data persistence, leaderboards, and achievements.

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK or newer
- (Optional) SQL Server, PostgreSQL, or use included SQLite

### Running the API

```bash
cd Backend/SpaceShooterAPI
dotnet restore
dotnet run
```

The API will start at `http://localhost:5000` with Swagger documentation at `http://localhost:5000/swagger`.

## 📡 API Documentation

### Authentication
Currently, the API is open for all requests. To add authentication:
1. Uncomment JWT configuration in `Program.cs`
2. Implement token generation in a new `AuthController`
3. Add `[Authorize]` attributes to protected endpoints

### Player Endpoints

#### Get Player
```http
GET /api/player/{playerId}
```

Response:
```json
{
  "playerId": "guid-string",
  "playerName": "Player",
  "highScore": 5000,
  "currentScore": 2500,
  "level": 5,
  "currentSector": 3,
  "totalPlayTime": 120.5,
  "createdDate": "2024-01-01T00:00:00Z",
  "lastPlayedDate": "2024-01-02T12:00:00Z",
  "weaponLevel": 3,
  "healthLevel": 2,
  "shieldLevel": 2,
  "speedLevel": 1
}
```

#### Create Player
```http
POST /api/player
Content-Type: application/json

{
  "playerName": "NewPlayer"
}
```

#### Save Progress
```http
POST /api/player/save
Content-Type: application/json

{
  "playerId": "guid-string",
  "playerName": "Player",
  "currentScore": 2500,
  "level": 5,
  "currentSector": 3,
  "totalPlayTime": 120.5
}
```

#### Update Stats
```http
PUT /api/player/{playerId}/stats
Content-Type: application/json

{
  "enemiesDefeated": 10,
  "bossesDefeated": 1,
  "powerUpsCollected": 5,
  "deaths": 1,
  "playTime": 15.5
}
```

### Leaderboard Endpoints

#### Submit High Score
```http
POST /api/leaderboard/submit
Content-Type: application/json

{
  "playerId": "guid-string",
  "playerName": "Player",
  "score": 5000,
  "sectorReached": 5
}
```

#### Get Top Scores
```http
GET /api/leaderboard/top/10
```

Response:
```json
[
  {
    "highScoreId": 1,
    "playerId": "guid-string",
    "playerName": "TopPlayer",
    "score": 10000,
    "sectorReached": 10,
    "submittedDate": "2024-01-01T00:00:00Z"
  }
]
```

#### Get Player Rank
```http
GET /api/leaderboard/rank/{playerId}
```

Response:
```json
{
  "playerId": "guid-string",
  "rank": 42
}
```

### Achievement Endpoints

#### Get All Achievements
```http
GET /api/achievement
```

#### Get Player Achievements
```http
GET /api/achievement/player/{playerId}
```

#### Unlock Achievement
```http
POST /api/achievement/unlock
Content-Type: application/json

{
  "playerId": "guid-string",
  "achievementId": 1
}
```

## 🗄️ Database Schema

### Players Table
- `PlayerId` (PK, string) - Unique player identifier
- `PlayerName` (string) - Player display name
- `HighScore` (int) - Highest score achieved
- `CurrentScore` (int) - Current session score
- `Level` (int) - Player level
- `CurrentSector` (int) - Current sector progress
- `TotalPlayTime` (float) - Total play time in seconds
- `CreatedDate` (datetime) - Account creation date
- `LastPlayedDate` (datetime) - Last play session
- `TotalEnemiesDefeated` (int) - Total enemy kills
- `TotalBossesDefeated` (int) - Total boss kills
- `TotalDeaths` (int) - Total player deaths
- `PowerUpsCollected` (int) - Total power-ups collected
- `WeaponLevel`, `HealthLevel`, `ShieldLevel`, `SpeedLevel` (int) - Upgrade levels

### HighScores Table
- `HighScoreId` (PK, int) - Auto-increment ID
- `PlayerId` (FK, string) - References Players table
- `PlayerName` (string) - Player name snapshot
- `Score` (int, indexed desc) - Score value
- `SectorReached` (int) - Highest sector reached
- `SubmittedDate` (datetime) - Submission timestamp
- `EnemiesDefeated` (int) - Enemies defeated in this session
- `BossesDefeated` (int) - Bosses defeated in this session
- `PlayTime` (float) - Session duration

### Achievements Table
- `AchievementId` (PK, int) - Achievement identifier
- `AchievementName` (string, unique) - Achievement name
- `Description` (string) - Achievement description
- `RewardPoints` (int) - Points awarded
- `IconUrl` (string) - Achievement icon URL

### PlayerAchievements Table
- `PlayerAchievementId` (PK, int) - Auto-increment ID
- `PlayerId` (FK, string) - References Players table
- `AchievementId` (FK, int) - References Achievements table
- `UnlockedDate` (datetime) - When achievement was unlocked

### GameSessions Table
- `SessionId` (PK, int) - Auto-increment ID
- `PlayerId` (FK, string) - References Players table
- `StartTime` (datetime) - Session start time
- `EndTime` (datetime) - Session end time
- `FinalScore` (int) - Final score of session
- `SectorReached` (int) - Highest sector reached
- `EnemiesDefeated` (int) - Enemies defeated in session
- `BossesDefeated` (int) - Bosses defeated in session
- `PowerUpsCollected` (int) - Power-ups collected
- `Deaths` (int) - Deaths in session
- `PlayDuration` (float) - Session duration in seconds
- `Completed` (bool) - Whether galaxy was completed

## 🔧 Configuration

### Connection Strings

**SQLite (Default)**:
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=spaceshooter.db"
}
```

**SQL Server**:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=SpaceShooter;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Change in `Program.cs`:
```csharp
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
```

**PostgreSQL**:
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=spaceshooter;Username=postgres;Password=yourpassword"
}
```

Change in `Program.cs`:
```csharp
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
```

### CORS Configuration

To restrict CORS to specific origins, modify `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowUnity", policy =>
    {
        policy.WithOrigins("http://yourgame.com")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

## 🧪 Testing

### Using Swagger
1. Run the API: `dotnet run`
2. Open browser: `http://localhost:5000/swagger`
3. Test endpoints interactively

### Using cURL

Create player:
```bash
curl -X POST http://localhost:5000/api/player \
  -H "Content-Type: application/json" \
  -d '{"playerName":"TestPlayer"}'
```

Submit score:
```bash
curl -X POST http://localhost:5000/api/leaderboard/submit \
  -H "Content-Type: application/json" \
  -d '{"playerId":"your-player-id","playerName":"TestPlayer","score":5000,"sectorReached":5}'
```

Get leaderboard:
```bash
curl http://localhost:5000/api/leaderboard/top/10
```

## 🚀 Deployment

### Deploy to Azure

1. Create Azure Web App
2. Configure connection string in Azure Portal
3. Deploy using:
```bash
dotnet publish -c Release
# Upload published files to Azure
```

### Deploy to Docker

Create `Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SpaceShooterAPI.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SpaceShooterAPI.dll"]
```

Build and run:
```bash
docker build -t spaceshooter-api .
docker run -p 5000:80 spaceshooter-api
```

## 📊 Performance

### Indexing
Key database indexes are automatically created:
- `Players.PlayerName` - For player searches
- `HighScores.Score` (DESC) - For leaderboard queries
- `PlayerAchievements.(PlayerId, AchievementId)` - For achievement lookups

### Caching
Consider implementing caching for:
- Leaderboard queries (Redis/Memory Cache)
- Player statistics
- Achievement definitions

Example with Memory Cache:
```csharp
builder.Services.AddMemoryCache();
```

### Rate Limiting
Add rate limiting to prevent abuse:
```csharp
builder.Services.AddRateLimiter(options => {
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1)
            }));
});
```

## 🔒 Security Best Practices

1. **Use HTTPS in production** - Update URLs to https://
2. **Implement authentication** - Add JWT tokens
3. **Validate input** - Use data annotations and FluentValidation
4. **Sanitize data** - Prevent SQL injection (EF Core handles this)
5. **Rate limiting** - Prevent API abuse
6. **Secure connection strings** - Use Azure Key Vault or environment variables

## 📝 Logging

Logs are written to console by default. To add file logging:

```bash
dotnet add package Serilog.AspNetCore
```

Configure in `Program.cs`:
```csharp
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/spaceshooter-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
```

## 🤝 Contributing

When extending the API:
1. Follow RESTful conventions
2. Add XML documentation comments
3. Update Swagger documentation
4. Add appropriate error handling
5. Write unit tests

---

**Happy coding! 🚀**

