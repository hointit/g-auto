// Mock ReadMemEntry Example
// This file demonstrates how to manually populate account.Target.ReadmemContainer
// for debugging and testing purposes

using SmartBot;
using System;

namespace SmartBot
{
    public class MockReadMemEntryExample
    {
        /// <summary>
        /// Example 1: Create a single ReadMemEntry for reading Player HP (rm1)
        /// Format: Identifier, MemType, Count, Offset[0], Offset[1], ..., Offset[n]
        /// </summary>
        public static void AddMockRM1_PlayerHP(AutoAccount account)
        {
            if (account?.Target == null)
                return;

            // Clear existing entries if needed
            // account.Target.ReadmemContainer.Clear();

            // Create ReadMemEntry for rm1 (Player Stats - HP/MP/etc)
            ReadMemEntry rm1Entry = new ReadMemEntry();
            
            // Set identifier (rm1, rm2, rm3, etc.)
            rm1Entry.Identifier = "rm1";
            
            // Set memory type: "int", "float", "string", "byte"
            rm1Entry.MemType = "int";
            
            // Set count of offsets (how many offsets in the pointer chain)
            rm1Entry.Count = 5;  // Example: 5 offsets in the chain
            
            // Initialize offsets array
            for (int i = 0; i < 10; i++)
                rm1Entry.OffsetToRead[i] = -1;
            
            // Set the actual offsets (hexadecimal values converted to int)
            // These are example offsets - actual values depend on game version
            rm1Entry.OffsetToRead[0] = 0x012345;  // Base offset from ExeBase
            rm1Entry.OffsetToRead[1] = 0x00;      // Offset to next pointer
            rm1Entry.OffsetToRead[2] = 0x18;      // Offset to next pointer
            rm1Entry.OffsetToRead[3] = 0x04;      // Offset to next pointer
            rm1Entry.OffsetToRead[4] = 0x2768;    // Final offset to HP value
            
            // Add to container
            account.Target.ReadmemContainer.Add(rm1Entry);
        }

        /// <summary>
        /// Example 2: Create ReadMemEntry for Player ID (rm2)
        /// </summary>
        public static void AddMockRM2_PlayerID(AutoAccount account)
        {
            if (account?.Target == null)
                return;

            ReadMemEntry rm2Entry = new ReadMemEntry();
            rm2Entry.Identifier = "rm2";
            rm2Entry.MemType = "int";
            rm2Entry.Count = 4;
            
            for (int i = 0; i < 10; i++)
                rm2Entry.OffsetToRead[i] = -1;
            
            rm2Entry.OffsetToRead[0] = 0x012345;
            rm2Entry.OffsetToRead[1] = 0x00;
            rm2Entry.OffsetToRead[2] = 0x20;
            rm2Entry.OffsetToRead[3] = 0x08;
            
            account.Target.ReadmemContainer.Add(rm2Entry);
        }

        /// <summary>
        /// Example 3: Create ReadMemEntry for Player Position (rm13) - Float type
        /// </summary>
        public static void AddMockRM13_PlayerPosition(AutoAccount account)
        {
            if (account?.Target == null)
                return;

            ReadMemEntry rm13Entry = new ReadMemEntry();
            rm13Entry.Identifier = "rm13";
            rm13Entry.MemType = "float";  // Position uses float
            rm13Entry.Count = 3;
            
            for (int i = 0; i < 10; i++)
                rm13Entry.OffsetToRead[i] = -1;
            
            rm13Entry.OffsetToRead[0] = 0x012340;
            rm13Entry.OffsetToRead[1] = 0x10;
            rm13Entry.OffsetToRead[2] = 0x44;  // Final offset to PosX/PosY
            
            account.Target.ReadmemContainer.Add(rm13Entry);
        }

        /// <summary>
        /// Example 4: Create ReadMemEntry for Username (rm39) - String type
        /// </summary>
        public static void AddMockRM39_Username(AutoAccount account)
        {
            if (account?.Target == null)
                return;

            ReadMemEntry rm39Entry = new ReadMemEntry();
            rm39Entry.Identifier = "rm39";
            rm39Entry.MemType = "string";  // Username is string
            rm39Entry.Count = 2;
            
            for (int i = 0; i < 10; i++)
                rm39Entry.OffsetToRead[i] = -1;
            
            rm39Entry.OffsetToRead[0] = 0x012380;
            rm39Entry.OffsetToRead[1] = 0x00;
            
            account.Target.ReadmemContainer.Add(rm39Entry);
        }

