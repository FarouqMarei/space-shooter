# Space Shooter Galaxy - Unity + .NET Core

A complete single-player mobile/PC space shooter game with procedurally generated galaxy sectors, multiple enemy types, boss battles, and a .NET Core backend for player progression and leaderboards.

## 🚀 Features

### Unity Frontend (C#)
- **Procedurally Generated Galaxy**: 10+ sectors with increasing difficulty
- **Player Ship Mechanics**: 
  - Smooth movement (keyboard, touch, gamepad support)
  - Multiple weapon types (lasers, missiles, special weapons)
  - Health, shields, and energy management
  - Power-up system for upgrades
  
- **Enemy AI System**:
  - Multiple enemy types (Scout, Fighter, Heavy, Bomber, Elite)
  - Different AI behaviors (Patrol, Guard, Aggressive)
  - Boss battles with multiple phases
  
- **Combat System**:
  - Collision detection
  - Damage calculation with validation
  - Projectile physics
  - Homing missiles
  
- **Visual Effects**:
  - Explosions and particles
  - Starfield background with parallax scrolling
  - Damage indicators
  - Screen effects
  
- **UI System**:
  - HUD (health, shields, energy, score, weapons)
  - Main menu, pause menu, game over screen
  - Boss health bar
  - Message notifications

### .NET Core Backend (C#)
- **Player Management**:
  - Player profile creation and management
  - Progress tracking (level, sector, stats)
  - Ship upgrades persistence
  
- **Leaderboard System**:
  - Global high scores
  - Sector-specific leaderboards
  - Player ranking
  
- **Achievement System**:
  - 7+ achievements to unlock
  - Progress tracking
  
- **Database**:
  - SQLite (easily switchable to SQL Server/PostgreSQL)
  - Entity Framework Core
  - RESTful API

## 📁 Project Structure

```
space-shooter/
├── UnityProject/
│   ├── Assets/
│   │   ├── Scripts/
│   │   │   ├── Player/           # Player controller, weapons, health
│   │   │   ├── Enemy/            # Enemy AI, ships, bosses
│   │   │   ├── Combat/           # Projectiles, damage system
│   │   │   ├── Galaxy/           # Procedural generation
│   │   │   ├── PowerUps/         # Power-up system
│   │   │   ├── Managers/         # Game manager, UI manager
│   │   │   ├── Effects/          # Visual effects, starfield
│   │   │   ├── Environment/      # Asteroids, obstacles
│   │   │   ├── Backend/          # Backend communication
│   │   │   ├── Input/            # Input handling
│   │   │   └── Example/          # Example configurations
│   │   ├── Prefabs/              # Game object prefabs
│   │   ├── Scenes/               # Unity scenes
│   │   └── Materials/            # Materials and textures
│   └── ProjectSettings/          # Unity project settings
│
└── Backend/
    └── SpaceShooterAPI/
        ├── Controllers/          # API endpoints
        ├── Services/             # Business logic
        ├── Models/               # Data models
        ├── Data/                 # Database context
        ├── Program.cs            # Application entry point
        ├── appsettings.json      # Configuration
        └── SpaceShooterAPI.csproj

```

## 🎮 Controls

### Keyboard
- **WASD / Arrow Keys**: Move ship
- **Space**: Fire lasers
- **Q**: Launch missile
- **E**: Special weapon
- **Left Shift**: Speed boost
- **ESC**: Pause

### Touch (Mobile)
- **Drag**: Move ship
- **Tap**: Fire lasers
- **Two-finger tap**: Launch missile

### Gamepad
- **Left Stick**: Move ship
- **A Button**: Fire lasers
- **B Button**: Launch missile
- **Left Trigger**: Speed boost

## 🛠️ Setup Instructions

### Unity Setup

1. **Requirements**:
   - Unity 2021.3 LTS or newer
   - .NET 4.x or .NET Standard 2.1

2. **Open Project**:
   ```bash
   # Open Unity Hub
   # Click "Add" and select the UnityProject folder
   # Open the project
   ```

3. **Configure Backend URL**:
   - Open `Assets/Scripts/Backend/BackendManager.cs`
   - Set `backendUrl` to your backend server (default: `http://localhost:5000/api`)

4. **Build and Run**:
   - Open main scene
   - Press Play in Unity Editor or build for your target platform

### Backend Setup

1. **Requirements**:
   - .NET 8.0 SDK or newer
   - (Optional) Visual Studio 2022 or VS Code

2. **Install Dependencies**:
   ```bash
   cd Backend/SpaceShooterAPI
   dotnet restore
   ```

3. **Run the API**:
   ```bash
   dotnet run
   ```
   
   The API will start at `http://localhost:5000`

