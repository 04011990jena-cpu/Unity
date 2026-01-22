# Whispers in the Dark - Unity Horror Game

A first-person psychological horror game built with Unity.

## Quick Start (3 Steps!)

### Step 1: Open in Unity
Open this folder (`TestProject`) in Unity Hub or Unity Editor (Unity 2020.3 or newer recommended).

### Step 2: Setup Game
When Unity opens, you'll see a popup asking to set up the game. Click "Yes, Set Up Now".

**Or manually:** Go to menu `Horror Game > Setup Complete Game`

### Step 3: Build and Play!
- **To Test:** Open `Assets/HorrorGame/Scenes/TitleScreen` and press Play
- **To Build:** Go to menu `Horror Game > Build Game (Windows/Mac/Linux)`

The built game will be in the `Builds/` folder.

---

## Game Controls

| Key | Action |
|-----|--------|
| WASD | Move |
| Mouse | Look around |
| Shift | Run |
| Ctrl/C | Crouch |
| E | Interact |
| F | Toggle flashlight |
| Escape | Pause menu |

---

## Story

You are **Dr. Emily Carter**, a paranormal investigator. Your sister Sarah disappeared while investigating Blackwood Manor five years ago. A mysterious letter has led you here to uncover the truth.

As you explore the decaying halls, you'll discover the dark history of the Blackwood family and the ancient evil they awakened. Collect notes, avoid the entity, and choose your fate.

**Features:**
- 4 Story Chapters
- 12 Collectible Notes
- Sanity & Health System
- Stalking Horror Entity
- Multiple Endings

---

## Customization

### Adding Your Own Content

**Add a new note:**
1. Create a GameObject with `CollectibleNote` script
2. Set the note ID, title, and content
3. Or use `noteObject.SetupFromDefaultStory("note_id")` with existing stories

**Add a jump scare:**
1. Create trigger zone with `JumpScare` script
2. Assign a scare object (hidden by default)
3. Configure trigger type and effects

**Add doors:**
1. Create door model with `Door` script
2. Set pivot point for rotation
3. Optionally add key requirements

### Expanding the Story

Edit `Scripts/Story/DefaultStory.cs` to add:
- New chapters
- New notes
- New endings

---

## Build Requirements

- Unity 2020.3 LTS or newer
- For Windows builds: Windows Build Support module
- For Mac builds: Mac Build Support module
- For Linux builds: Linux Build Support module

---

## Troubleshooting

**"Scenes not found" error:**
Run `Horror Game > Setup Complete Game` first.

**Player can't interact:**
Make sure objects have colliders and the correct layer.

**Enemy doesn't move:**
Bake the NavMesh (Window > AI > Navigation > Bake).

**No sound:**
Add AudioClips to the appropriate script fields in the Inspector.

---

## Credits

Game Template: Whispers in the Dark
Engine: Unity

Feel free to modify and use this template for your own projects!
