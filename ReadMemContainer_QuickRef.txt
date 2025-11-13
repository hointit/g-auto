╔══════════════════════════════════════════════════════════════════════════════╗
║                    READMEMCONTAINER QUICK REFERENCE                          ║
╚══════════════════════════════════════════════════════════════════════════════╝

█ PASTE IN DEBUGGER IMMEDIATE WINDOW (Breakpoint before ReadMemory call)
══════════════════════════════════════════════════════════════════════════════

// Add single test entry (rm1 - Player HP)
account.Target.ReadmemContainer.Add(new ReadMemEntry { Identifier = "rm1", MemType = "int", Count = 2, OffsetToRead = new int[] { 0x100000, 0x00, -1, -1, -1, -1, -1, -1, -1, -1 } })

// Check count
account.Target.ReadmemContainer.Count

// View all entries
for(int i=0; i<account.Target.ReadmemContainer.Count; i++) { var e = account.Target.ReadmemContainer[i]; System.Diagnostics.Debug.WriteLine($"{i}: {e.Identifier} - {e.MemType} - Count:{e.Count}"); }


█ ADD TO YOUR CODE (Method to call before debugging)
══════════════════════════════════════════════════════════════════════════════

public void AddMockReadMemData(AutoAccount account)
{
    if (account?.Target == null) return;
    
    // Clear existing
    account.Target.ReadmemContainer.Clear();
    
    // Add rm1 (Player HP/MP/Stats)
    var rm1 = new ReadMemEntry();
    rm1.Identifier = "rm1";
    rm1.MemType = "int";
    rm1.Count = 2;
    for (int i = 0; i < 10; i++) rm1.OffsetToRead[i] = -1;
    rm1.OffsetToRead[0] = 0x100000;  // Replace with real offset
    rm1.OffsetToRead[1] = 0x00;
    account.Target.ReadmemContainer.Add(rm1);
    
    // Add rm2 (Player ID)
    var rm2 = new ReadMemEntry();
    rm2.Identifier = "rm2";
    rm2.MemType = "int";
    rm2.Count = 2;
    for (int i = 0; i < 10; i++) rm2.OffsetToRead[i] = -1;
    rm2.OffsetToRead[0] = 0x100000;  // Replace with real offset
    rm2.OffsetToRead[1] = 0x20;
    account.Target.ReadmemContainer.Add(rm2);
}

// Usage:
AddMockReadMemData(account);
SmartClass.ReadMemory(account);


█ USE EXISTING PARSER
══════════════════════════════════════════════════════════════════════════════

// Format: "version,versionNum,id,type,count,offset1,offset2,...,"
string mockData = "1.0,7,rm1,int,2,100000,0,rm2,int,2,100000,20,";
AutoAccount.MyMemReadParseCN(mockData, account);


█ READMEMENTRY STRUCTURE
══════════════════════════════════════════════════════════════════════════════

ReadMemEntry {
    string Identifier;        // "rm1" to "rm40"
    string MemType;           // "int", "float", "string", "byte"
    byte Count;               // 2-10 (number of offsets)
    int[] OffsetToRead;       // [10] array (rest should be -1)
}


█ COMMON IDENTIFIERS
══════════════════════════════════════════════════════════════════════════════

rm1  → Player HP, MP, MaxHP, MaxMP, Level, Exp, Gold, Horse, Menpai
rm2  → Player ID
rm7  → Pet information (all pets, stats, names)
rm9  → Party data (members, HP, MP, positions)
rm10 → Inventory (120+ items, equipment)
rm11 → Skills (25 slots, IDs, levels, cooldowns)
rm13 → Player position (PosX, PosY) - FLOAT type
rm19 → Map ID
rm27 → Scene transition state
rm39 → Username - STRING type
rm40 → Disconnect detection


█ MEMORY TYPE EXAMPLES
══════════════════════════════════════════════════════════════════════════════

