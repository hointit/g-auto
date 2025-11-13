# ReadmemContainer Investigation Summary

## Problem
When debugging `ReadMemory()`, the `account.Target.ReadmemContainer` is empty, so the main loop doesn't execute and no memory is read.

## Root Cause
The `ReadmemContainer` is populated by the `AutoAccount.MyMemReadParseCN()` method, which is called during the initialization/injection process. If this hasn't been called or the data string is empty, the container remains empty.

---

## How ReadmemContainer is Populated

### Location of Population Code
- **File**: `SmartBot\AutoAccount.cs`
- **Method**: `MyMemReadParseCN(string rmstring, AutoAccount account)` (line 30743)
- **Called from**: Line 30715 in the same file

### Data Source
The data comes from a comma-separated string with this format:
```
"version,versionNum,id1,type1,count1,offset1,offset2,...,id2,type2,count2,..."
```

Example:
```
"1.0,7,rm1,int,5,2BB94C,0,18,0,2760,rm2,int,4,2BB94C,0,20,8,"
```

### Parsing Logic
```csharp
public static void MyMemReadParseCN(string rmstring, AutoAccount account)
{
    List<string> stringList = new List<string>(rmstring.Split(','));
    int index1 = 2;  // Skip version and versionNum
    
    while (index1 < stringList.Count - 1)
    {
        ReadMemEntry readMemEntry = new ReadMemEntry();
        
        // Initialize offsets to -1
        for (int index2 = 0; index2 < 10; ++index2)
            readMemEntry.OffsetToRead[index2] = -1;
        
        // Parse entry data
        readMemEntry.Identifier = stringList[index1];       // "rm1"
        readMemEntry.MemType = stringList[index1 + 1];      // "int"
        readMemEntry.Count = byte.Parse(stringList[index1 + 2]); // 5
        
        // Parse offsets (hexadecimal strings)
        for (int index3 = index1 + 3; index3 < index1 + Count + 3; ++index3)
            readMemEntry.OffsetToRead[...] = Convert.ToInt32(stringList[index3], 16);
        
        // Add to container
        account.Target.ReadmemContainer.Add(readMemEntry);
        
        // Move to next entry
        index1 += Count + 3;
    }
}
```

---

## ReadMemEntry Structure

```csharp
public class ReadMemEntry
{
    public byte Count;                    // Number of offsets (2-10)
    public int[] OffsetToRead = new int[10];  // Pointer chain offsets
    public string MemType = "";           // "int", "float", "string", "byte"
    public string Identifier = "";        // "rm1", "rm2", ... "rm40"
}
```

---

## Solution: Mock Data for Testing

I've created **3 files** to help you test:

### 1. **MockReadMemEntry_Example.cs** (Comprehensive)
- Multiple examples of creating ReadMemEntry objects
- Helper methods for adding mock data
- Display/debugging utilities
- Full documentation

### 2. **QuickMockTest.cs** (Quick Testing)
- Simple test methods
- String parsing examples
- Instructions for finding real offsets

### 3. **ReadMemEntry_Debug_Guide.md** (Reference)
- Debugger immediate window commands
- Inline code snippets
- Data structure explanation
- Common identifiers list

---

## Quick Start: Add Mock Data

### Method 1: Single Line (Debugger Immediate Window)
```csharp
account.Target.ReadmemContainer.Add(new ReadMemEntry { Identifier = "rm1", MemType = "int", Count = 2, OffsetToRead = new int[] { 0x100000, 0x00, -1, -1, -1, -1, -1, -1, -1, -1 } });
```

### Method 2: Manual Code
```csharp
ReadMemEntry mockEntry = new ReadMemEntry();
mockEntry.Identifier = "rm1";
mockEntry.MemType = "int";
mockEntry.Count = 2;
for (int i = 0; i < 10; i++)
    mockEntry.OffsetToRead[i] = -1;
mockEntry.OffsetToRead[0] = 0x100000;
mockEntry.OffsetToRead[1] = 0x00;
account.Target.ReadmemContainer.Add(mockEntry);
```

