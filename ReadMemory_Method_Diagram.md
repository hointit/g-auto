# ReadMemory Method Documentation and Diagram

## Method Signature
```csharp
public static void ReadMemory(AutoAccount account)
```

**Location:** `SmartBot\SmartClass.cs` (Lines 3455-5437)  
**Class:** `SmartClass`  
**Type:** Public Static Method

---

## Overview
The `ReadMemory` method is a comprehensive memory reading function that reads game process memory to extract and update various player, game state, and entity information. It reads approximately 2000 lines of code and handles multiple memory reading operations based on different identifiers (rm1-rm40).

---

## High-Level Flow Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                    ReadMemory(account)                       │
└─────────────────────────────────────────────────────────────┘
                           │
                           ▼
        ┌──────────────────────────────────────┐
        │  Validate Process Handle & ID        │
        │  - Check ProcessID != 0              │
        │  - Check ProcessHandle != IntPtr.Zero│
        └──────────────────────────────────────┘
                           │
                           ▼
        ┌──────────────────────────────────────┐
        │  Loop through ReadmemContainer       │
        │  (For each ReadMemEntry)             │
        └──────────────────────────────────────┘
                           │
                           ▼
        ┌──────────────────────────────────────┐
        │  Filter & Validation Checks          │
        │  - Skip rm14                         │
        │  - Version-specific filters          │
        │  - Slow read flags                   │
        │  - Feature-specific conditions       │
        └──────────────────────────────────────┘
                           │
                           ▼
        ┌──────────────────────────────────────┐
        │  Read Base Address (Offset Chain)    │
        │  1. Read from ExeBase + Offset[0]    │
        │  2. Follow pointer chain (Offset[1..n])│
        │  3. Apply final offset               │
        └──────────────────────────────────────┘
                           │
                           ▼
        ┌──────────────────────────────────────┐
        │  Read Value by Type                  │
        │  - int (4 bytes)                     │
        │  - float (4 bytes)                   │
        │  - string (30 bytes)                 │
        │  - byte (1 byte)                     │
        └──────────────────────────────────────┘
                           │
                           ▼
        ┌──────────────────────────────────────┐
        │  Process by Identifier (Switch)      │
        │  - rm1: HP, MP, MaxHP, MaxMP, etc.   │
        │  - rm2: Player ID                    │
        │  - rm7: Pet information              │
        │  - rm9: Party data                   │
        │  - rm10: Items & inventory           │
        │  - rm11-rm40: Various game states    │
        └──────────────────────────────────────┘
                           │
                           ▼
        ┌──────────────────────────────────────┐
        │  Update Account Object Properties    │
        │  - account.Myself.*                  │
        │  - account.MyPet.*                   │
        │  - account.MyParty.*                 │
        │  - account.MyBag.*                   │
        └──────────────────────────────────────┘
```

---

## Detailed Process Flow

### 1. Initial Validation
```
IF ProcessID == 0 OR ProcessHandle == IntPtr.Zero
    RETURN (Exit method)
```

### 2. Main Loop Structure
```
FOR each ReadMemEntry in account.Target.ReadmemContainer
    ├─ Get identifier (rm1, rm2, ... rm40)
    ├─ Get versionNum
    │
    ├─ Apply Filters
    │  ├─ Skip rm14 entirely
    │  ├─ Version 3 specific: skip rm17, rm24, rm39
    │  ├─ Slow3000Read flag check
    │  ├─ Slow1MinRead flag check
    │  └─ Feature-specific conditions (PK, Party, Pet, etc.)
    │
    ├─ Read Memory Operation
    │  ├─ Initialize variables (tempIntValue, myref1-4, mybase1, etc.)
    │  ├─ Calculate base address: ExeBase + Offset[0]
    │  ├─ Read base pointer (4 bytes via ReadProcessMemory)
    │  │
    │  ├─ Follow Pointer Chain
    │  │  FOR i = 1 to Count-2
    │  │      Read 4 bytes at (baseAddress + Offset[i])
    │  │      Update baseAddress with read value
    │  │      IF baseAddress == 0: BREAK
    │  │
    │  ├─ Apply Final Offset: baseAddress + Offset[Count-1]
    │  │
    │  └─ Read Value by MemType
    │     ├─ IF "int": Read 4 bytes → tempIntValue
    │     ├─ IF "float": Read 4 bytes → convert to float
    │     ├─ IF "string": Read 30 bytes → convert to string
    │     └─ IF "byte": Read 1 byte → num3
    │
    └─ Process Based on Identifier (Switch Statement)