INT     → rm1, rm2, rm7, rm9, rm10, rm11, rm19, rm27, rm40
FLOAT   → rm13 (position)
STRING  → rm39 (username)
BYTE    → (rare, used for flags)


█ POINTER CHAIN EXAMPLE
══════════════════════════════════════════════════════════════════════════════

Given: Count = 5, OffsetToRead = [0x2BB94C, 0x00, 0x18, 0x00, 0x2760]

Step 1: addr = ExeBase (0x400000) + 0x2BB94C = 0x6BB94C
Step 2: Read 4 bytes at 0x6BB94C → pointer1
Step 3: addr = pointer1 + 0x00
Step 4: Read 4 bytes → pointer2
Step 5: addr = pointer2 + 0x18
Step 6: Read 4 bytes → pointer3
Step 7: addr = pointer3 + 0x00
Step 8: Read 4 bytes → pointer4
Step 9: finalAddr = pointer4 + 0x2760
Step 10: Read 4 bytes at finalAddr → HP VALUE


█ PREREQUISITES BEFORE READMEMORY()
══════════════════════════════════════════════════════════════════════════════

✓ account != null
✓ account.Target != null
✓ account.Target.ReadmemContainer != null
✓ account.Target.ReadmemContainer.Count > 0
✓ account.Target.ProcessID != 0
✓ account.Target.ProcessHandle != IntPtr.Zero
✓ account.Target.ExeBase is set (usually 0x400000)


█ VERIFICATION CODE
══════════════════════════════════════════════════════════════════════════════

// Before calling ReadMemory:
if (account?.Target?.ReadmemContainer == null)
{
    Console.WriteLine("ERROR: Container is null!");
    return;
}

if (account.Target.ReadmemContainer.Count == 0)
{
    Console.WriteLine("WARNING: Container is empty!");
    // Add mock data here
}

Console.WriteLine($"Container has {account.Target.ReadmemContainer.Count} entries");
Console.WriteLine($"ProcessID: {account.Target.ProcessID}");
Console.WriteLine($"ProcessHandle: {account.Target.ProcessHandle}");


█ WHERE READMEMCONTAINER IS POPULATED (NORMALLY)
══════════════════════════════════════════════════════════════════════════════

File:   SmartBot\AutoAccount.cs
Method: MyMemReadParseCN(string rmstring, AutoAccount account) - Line 30743
Called: During game injection/initialization process
Data:   Comes from game version configuration string


█ FILES CREATED FOR YOU
══════════════════════════════════════════════════════════════════════════════

1. MockReadMemEntry_Example.cs - Full examples and helpers
2. QuickMockTest.cs - Quick test methods
3. ReadMemEntry_Debug_Guide.md - Debugging reference
4. ReadMemory_Method_Diagram.md - Complete method documentation
5. ReadmemContainer_Investigation_Summary.md - Investigation results
6. ReadMemContainer_QuickRef.txt - This file


█ NEXT STEPS
══════════════════════════════════════════════════════════════════════════════

1. Set breakpoint at: SmartClass.ReadMemory() - Line 3455
2. Before breakpoint, add mock data using one of the methods above
3. Verify: account.Target.ReadmemContainer.Count > 0
4. Step through ReadMemory and observe the loop processing each entry
5. Watch variables: identifier, tempIntValue, lpBaseAddress1


█ TIP: FINDING REAL OFFSETS
══════════════════════════════════════════════════════════════════════════════

Use Cheat Engine:
1. Find Player HP value (scan for exact value, change it, scan again)
2. Right-click address → "Find out what accesses this address"
3. Or: "Pointer scan for this address"
4. You'll get a pointer chain like: Game.exe+2BB94C → [+0] → [+18] → HP
5. Convert to offsets: [0]=0x2BB94C, [1]=0x0, [2]=0x18

╔══════════════════════════════════════════════════════════════════════════════╗
║                            END OF QUICK REFERENCE                            ║
╚══════════════════════════════════════════════════════════════════════════════╝