### Method 3: Use Existing Parser
```csharp
string mockData = "1.0,7,rm1,int,2,100000,0,";
AutoAccount.MyMemReadParseCN(mockData, account);
```

---

## Verification Before Testing

Before calling `ReadMemory()`, verify these conditions:

```csharp
// Check prerequisites
Console.WriteLine($"Account: {account != null}");
Console.WriteLine($"Target: {account.Target != null}");
Console.WriteLine($"Container: {account.Target.ReadmemContainer != null}");
Console.WriteLine($"Container Count: {account.Target.ReadmemContainer.Count}");
Console.WriteLine($"ProcessID: {account.Target.ProcessID}");
Console.WriteLine($"ProcessHandle: {account.Target.ProcessHandle}");
Console.WriteLine($"ExeBase: 0x{account.Target.ExeBase:X}");

// View entries
for (int i = 0; i < account.Target.ReadmemContainer.Count; i++)
{
    var entry = account.Target.ReadmemContainer[i];
    Console.WriteLine($"[{i}] {entry.Identifier} ({entry.MemType}) - {entry.Count} offsets");
}
```

---

## Understanding Pointer Chains

When ReadMemory processes an entry with `Count = 5`:

1. **Step 1**: `baseAddr = ExeBase + OffsetToRead[0]`
2. **Step 2**: Read 4 bytes at `baseAddr` → `pointer1`
3. **Step 3**: `addr2 = pointer1 + OffsetToRead[1]`
4. **Step 4**: Read 4 bytes at `addr2` → `pointer2`
5. **Step 5**: `addr3 = pointer2 + OffsetToRead[2]`
6. **Step 6**: Read 4 bytes at `addr3` → `pointer3`
7. **Step 7**: `addr4 = pointer3 + OffsetToRead[3]`
8. **Step 8**: Read 4 bytes at `addr4` → `pointer4`
9. **Step 9**: `finalAddr = pointer4 + OffsetToRead[4]`
10. **Step 10**: Read value at `finalAddr` based on `MemType`

---

## Common Identifiers Reference

| ID | Purpose | Type | Data Read |
|----|---------|------|-----------|
| rm1 | Player Stats | int | HP, MP, MaxHP, MaxMP, Level, Exp, Gold, etc. |
| rm2 | Player ID | int | Character ID |
| rm7 | Pet Info | mixed | Pet stats, names, IDs (up to 10 pets) |
| rm9 | Party Data | mixed | Party members, HP, MP, positions |
| rm10 | Inventory | mixed | 120+ item slots, equipment |
| rm11 | Skills | mixed | 25 skill slots, IDs, levels, cooldowns |
| rm13 | Position | float | PosX, PosY coordinates |
| rm19 | Map ID | int | Current map/zone |
| rm23 | PK Mode | int | PK state |
| rm27 | Scene Trans | int | Transition state (0/1) |
| rm39 | Username | string | Player username |
| rm40 | Disconnect | int | Disconnect detection (auto-reconnect) |

---

## Next Steps

1. **Choose a mock method** from the files I created
2. **Add mock data** to `account.Target.ReadmemContainer`
3. **Verify** the container has entries
4. **Step through** `ReadMemory()` in debugger
5. **Observe** how it processes each entry

Even with dummy offsets, you can now trace the logic flow and understand how the method works!

---

## Files Created

1. ✅ `MockReadMemEntry_Example.cs` - Comprehensive mock data examples
2. ✅ `QuickMockTest.cs` - Quick test methods
3. ✅ `ReadMemEntry_Debug_Guide.md` - Debugging reference
4. ✅ `ReadMemory_Method_Diagram.md` - Original method documentation
5. ✅ `ReadmemContainer_Investigation_Summary.md` - This file

All files are in: `G:\GAuto_Auto_None\`
