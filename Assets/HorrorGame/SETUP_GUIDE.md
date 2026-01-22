# Whispers in the Dark - Horror Game Setup Guide

## Overview

This is a first-person psychological horror game where you play as Dr. Emily Carter investigating the abandoned Blackwood Manor. The game features:

- First-person exploration and interaction
- Story told through collectible notes
- Sanity and health system
- Flashlight with battery management
- Stalking horror entity
- Jump scares and atmospheric effects
- Multiple endings

## Quick Start Setup

### Step 1: Create Scenes

Create two scenes in Unity:
1. `TitleScreen` - Main menu scene
2. `MainGame` - The actual game scene

Add both to Build Settings (File > Build Settings).

### Step 2: Set Up Title Screen Scene

1. Create a Canvas (UI > Canvas)
2. Add the `TitleScreenManager` script to an empty GameObject
3. Create UI elements:
   - Title Text ("WHISPERS IN THE DARK")
   - Buttons: New Game, Continue, Options, Credits, Quit
   - Panels for Options and Credits
   - Loading panel with progress bar
   - Fade overlay (black Image covering screen)

4. Wire up the UI elements in the TitleScreenManager inspector

### Step 3: Set Up Main Game Scene

#### Player Setup
1. Create empty GameObject named "Player"
2. Add components:
   - `CharacterController`
   - `FirstPersonController`
   - `PlayerHealth`
   - `PlayerInventory`
   - `Flashlight`
3. Tag it as "Player"
4. Create child camera and assign to FirstPersonController

#### Game Managers
1. Create "GameManager" GameObject with:
   - `HorrorGameManager`
   - `AmbientHorror`
2. Create "UIManager" GameObject with:
   - `GameUI`
   - Canvas with all HUD elements

#### Environment
1. Create your manor environment with:
   - Rooms and corridors
   - NavMesh for AI navigation (Window > AI > Navigation)
   - Lighting (preferably dark with spotlights)

## Detailed Component Setup

### First Person Controller Settings

```
Movement:
- Walk Speed: 3
- Run Speed: 6
- Crouch Speed: 1.5
- Jump Height: 1

Look:
- Mouse Sensitivity: 2
- Max Look Angle: 85

Interaction:
- Interaction Range: 2
- Interaction Layer: Create "Interactable" layer
```

### Creating Interactable Objects

#### Doors
1. Create door model
2. Add `Door` script
3. Set pivot point for rotation
4. Configure locked/unlocked state
5. Add Collider and set layer to "Interactable"

#### Collectible Notes
1. Create note object (paper model or sprite)
2. Add `CollectibleNote` script
3. Set note ID, title, and content
4. Add Collider and set layer to "Interactable"

Use the default story content:
```csharp
noteObject.SetupFromDefaultStory("note_welcome");
```

Available note IDs:
- `note_welcome` - Anonymous letter
- `note_newspaper` - Newspaper clipping
- `note_edmund_journal_1` - First journal entry
- `note_edmund_journal_2` - Later journal entry
- `note_servant_diary` - Servant's diary
- `note_margaret_letter` - Unsent letter
- `note_ritual_page` - Ritual instructions
- `note_sarah_recording_1` - Sarah's audio log
- `note_sarah_recording_2` - Sarah's final recording
- `note_photo` - Faded photograph
- `note_final_truth` - Unbinding incantation
- `note_sarahs_message` - Wall message

#### Pickup Items
1. Create item model
2. Add `PickupItem` script
3. Set item type (Key, Flashlight, Battery, HealthKit, etc.)
4. Configure effects (health restore, sanity restore)

#### Hiding Spots
1. Create hiding location (wardrobe, under bed, etc.)
2. Add `HidingSpot` script
3. Set hide and exit positions
4. Add Collider trigger

### Horror Entity Setup

1. Create enemy model (humanoid shadow figure)
2. Add NavMeshAgent
3. Add `HorrorEntity` script
4. Configure:
   - Patrol points (create empty GameObjects)
   - Detection ranges
   - Speeds
   - Audio clips

### Creating Jump Scares

1. Create trigger zone (Collider with IsTrigger)
2. Add `JumpScare` script
3. Create scare object (scary face, shadow figure)
4. Configure trigger type and effects