```

---

## Memory Reading Identifiers (rm1-rm40)

### Core Player Data
- **rm1**: Player stats (HP, MP, MaxHP, MaxMP, Rage, Level, Exp, Gold, Horse, Menpai, Gender, Skill points, etc.)
- **rm2**: Player ID
- **rm13**: Player position (PosX, PosY)
- **rm27**: Scene transition state (isSceneTrans)
- **rm39**: Username

### Inventory & Items
- **rm10**: Main bag items, equipment, and inventory management
  - Reads 120+ item slots
  - Stores item details (ID, count, lock status, type, level, etc.)

### Pet System
- **rm7**: Pet information
  - All pets data (up to 10 pets)
  - Pet stats (HP, MP, Level, Exp, etc.)
  - Pet names and IDs
- **rm31**: Active pet details
- **rm32**: Pet-related extended data

### Party System
- **rm9**: Party member data
  - Party member count
  - Member positions, HP, MP
  - Member names and IDs

### Skills & Combat
- **rm11**: Skill data
  - 25 skill slots
  - Skill IDs, levels, cooldowns
- **rm18**: Target selection
- **rm19**: Map ID
- **rm23**: PK mode/state
- **rm5**: Combat-related data

### Quest & NPCs
- **rm22**: Quest/Mission data (Nhiem Vu)
- **rm24**: Guild/Faction data (Quan Doan)
- **rm25**, **rm26**, **rm28**: Various quest states
- **rm30**: NPC interaction data

### UI & Interface
- **rm33**: Interface/UI state
- **rm34**: Additional UI elements
- **rm40**: Disconnect box detection (for auto-reconnect)

---

## Version-Specific Memory Offsets

The method handles multiple game versions (1-8), with different memory offsets for each:

```
VERSION 1-2: Legacy offsets
VERSION 3:   Specific offset structure
VERSION 4:   Modified offsets
VERSION 5-6: Similar structure
VERSION 7-8: Latest version offsets
VERSION 356: Special case (specific game build)
```

### Example Offset Patterns (for rm1 - HP reading):
```
Version 1-2: baseAddress + 10032
Version 3:   baseAddress + 1752
Version 4:   baseAddress + 2468
Version 5-6: baseAddress + 9304
Version 7-8: baseAddress + 10080
Version 356: baseAddress + 10080
```

---

## Flag-Based Reading Optimization

### Slow3000Read Flag
When enabled, reads extended data:
- MaxHP, MaxMP
- Additional player stats
- Extended inventory information

### Slow1000Read Flag
When enabled, reads:
- Rage/Energy
- Guild information (BangID, DongMinhID)
- Level and experience

### Slow1MinRead Flag
Controls reading frequency for username (rm39) and other infrequent data.

---

## Key Helper Methods Called

1. **MyDLL.ReadProcessMemory()** - Core Windows API wrapper
   - Reads memory from target process
   - Parameters: ProcessHandle, Address, Buffer, ByteCount, BytesRead

2. **SmartClass.ReadMyValueInt()** - Reads integer value
3. **SmartClass.ReadMyValueFloat()** - Reads float value
4. **SmartClass.ReadMyValueString()** - Reads string value
5. **SmartClass.Reset30()** - Resets 30-byte buffer
6. **BitConverter.ToSingle()** - Converts bytes to float
7. **BitConverter.ToString()** - Converts bytes to string

---

## Memory Reading Pattern

### Standard Pointer Chain Resolution
```
1. BaseAddress = ExeBase + Offset[0]
2. Read 4 bytes at BaseAddress → Pointer1
3. Pointer2 = Pointer1 + Offset[1]
4. Read 4 bytes at Pointer2 → Pointer3
5. ... (continue for all offsets)
6. FinalAddress = LastPointer + Offset[n]
7. Read value at FinalAddress based on type
```

### Byte Construction (Little-Endian)
```csharp
int value = buffer[0] | 
            buffer[1] << 8 | 
            buffer[2] << 16 | 
            buffer[3] << 24;
