# Space Shooter Galaxy - Complete Setup Guide

This guide will walk you through setting up both the Unity game and .NET Core backend from scratch.

## 📋 Table of Contents
1. [Prerequisites](#prerequisites)
2. [Backend Setup](#backend-setup)
3. [Unity Setup](#unity-setup)
4. [Testing the Connection](#testing-the-connection)
5. [Building for Production](#building-for-production)
6. [Troubleshooting](#troubleshooting) 

---

## Prerequisites

### Required Software

#### For Unity Development:
- **Unity Hub**: Download from [unity.com](https://unity.com/download)
- **Unity 2021.3 LTS or newer**: Install through Unity Hub
- **Visual Studio Code** or **Visual Studio 2022**: For C# editing

#### For Backend Development:
- **.NET 8.0 SDK**: Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
- **Visual Studio Code** or **Visual Studio 2022**: For C# editing
- **(Optional) Postman**: For API testing

### Verify Installations

Check .NET installation:
```bash
dotnet --version
# Should show: 8.0.x or higher
```

Check Unity installation:
```bash
# Open Unity Hub and verify Unity 2021.3+ is installed
```

---

## Backend Setup

### Step 1: Navigate to Backend Directory

```bash
cd Backend/SpaceShooterAPI
```

### Step 2: Restore NuGet Packages

```bash
dotnet restore
```

This will download all required dependencies:
- Microsoft.EntityFrameworkCore (8.0.0)
- Microsoft.EntityFrameworkCore.Sqlite (8.0.0)
- Swashbuckle.AspNetCore (6.5.0)

### Step 3: Build the Project

```bash
dotnet build
```

If successful, you should see:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Step 4: Run the API

```bash
dotnet run
```

You should see output like:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### Step 5: Verify API is Running

Open your browser and navigate to:
```
http://localhost:5000/swagger
```

You should see the Swagger UI with all API endpoints documented.

### Step 6: Test Basic Endpoints

**Create a Test Player:**

Using cURL:
```bash
curl -X POST http://localhost:5000/api/player \
  -H "Content-Type: application/json" \
  -d '{"playerName":"TestPlayer"}'
```

Using PowerShell:
```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5000/api/player" `
  -ContentType "application/json" `
  -Body '{"playerName":"TestPlayer"}'
```

Response (save the playerId):
```json
{
  "playerId": "12345678-abcd-efgh-ijkl-mnopqrstuvwx",
  "playerName": "TestPlayer",
  "highScore": 0,
  "level": 1,
  ...
}
```

**Get Player Data:**
```bash
curl http://localhost:5000/api/player/{playerId}
```

Replace `{playerId}` with the ID from the previous response.

### Database Location

The SQLite database is created at:
```
Backend/SpaceShooterAPI/spaceshooter.db
```

To reset the database, stop the API and delete this file.

---

## Unity Setup

### Step 1: Open Unity Hub

1. Launch Unity Hub
2. Click **"Add"** (or **"Open"**)
3. Navigate to `UnityProject` folder
4. Click **"Select Folder"**

### Step 2: Open the Project

1. Unity will import all assets (this may take a few minutes)
2. Once complete, you'll see the Unity Editor

### Step 3: Create a Test Scene

Since we don't have pre-made scenes, let's create one:

1. **Create New Scene:**
   - File → New Scene
   - Choose "2D" template
   - Save as `Assets/Scenes/TestScene.unity`

2. **Add Test Setup Script:**
   - Create empty GameObject: GameObject → Create Empty
   - Rename to "TestSceneSetup"
   - Add Component: `TestSceneSetup` script
   - This will automatically create all necessary game objects

3. **Alternative Manual Setup:**

   **Create Camera:**
   - GameObject → Camera
   - Set Position: (0, 0, -10)
   - Set to Orthographic
   - Size: 10

   **Create Player:**
   - GameObject → 2D Object → Sprite → Square
   - Rename to "Player"
   - Tag as "Player"
   - Add Component: `PlayerController`
   - Add Component: `PlayerHealth`
   - Add Component: `PlayerWeaponSystem`
   - Add Component: `InputManager`
   - Add Component: `Rigidbody2D` (Gravity Scale = 0)
   - Add Component: `CircleCollider2D`

   **Create Managers:**
   - GameObject → Create Empty → "GameManager"
     - Add Component: `GameManager`
   - GameObject → Create Empty → "UIManager"
     - Add Component: `UIManager`
   - GameObject → Create Empty → "BackendManager"
     - Add Component: `BackendManager`
   - GameObject → Create Empty → "GalaxyGenerator"
     - Add Component: `GalaxyGenerator`

### Step 4: Configure Backend Connection

1. Select "BackendManager" GameObject
2. In Inspector, find `Backend Manager` component
3. Set **Backend URL**: `http://localhost:5000/api`
4. Check **Use Backend**: ✓

### Step 5: Test in Play Mode

1. Make sure the .NET backend is still running
2. Click **Play** button in Unity Editor
3. Check Console for any errors
4. You should see "Loaded player data" message if connection is successful

### Step 6: Test Controls

**Keyboard:**
- W/A/S/D or Arrow Keys: Move
- Space: Shoot
- Q: Missile
- E: Special Weapon
- Shift: Boost

---

## Testing the Connection

### Full Integration Test

1. **Start Backend:**
   ```bash
   cd Backend/SpaceShooterAPI
   dotnet run
   ```

2. **Run Unity:**
   - Open Unity project
   - Enter Play mode
   - Play for a minute
   - Destroy some enemies
   - Check Unity Console for save messages

3. **Verify Data Saved:**
   ```bash
   curl http://localhost:5000/api/player/{playerId}
   ```
   
   Should show updated score and stats.

4. **Check Leaderboard:**
   ```bash
   curl http://localhost:5000/api/leaderboard/top/10
   ```

---

## Building for Production

### Build Unity Game

#### For Windows:
1. File → Build Settings
2. Select "PC, Mac & Linux Standalone"
3. Target Platform: Windows
4. Architecture: x86_64
5. Click "Build"
6. Choose output folder

#### For Android:
1. File → Build Settings
2. Switch Platform to Android
3. Configure Player Settings:
   - Company Name
   - Product Name
   - Package Name: com.yourcompany.spaceshooter
4. Click "Build"

#### For iOS:
1. File → Build Settings
2. Switch Platform to iOS
3. Click "Build"
4. Open in Xcode and configure signing

### Deploy Backend

#### Deploy to Azure:

```bash
# Login to Azure
az login

# Create resource group
az group create --name SpaceShooterRG --location eastus

# Create App Service plan
az appservice plan create --name SpaceShooterPlan \
  --resource-group SpaceShooterRG --sku B1 --is-linux

# Create web app
az webapp create --resource-group SpaceShooterRG \
  --plan SpaceShooterPlan --name spaceshooter-api \
  --runtime "DOTNETCORE:8.0"

# Deploy
cd Backend/SpaceShooterAPI
dotnet publish -c Release
# Upload to Azure via Portal or CLI
```

#### Deploy to Docker:

```bash
cd Backend/SpaceShooterAPI

# Build image
docker build -t spaceshooter-api .

# Run container
docker run -d -p 5000:80 --name spaceshooter spaceshooter-api

# Or use docker-compose
docker-compose up -d
```

#### Update Unity Backend URL:

After deployment, update `BackendManager.cs`:
```csharp
private string backendUrl = "https://your-api-url.com/api";
```

---

## Troubleshooting

### Common Issues

#### Issue: "Cannot connect to backend"

**Solution:**
1. Verify backend is running: `curl http://localhost:5000/api/player/test`
2. Check firewall isn't blocking port 5000
3. Verify URL in BackendManager matches backend address
4. Check Unity Console for detailed error messages

#### Issue: "Database file is locked"

**Solution:**
1. Stop all running instances of the API
2. Delete `spaceshooter.db` file
3. Restart the API (database will be recreated)

#### Issue: "CORS error in Unity"

**Solution:**
1. Verify CORS is enabled in `Program.cs`
2. Check that origin is allowed (AllowAny)
3. Restart backend after changes

#### Issue: "Player not moving in Unity"

**Solution:**
1. Check that InputManager is attached to Player
2. Verify PlayerController is receiving input (add Debug.Log)
3. Check Rigidbody2D is set to Kinematic or Dynamic
4. Ensure no layers are blocking raycasts

#### Issue: "Enemies not spawning"

**Solution:**
1. Check GalaxyGenerator has enemy prefabs assigned
2. Verify prefabs have EnemyShip and EnemyAI components
3. Check spawn distance from player isn't too small
4. Look for errors in Console about missing components

#### Issue: "API returns 404 errors"

**Solution:**
1. Verify routes in controllers match request URLs
2. Check Swagger documentation for correct endpoint format
3. Ensure API is running on correct port
4. Verify HTTP vs HTTPS

### Performance Issues

**Unity Running Slowly:**
- Reduce star count in Starfield
- Use object pooling for projectiles
- Disable vsync in Edit → Project Settings → Quality
- Reduce particle effects complexity

**Backend Slow Response:**
- Add database indexes (already included)
- Implement caching for leaderboard
- Use async/await properly (already implemented)
- Consider upgrading database (SQLite → SQL Server)

### Getting Help

1. **Check Console/Logs:**
   - Unity: Window → General → Console
   - Backend: Terminal output where `dotnet run` is running

2. **Enable Detailed Logging:**
   ```csharp
   // In appsettings.Development.json
   "LogLevel": {
     "Default": "Debug",
     "Microsoft.EntityFrameworkCore": "Information"
   }
   ```

3. **Debug Mode:**
   - Unity: Use Debug.Log() statements
   - Backend: Use _logger.LogInformation()

---

## Next Steps

After successful setup:

1. **Customize Game:**
   - Design custom sprites for ships, enemies, asteroids
   - Add sound effects and music
   - Create more enemy types
   - Design additional sectors and bosses

2. **Extend Backend:**
   - Add authentication/authorization
   - Implement friend system
   - Add chat or social features
   - Create admin dashboard

3. **Add Features:**
   - Multiplayer co-op mode
   - Daily challenges
   - Shop system for upgrades
   - Seasonal events

4. **Polish:**
   - Add tutorials/onboarding
   - Improve UI/UX
   - Add more visual effects
   - Optimize performance

---

**Congratulations! Your Space Shooter Galaxy is ready to play! 🚀**

For more details, see the main README.md file.