### Flickering Lights

1. Select a Light object
2. Add `FlickeringLight` script
3. Choose flicker pattern
4. Configure intensity range

### Story Triggers

1. Create trigger zone
2. Add `StoryTrigger` script
3. Set event ID and conditions
4. Configure actions (advance chapter, activate objects, etc.)

## UI Setup

### Game HUD Canvas Structure

```
Canvas (GameUI)
├── HUD Panel
│   ├── Crosshair (Image)
│   ├── Interaction Prompt (Text)
│   ├── Stamina Bar (Slider)
│   ├── Health Bar (Slider)
│   ├── Sanity Bar (Slider)
│   └── Battery Bar (Slider)
├── Message Text
├── Note Panel
│   ├── Note Title
│   ├── Note Content
│   ├── Note Image
│   └── Close Button
├── Chapter Panel
│   ├── Chapter Title
│   └── Chapter Subtitle
├── Pause Panel
│   ├── Resume Button
│   ├── Options Button
│   ├── Main Menu Button
│   └── Quit Button
├── Game Over Panel
│   ├── Game Over Text
│   ├── Restart Button
│   └── Main Menu Button
├── Fade Overlay (Black Image)
├── Flash Overlay (White Image)
├── Vignette Overlay (Vignette Image)
└── Blood Overlay (Red Image)
```

## Story Progression

### Chapter System

The game has 4 chapters:
1. **The Arrival** - Explore the manor entrance
2. **The Blackwood Legacy** - Discover the family's dark past
3. **The Entity** - The monster begins hunting
4. **Escape or Embrace** - The final confrontation

Chapters advance when required notes are collected or events are triggered.

### Implementing Story Flow

1. Place notes throughout the manor
2. Create story triggers at key locations
3. Set `requiredNotes` and `requiredEvent` conditions
4. Use `advanceChapter` action when appropriate

### Endings

- **Good Ending**: Complete the banishment ritual
- **Bad Ending**: Die or fail the ritual

Trigger endings with:
```csharp
HorrorGameManager.Instance.TriggerEvent("ending_good");
// or
HorrorGameManager.Instance.TriggerEvent("ending_bad");
```

## Audio Requirements

### Recommended Audio Clips

**Ambient:**
- Normal ambience (wind, creaking)
- Scary ambience (whispers, distant sounds)

**Player:**
- Footsteps (multiple variations)
- Normal/heavy/scared breathing

**Horror:**
- Jump scare stinger
- Entity sounds
- Chase music
- Whispers

**Interaction:**
- Door open/close/locked
- Paper rustling
- Item pickup
- Flashlight click

## Recommended Settings

### Quality Settings
- Shadows: Soft Shadows
- Shadow Distance: 40
- Shadow Cascades: 4

### Lighting
- Use Baked or Mixed lighting
- Keep real-time lights minimal
- Low ambient light
- Fog for atmosphere

### Post-Processing (if using)
- Vignette
- Color grading (desaturated, cold)
- Grain
- Chromatic aberration (subtle)

## Testing Checklist

- [ ] Player movement and looking
- [ ] Interaction system
- [ ] All doors work
- [ ] Notes display correctly
- [ ] Inventory system
- [ ] Flashlight on/off and battery drain
- [ ] Enemy patrol and chase
- [ ] Jump scares trigger
- [ ] Sanity system
- [ ] Health system
- [ ] Chapter transitions
- [ ] Save/Load system
- [ ] Pause menu
- [ ] Game over screen
- [ ] Both endings

## Troubleshooting

**Player can't interact with objects:**
- Check object layer is "Interactable"
- Verify interaction layer mask on FirstPersonController
- Ensure object has Collider

**Enemy doesn't move:**
- Bake NavMesh
- Check NavMeshAgent is enabled
- Verify patrol points are set

**Notes don't show:**
- Check GameUI instance exists
- Verify note panel references

**Game doesn't save:**
- Check PlayerPrefs permissions
- Verify HorrorGameManager exists

## Credits

Game Template created for Unity Horror Game
Story: "Whispers in the Dark"

Feel free to modify and expand upon this template!
