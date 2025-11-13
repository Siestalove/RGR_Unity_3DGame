# Changelog

All notable changes to the Coin Collector project will be documented in this file.

## [1.0.0] - 2024-11-13

### Added
- Initial project structure
- Core gameplay scripts:
  - PlayerMovement.cs - Character controller with movement and jump
  - Coin.cs - Collectible coins with rotation animation
  - Portal.cs - Level transition system
  - GameManager.cs - Game state and UI management
  - CameraFollow.cs - 3rd person camera system
- Editor tools:
  - GameSetupHelper.cs - Quick setup menu in Unity Editor
- Scene structure:
  - Level_01.unity - First level template
  - Level_02.unity - Second level template
- Project organization:
  - Scripts folder for all game logic
  - Prefabs folder for reusable objects
  - Materials folder for visual assets
  - Audio folder for sound effects
  - Editor folder for editor extensions
- Documentation:
  - README.md - English project overview
  - README_RU.md - Russian documentation
  - SETUP_INSTRUCTIONS.md - Detailed setup guide
  - DEVELOPMENT_TIPS.md - Development best practices
  - CHANGELOG.md - Version history
- Configuration:
  - TagManager with Player and Coin tags
  - EditorBuildSettings with both levels
  - Proper .gitignore for Unity projects
  - Meta files for all assets

### Features Implemented
- ✅ Player movement (WASD/Arrows)
- ✅ Jump mechanics (Space)
- ✅ Coin collection system
- ✅ UI coin counter
- ✅ Level transition portals
- ✅ Camera follow system
- ✅ Game state management

### Technical
- Unity 6000.2.12f1 compatibility
- URP (Universal Render Pipeline) support
- Input System integration ready
- TextMeshPro for UI
- CharacterController-based movement
- Scene management system

### Documentation
- Comprehensive Russian documentation
- Step-by-step setup instructions
- Development tips and best practices
- Common issues and solutions
- Visual customization guide

## [Upcoming]

### Planned Features
- Sound effects (coin pickup, portal, jump)
- Particle effects for coin collection
- Level completion screen
- Timer system
- Lives/health system
- More complex level designs
- Mobile platform support

### Known Issues
- Scenes require manual setup in Unity Editor (by design)
- Prefabs need to be created manually
- Materials need to be assigned

---

**Note:** This is an educational project. Features and documentation may be updated based on learning objectives.
