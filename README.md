# Jumpy Bird

A 2D side-scrolling bird game built with Unity, inspired by the classic Flappy Bird gameplay. Guide your bird through obstacles by clicking to make it jump, avoid the pipes, and try to achieve the highest score possible!

## 🎮 Game Overview

**Jumpy Bird** is a simple yet addictive 2D arcade game where players control a bird that must navigate through a series of pipe obstacles. The objective is to fly as far as possible while avoiding collisions with pipes or the ground.

### Key Features
- **Simple One-Click Controls**: Click to make the bird flap and gain altitude
- **Infinite Scrolling**: Continuous pipe generation with randomized heights
- **Score System**: Earn points by successfully passing through pipes
- **Animated Bird Character**: Smooth bird animation with flapping effects
- **Parallax Background**: Scrolling tree elements for depth
- **Main Menu System**: Clean menu interface with credits
- **Instant Restart**: Quick game restart on collision
- **WebGL Build Ready**: Optimized for web deployment

## 🕹️ How to Play

1. **Start the Game**: Launch from the main menu
2. **Control the Bird**: 
   - **Left Mouse Click**: Make the bird flap upward
   - **Gravity**: Bird automatically falls when not flapping
3. **Avoid Obstacles**: Navigate between the pipe gaps
4. **Score Points**: Each pipe pair you pass through increases your score
5. **Game Over**: Collision with pipes or ground restarts the game

## 🛠️ Technical Details

### Unity Version
- **Unity 2022.3 LTS** or compatible versions
- **Target Platform**: PC, Mac, Linux, WebGL

### Key Systems

#### 🎯 Core Gameplay Scripts

| Script | Purpose |
|--------|---------|
| `PlayerController.cs` | Handles bird movement, input detection, collision, and scoring |
| `PipeSpawner.cs` | Manages infinite pipe generation with randomized positioning |
| `Pipes.cs` | Controls individual pipe movement and destruction |
| `TreeScroll.cs` | Creates parallax scrolling background effect |
| `MainMenuScript.cs` | Manages menu navigation and scene transitions |

#### 🎨 Visual Systems
- **2D Sprite Animation**: Bird character with flapping animations
- **Universal Render Pipeline (URP)**: Enhanced 2D rendering
- **Sprite Sheets**: Optimized character animations
- **Prefab System**: Reusable pipe and background elements

#### 🎵 Input System
- **New Unity Input System**: Modern input handling
- **Mouse Input**: Primary control method
- **Cross-platform Support**: Ready for mobile adaptation

## 📁 Project Structure

```
Assets/
├── Scenes/
│   ├── MainMenu.unity      # Main menu scene
│   └── SampleScene.unity   # Gameplay scene
├── Scripts/
│   ├── PlayerController.cs # Bird control and game logic
│   ├── PipeSpawner.cs     # Obstacle generation
│   ├── Pipes.cs           # Individual pipe behavior
│   ├── TreeScroll.cs      # Background scrolling
│   └── MainMenuScript.cs  # Menu management
├── Game_Resources/
│   ├── Sprites/           # Bird, pipe, and background sprites
│   ├── Prefabs/           # Reusable game objects
│   └── Materials/         # Rendering materials
└── Settings/              # Project configuration
```

## 🚀 Getting Started

### Prerequisites
- Unity 2022.3 LTS or newer
- Git (for cloning the repository)

### Installation
1. **Clone the Repository**:
   ```bash
   git clone <repository-url>
   cd udemuUnityCourse
   ```

2. **Open in Unity**:
   - Launch Unity Hub
   - Click "Open" and select the project folder
   - Wait for Unity to import all assets

3. **Run the Game**:
   - Open the `MainMenu` scene
   - Press the Play button in Unity Editor
   - Or build for your target platform

### Building the Game

#### For WebGL (Browser):
1. Go to **File > Build Settings**
2. Select **WebGL** platform
3. Click **Switch Platform**
4. Click **Build** and select output folder
5. The `build/` folder contains the WebGL deployment files

#### For Desktop:
1. Go to **File > Build Settings**
2. Select **PC, Mac & Linux Standalone**
3. Choose your target platform
4. Click **Build** and select output location

## ⚙️ Configuration

### Gameplay Tuning
Adjust these parameters in the Unity Inspector:

**PlayerController.cs**:
- `Force`: Bird jump strength (default: varies)

**PipeSpawner.cs**:
- `spawnInterval`: Time between pipe spawns (default: 3.5f)
- `gap`: Size of the gap between pipes (default: 2.5f)
- `padding`: Distance from screen edges (default: 0.7f)

**Pipes.cs**:
- `speed`: Pipe movement speed (default: 2f)

**TreeScroll.cs**:
- `speed`: Background scrolling speed (default: 0.8f)

## 🎯 Game Design Features

### Difficulty Progression
- Consistent pipe spacing maintains steady difficulty
- Randomized pipe heights keep gameplay unpredictable
- Increasing speed could be added for progressive difficulty

### Visual Polish
- Smooth bird animations with click-responsive states
- Parallax scrolling creates depth illusion
- Clean UI with score display
- Immediate visual feedback on interactions

### Performance Optimization
- Object pooling for pipes (destroying off-screen objects)
- Efficient sprite rendering
- Minimal draw calls through sprite atlasing
- WebGL-optimized build settings

## 🐛 Known Issues & Limitations

- No high score persistence between sessions
- No sound effects or background music
- Limited mobile touch controls (mouse-only currently)
- Single difficulty level

## 🔄 Potential Improvements

### Short Term
- [ ] Add sound effects and background music
- [ ] Implement high score saving system
- [ ] Add mobile touch controls
- [ ] Include power-ups or special effects

### Long Term
- [ ] Multiple bird characters with different abilities
- [ ] Different environments/themes
- [ ] Progressive difficulty scaling
- [ ] Achievements system
- [ ] Online leaderboards

## 🤝 Contributing

This appears to be a learning project from a Unity course. If you'd like to contribute:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is part of a Unity course and is intended for educational purposes. Please check the specific course licensing terms for distribution rights.

## 📞 Contact

Project created as part of a Unity development course.

---

**Enjoy playing Jumpy Bird!** 🐦 Try to beat your high score and master the art of precise timing!