```

---

## Data Flow for rm1 (Player Stats) Example

```
┌────────────────────────────────────────────────────┐
│ rm1: Read Player Basic Stats                       │
└────────────────────────────────────────────────────┘
           │
           ▼
    ┌─────────────┐
    │ Read HP     │ → account.Myself.HP
    └─────────────┘
           │
           ▼
    ┌─────────────┐
    │ Read MP     │ → account.Myself.MP
    └─────────────┘
           │
           ▼
    IF Slow3000Read:
    ┌─────────────┐
    │ Read MaxHP  │ → account.Myself.MaxHP
    └─────────────┘
    ┌─────────────┐
    │ Read MaxMP  │ → account.Myself.MaxMP
    └─────────────┘
           │
           ▼
    IF Slow1000Read:
    ┌─────────────┐
    │ Read Rage   │ → account.Myself.Rage
    └─────────────┘
    ┌─────────────┐
    │ Read BangID │ → account.Myself.BangID
    └─────────────┘
    ┌─────────────┐
    │ Read Level  │ → account.Myself.Level
    └─────────────┘
    ┌─────────────┐
    │ Read Exp    │ → account.Myself.CurentExp
    └─────────────┘
    ┌─────────────┐
    │ Read Gold   │ → account.Myself.CurrentGold
    └─────────────┘
           │
           ▼
    ┌──────────────────┐
    │ Read HorseType   │ → account.Myself.HorseType
    └──────────────────┘
    ┌──────────────────┐
    │ Read Menpai      │ → account.Myself.Menpai
    └──────────────────┘
           │
           ▼
    IF Slow3000Read:
    ┌──────────────────┐
    │ Read Gender      │ → account.Myself.Gender
    └──────────────────┘
    ┌──────────────────┐
    │ Read Skill Points│ → account.Myself.SkillPoint
    └──────────────────┘
    └── (Additional stats...)
```

---

## Error Handling & Validation

### Validation Checks Throughout:
1. **Process validation** - ProcessID and ProcessHandle
2. **Null checks** - account.Myself, account.MyPet, account.MyParty
3. **Zero pointer checks** - lpBaseAddress validation at each step
4. **Bytes read validation** - lpNumberOfBytesRead > 0
5. **Value range checks** - Specific value validations for game states
6. **Scene transition check** - Resets player ID if in transition

### Special Conditions:
- **rm24**: Guild data - only read if not Ngami faction or within time stamp
- **rm23**: PK mode - only if PK feature enabled (cboxPKTuVe)
- **rm29**: Password level 2 - only if password set
- **rm31**: Pet data - only if pet system active
- **rm40**: Disconnect detection - handles auto-reconnect timing

---

## Performance Considerations

1. **Optimized Reading Flags**:
   - Slow3000Read: Less frequent, detailed data
   - Slow1000Read: Medium frequency data
   - Slow1MinRead: Rare reads (username, etc.)

2. **Early Exit Conditions**:
   - Skip unnecessary identifiers
   - Break pointer chains on null pointers
   - Version-specific filtering

3. **Buffer Reuse**:
   - account.Target.tempBuffer reused for all reads
   - Reset operations between reads

---

## Dependencies

### External Classes/Structures:
- **AutoAccount** - Main account object
- **ReadMemEntry** - Memory reading configuration
- **MyDLL** - Windows API wrapper (ReadProcessMemory)
- **AllEnums.Menpais** - Faction enumeration
- **GA** - Global application utilities

### Account Sub-Objects Updated:
- **account.Myself** - Player data
- **account.MyPet** - Pet information
- **account.MyParty** - Party data
- **account.MyBag** - Inventory/items
- **account.Target** - Target/enemy data
- **account.MyFlag** - Status flags
- **account.Settings** - User settings reference

---

## Security & Anti-Cheat Considerations

This method performs external memory reading from a game process, which is typically detected by anti-cheat systems. The implementation:
- Uses Windows API (ReadProcessMemory)
- Accesses game process memory directly
- Follows complex pointer chains
- Reads game state data

**Note**: This is typically used for game automation/botting purposes.

---

## Summary

The `ReadMemory` method is a comprehensive, version-aware memory reading system that:
1. Validates process handles
2. Iterates through configured memory entries
3. Follows multi-level pointer chains
4. Reads typed values from memory
5. Updates account object with game state
6. Handles 40+ different data identifiers
7. Adapts to 8+ game versions with different memory layouts
8. Implements performance optimizations via reading flags
9. Validates data at multiple levels
10. Manages approximately 2000 lines of memory reading logic

The method is central to the game automation system, providing real-time access to player stats, inventory, pets, party, skills, quests, and UI states.
