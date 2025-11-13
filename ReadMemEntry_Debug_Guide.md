# ReadMemEntry Mock Data - Inline Code for Debugger

## OPTION 1: Single line to add to Immediate Window or Watch
```csharp
// Paste this in your debugger Immediate Window when paused at a breakpoint:
account.Target.ReadmemContainer.Add(new ReadMemEntry { Identifier = "rm1", MemType = "int", Count = 2, OffsetToRead = new int[] { 0x100000, 0x00, -1, -1, -1, -1, -1, -1, -1, -1 } });
```

## OPTION 2: Multi-line for Immediate Window
```csharp
var entry = new ReadMemEntry();
entry.Identifier = "rm1";
entry.MemType = "int";
entry.Count = 2;
for(int i=0;i<10;i++) entry.OffsetToRead[i]=-1;
entry.OffsetToRead[0]=0x100000;
entry.OffsetToRead[1]=0x00;
account.Target.ReadmemContainer.Add(entry);
account.Target.ReadmemContainer.Count
```

## OPTION 3: Complete test method to add to your code
```csharp
public static void AddTestReadMemEntry(AutoAccount account)
{
    if (account?.Target?.ReadmemContainer == null)
    {
        Console.WriteLine("ERROR: account.Target.ReadmemContainer is null!");
        return;
    }

    // Clear existing (optional)
    // account.Target.ReadmemContainer.Clear();

    // Create test entry
    ReadMemEntry testEntry = new ReadMemEntry();
    
    // Set identifier (rm1 = player stats)
    testEntry.Identifier = "rm1";
    
    // Set memory type
    testEntry.MemType = "int";
    
    // Set count (number of offsets in pointer chain)
    testEntry.Count = 5;
    
    // Initialize offsets array
    for (int i = 0; i < 10; i++)
        testEntry.OffsetToRead[i] = -1;
    
    // Example offsets for game version 7-8 (REPLACE WITH YOUR REAL VALUES)
    testEntry.OffsetToRead[0] = 0x2BB94C;  // Base offset from ExeBase
    testEntry.OffsetToRead[1] = 0x00;      // +0 offset
    testEntry.OffsetToRead[2] = 0x18;      // +0x18 offset  
    testEntry.OffsetToRead[3] = 0x00;      // +0 offset
    testEntry.OffsetToRead[4] = 0x2760;    // +0x2760 final offset to HP
    
    // Add to container
    account.Target.ReadmemContainer.Add(testEntry);
    
    Console.WriteLine($"✓ Added test entry. Total entries: {account.Target.ReadmemContainer.Count}");
    Console.WriteLine($"  ID: {testEntry.Identifier}, Type: {testEntry.MemType}, Offsets: {testEntry.Count}");
}
```

## OPTION 4: Use existing parser
```csharp
// If AutoAccount.MyMemReadParseCN is available, use this format:
public static void ParseMockData(AutoAccount account)
{
    // Format: "version,versionNum,identifier,memtype,count,offset1,offset2,...,"
    string mockData = "1.0,7," +
                     "rm1,int,5,2BB94C,0,18,0,2760," +
                     "rm2,int,4,2BB94C,0,20,8,";
    
    AutoAccount.MyMemReadParseCN(mockData, account);
    
    Console.WriteLine($"Parsed {account.Target.ReadmemContainer.Count} entries");
}
```

## DEBUGGING CHECKLIST

Before calling `SmartClass.ReadMemory(account)`:

1. ✓ Check `account != null`
2. ✓ Check `account.Target != null`
3. ✓ Check `account.Target.ReadmemContainer != null`
4. ✓ Check `account.Target.ReadmemContainer.Count > 0`
5. ✓ Check `account.Target.ProcessID != 0`
6. ✓ Check `account.Target.ProcessHandle != IntPtr.Zero`
7. ✓ Check `account.Target.ExeBase` is set (usually 0x400000)

## VIEWING CURRENT CONTAINER CONTENTS

```csharp
// View in debugger immediate window:
account.Target.ReadmemContainer.Count

// View all entries:
for(int i=0; i<account.Target.ReadmemContainer.Count; i++) { 
    var e = account.Target.ReadmemContainer[i]; 
    Console.WriteLine($"{i}: {e.Identifier} - {e.MemType} - Count:{e.Count}"); 
}

// View specific entry offsets:
var entry = account.Target.ReadmemContainer[0];
for(int i=0; i<entry.Count; i++) { 
    Console.WriteLine($"Offset[{i}]: 0x{entry.OffsetToRead[i]:X}"); 
}
```

## UNDERSTANDING THE DATA STRUCTURE

```
ReadMemEntry {
    Identifier: "rm1", "rm2", "rm3", ... "rm40"  // Which data to read
    MemType: "int", "float", "string", "byte"     // Data type
    Count: 2-10                                    // Number of offsets
    OffsetToRead: int[10]                         // Pointer chain offsets
}

Example pointer chain for rm1 (Player HP):
ExeBase (0x400000) + OffsetToRead[0] (0x2BB94C) 
    → Read 4 bytes → Pointer1
    → Pointer1 + OffsetToRead[1] (0x00)
    → Read 4 bytes → Pointer2
    → Pointer2 + OffsetToRead[2] (0x18)
    → Read 4 bytes → Pointer3
    → Pointer3 + OffsetToRead[3] (0x00)
    → Read 4 bytes → Pointer4
    → Pointer4 + OffsetToRead[4] (0x2760)
    → Read 4 bytes → HP VALUE
```

## COMMON IDENTIFIERS (from analysis)

- rm1: Player stats (HP, MP, MaxHP, MaxMP, Level, Exp, Gold, etc.)
- rm2: Player ID
- rm5: Combat data
- rm7: Pet information
- rm9: Party data
- rm10: Inventory/Items
- rm11: Skills
- rm13: Player position (PosX, PosY)
- rm18: Target selection
- rm19: Map ID
- rm23: PK mode
- rm24: Guild data
- rm27: Scene transition
- rm31: Active pet
- rm39: Username
- rm40: Disconnect detection