4. **Access Swagger Documentation**:
   - Open browser to `http://localhost:5000/swagger`
   - View and test all API endpoints

5. **Database**:
   - Database is created automatically on first run
   - Located at `Backend/SpaceShooterAPI/spaceshooter.db`
   - To reset: delete the .db file and restart

## 📡 API Endpoints

### Player Management
- `GET /api/player/{playerId}` - Get player data
- `POST /api/player` - Create new player
- `POST /api/player/save` - Save player progress
- `PUT /api/player/{playerId}/stats` - Update stats
- `GET /api/player/{playerId}/statistics` - Get detailed statistics

### Leaderboard
- `POST /api/leaderboard/submit` - Submit high score
- `GET /api/leaderboard/top/{count}` - Get top scores
- `GET /api/leaderboard/rank/{playerId}` - Get player rank
- `GET /api/leaderboard/sector/{sectorId}` - Sector leaderboard
- `GET /api/leaderboard/player/{playerId}/history` - Player score history

### Achievements
- `GET /api/achievement` - Get all achievements
- `GET /api/achievement/player/{playerId}` - Get player achievements
- `POST /api/achievement/unlock` - Unlock achievement
- `GET /api/achievement/has/{playerId}/{achievementId}` - Check achievement

## 🎯 Game Progression

1. **Start Game**: Begin in Sector 1
2. **Clear Sectors**: Destroy enemies and avoid obstacles
3. **Boss Battles**: Every 3rd sector contains a boss
4. **Power-ups**: Collect to upgrade weapons and restore health/shields
5. **Level Up**: Gain experience to increase stats
6. **Complete Galaxy**: Finish all 10 sectors for victory

## 🏆 Achievements

- **First Blood**: Destroy your first enemy (10 points)
- **Ace Pilot**: Destroy 100 enemies (100 points)
- **Boss Slayer**: Defeat your first boss (50 points)
- **Sector Master**: Complete 5 sectors (200 points)
- **Galaxy Explorer**: Complete the entire galaxy (1000 points)
- **Survivor**: Complete a sector without taking damage (150 points)
- **Collector**: Collect 50 power-ups (75 points)

## 🔧 Customization

### Adding New Enemy Types
1. Create enemy prefab in Unity
2. Add `EnemyShip` and `EnemyAI` components
3. Configure stats and behavior
4. Add to Galaxy Generator's enemy prefab array

### Modifying Galaxy Generation
- Edit `GalaxyGenerator.cs`
- Adjust `totalSectors`, `minEnemiesPerSector`, etc.
- Modify difficulty curve in `SelectEnemyPrefab()`

### Adding Power-ups
1. Create new `PowerUpType` enum value in `PowerUp.cs`
2. Add handling in `ApplyPowerUp()` method
3. Create prefab and add to enemy drop tables

### Backend Database
To use SQL Server or PostgreSQL instead of SQLite:
1. Update `appsettings.json` connection string
2. Change `UseSqlite()` to `UseSqlServer()` or `UseNpgsql()` in `Program.cs`
3. Install appropriate NuGet package
4. Run migrations

## 📊 Technical Details

### Unity Architecture
- **Modular Design**: Each system is independent and reusable
- **Event-Driven**: Uses C# events for communication between systems
- **Component-Based**: Follows Unity's component model
- **Singleton Managers**: Game-wide managers (GameManager, UIManager, BackendManager)

### Backend Architecture
- **RESTful API**: Standard HTTP methods and status codes
- **Service Layer**: Business logic separated from controllers
- **Repository Pattern**: Data access through EF Core
- **Dependency Injection**: ASP.NET Core built-in DI
- **CORS Enabled**: Allows Unity client to communicate

### Performance Considerations
- Object pooling recommended for projectiles and effects
- Culling for off-screen objects
- Efficient collision detection with layer masks
- Database indexing on frequently queried fields

## 🐛 Troubleshooting

**Unity can't connect to backend:**
- Ensure backend is running on correct port
- Check firewall settings
- Verify `backendUrl` in `BackendManager.cs`

**Backend database errors:**
- Delete `spaceshooter.db` file to reset
- Check logs in console for detailed error messages

**Touch controls not working:**
- Enable touch controls in `InputManager`
- Test on actual mobile device (not just editor)

## 📝 License

This project is provided as-is for educational and commercial use.

## 🤝 Contributing

Feel free to extend and modify this project:
- Add new enemy types and behaviors
- Create additional sectors and bosses
- Implement multiplayer functionality
- Add more visual effects and animations
- Extend the achievement system

## 📧 Support

For issues or questions, refer to the inline documentation in the source code. Each class includes detailed XML comments explaining functionality.

---

**Enjoy building your space shooter empire! 🚀✨**