        /// <summary>
        /// Example 5: Parse from comma-separated string (same format as MyMemReadParseCN)
        /// Format: "version,versionnum,identifier1,memtype1,count1,offset1,offset2,...,identifierN,memtypeN,countN,offsetN,..."
        /// </summary>
        public static void AddMockFromString(AutoAccount account, string rmstring)
        {
            if (account?.Target == null)
                return;

            // Example string format:
            // "1.0,7,rm1,int,5,012345,00,18,04,2768,rm2,int,4,012345,00,20,08,"
            //  ^   ^ ^   ^   ^ ^^^^^  ^^  ^^  ^^  ^^^^
            //  |   | |   |   | offsets...
            //  |   | |   |   count
            //  |   | |   memtype
            //  |   | identifier
            //  |   version number
            //  version string

            string[] parts = rmstring.Split(',');
            if (parts.Length < 6)
                return;

            int index = 2; // Skip version and versionnum
            
            while (index < parts.Length - 1)
            {
                ReadMemEntry entry = new ReadMemEntry();
                
                // Initialize offsets
                for (int i = 0; i < 10; i++)
                    entry.OffsetToRead[i] = -1;

                // Parse identifier
                entry.Identifier = parts[index];
                
                // Parse memtype
                entry.MemType = parts[index + 1];
                
                // Parse count
                byte count = 0;
                byte.TryParse(parts[index + 2], out count);
                entry.Count = count;
                
                // Parse offsets (in hexadecimal)
                for (int i = 0; i < count; i++)
                {
                    int offsetIndex = index + 3 + i;
                    if (offsetIndex < parts.Length)
                    {
                        try
                        {
                            entry.OffsetToRead[i] = Convert.ToInt32(parts[offsetIndex], 16);
                        }
                        catch
                        {
                            entry.OffsetToRead[i] = 0;
                        }
                    }
                }
                
                account.Target.ReadmemContainer.Add(entry);
                
                // Move to next entry
                index += (int)count + 3;
            }
        }

        /// <summary>
        /// Complete example: Setup multiple mock entries for testing
        /// </summary>
        public static void SetupMockReadMemContainer(AutoAccount account)
        {
            if (account?.Target == null)
                return;

            // Clear existing entries
            account.Target.ReadmemContainer.Clear();

            // Example using comma-separated string format
            // This is a simplified example - actual game values will differ
            string mockData = "1.0,7," +
                             "rm1,int,5,012345,00,18,04,2768," +     // Player HP/MP
                             "rm2,int,4,012345,00,20,08," +          // Player ID
                             "rm13,float,3,012340,10,44," +          // Player Position
                             "rm27,int,3,012350,00,30," +            // Scene Transition
                             "rm39,string,2,012380,00,";             // Username

            AddMockFromString(account, mockData);
            
            Console.WriteLine($"Mock ReadmemContainer created with {account.Target.ReadmemContainer.Count} entries");
        }

        /// <summary>
        /// Helper: Display all entries in ReadmemContainer for debugging
        /// </summary>
        public static void DisplayReadMemContainer(AutoAccount account)
        {
            if (account?.Target?.ReadmemContainer == null)
            {
                Console.WriteLine("ReadmemContainer is null or empty");
                return;
            }

            Console.WriteLine($"ReadmemContainer has {account.Target.ReadmemContainer.Count} entries:");
            Console.WriteLine("=====================================");
            
            for (int i = 0; i < account.Target.ReadmemContainer.Count; i++)
            {
                ReadMemEntry entry = account.Target.ReadmemContainer[i];
                Console.WriteLine($"\n[{i}] Identifier: {entry.Identifier}");
                Console.WriteLine($"    MemType: {entry.MemType}");
                Console.WriteLine($"    Count: {entry.Count}");
                Console.Write("    Offsets: ");
                
                for (int j = 0; j < entry.Count; j++)
                {
                    Console.Write($"0x{entry.OffsetToRead[j]:X} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("=====================================");
        }
    }
}


/* ============================================================================
   USAGE EXAMPLE IN YOUR DEBUGGING CODE:
   ============================================================================

   // In your test/debug code:
   AutoAccount testAccount = new AutoAccount();
   testAccount.Target = new TargetProcess(testAccount);
   testAccount.Target.ExeBase = 0x400000;  // Standard EXE base address
   testAccount.Target.ProcessHandle = processHandle;  // Your process handle
   testAccount.Target.ProcessID = processId;  // Your process ID
   testAccount.Target.VersionNum = 7;  // Game version

   // Setup mock data
   MockReadMemEntryExample.SetupMockReadMemContainer(testAccount);
   
   // Display what was created
   MockReadMemEntryExample.DisplayReadMemContainer(testAccount);
   
   // Now you can test ReadMemory
   SmartClass.ReadMemory(testAccount);

   ============================================================================
   UNDERSTANDING THE FORMAT:
   ============================================================================

   CSV Format: "version,versionnum,id1,type1,count1,off1,...,id2,type2,count2,off2,..."
   
   Example breakdown:
   "1.0,7,rm1,int,5,012345,00,18,04,2768,"
    └─┬┘ └┬ └─┬ └┬┘ └┬ └────┬─────────────┘
      │   │   │  │   │      └─ 5 offsets (hex)
      │   │   │  │   └─ Count = 5 offsets
      │   │   │  └─ MemType = "int"
      │   │   └─ Identifier = "rm1"
      │   └─ Version number = 7
      └─ Version string = "1.0"

   Memory Reading Chain:
   1. BaseAddress = ExeBase + OffsetToRead[0]
   2. Read 4 bytes at BaseAddress → Pointer1
   3. Pointer2 = Pointer1 + OffsetToRead[1]
   4. Read 4 bytes at Pointer2 → Pointer3
   5. ... continue for Count-1 times
   6. FinalAddress = LastPointer + OffsetToRead[Count-1]
   7. Read value at FinalAddress based on MemType

   ============================================================================
*/
