// Quick Test - Add this code to test ReadMemory with mock data
// Place this in your debugging/test method

using SmartBot;
using System;

public class QuickMockTest
{
    public static void TestReadMemoryWithMockData()
    {
        // Example 1: Quick single entry mock
        AutoAccount account = GetYourAccountInstance(); // Replace with your actual account
        
        if (account?.Target == null)
        {
            Console.WriteLine("Account or Target is null!");
            return;
        }

        // Clear and add one mock entry for rm1 (Player HP)
        account.Target.ReadmemContainer.Clear();
        
        ReadMemEntry mockEntry = new ReadMemEntry();
        mockEntry.Identifier = "rm1";
        mockEntry.MemType = "int";
        mockEntry.Count = 5;
        
        // Initialize all offsets to -1
        for (int i = 0; i < 10; i++)
            mockEntry.OffsetToRead[i] = -1;
        
        // Set actual offsets (these are EXAMPLE values - you need real ones for your game version)
        // For version 7-8, the rm1 base offset might look like this:
        mockEntry.OffsetToRead[0] = 0x2BB94C;  // Example base offset - REPLACE WITH REAL VALUE
        mockEntry.OffsetToRead[1] = 0x00;      
        mockEntry.OffsetToRead[2] = 0x18;      
        mockEntry.OffsetToRead[3] = 0x00;      
        mockEntry.OffsetToRead[4] = 0x2760;    // Final offset to HP - REPLACE WITH REAL VALUE
        
        account.Target.ReadmemContainer.Add(mockEntry);
        
        Console.WriteLine($"Mock entry added. Container has {account.Target.ReadmemContainer.Count} items");
        Console.WriteLine($"Identifier: {mockEntry.Identifier}");
        Console.WriteLine($"MemType: {mockEntry.MemType}");
        Console.WriteLine($"Count: {mockEntry.Count}");
        
        // Now test ReadMemory
        try
        {
            SmartClass.ReadMemory(account);
            Console.WriteLine("ReadMemory executed successfully!");
            Console.WriteLine($"Player HP: {account.Myself.HP}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    // Example 2: Parse from string (same format as the real system uses)
    public static void TestWithStringParsing()
    {
        AutoAccount account = GetYourAccountInstance(); // Replace with your actual account
        
        if (account?.Target == null)
            return;

        // Clear container
        account.Target.ReadmemContainer.Clear();

        // Mock string in the same format as MyMemReadParseCN expects
        // Format: "version,versionnum,id,type,count,offset1,offset2,...,"
        string mockString = "1.0,7," +
                           "rm1,int,5,2BB94C,00,18,00,2760," +
                           "rm2,int,4,2BB94C,00,20,08," +
                           "rm13,float,3,2BB940,10,44,";

        // Parse it
        AutoAccount.MyMemReadParseCN(mockString, account);
        
        Console.WriteLine($"Parsed {account.Target.ReadmemContainer.Count} entries from string");
        
        // Display what was parsed
        for (int i = 0; i < account.Target.ReadmemContainer.Count; i++)
        {
            var entry = account.Target.ReadmemContainer[i];
            Console.WriteLine($"{i}: {entry.Identifier} ({entry.MemType}) - {entry.Count} offsets");
        }
    }

    private static AutoAccount GetYourAccountInstance()
    {
        // REPLACE THIS with your actual method to get the account instance
        // Examples:
        // return frmLogin.GAuto.AllAccounts[0];
        // return yourAccountVariable;
        throw new NotImplementedException("Replace this with your actual account retrieval code");
    }
}


/* ============================================================================
   HOW TO FIND THE REAL OFFSETS FOR YOUR GAME:
   ============================================================================
   
   You need a memory scanner tool like Cheat Engine to find the actual offsets:
   
   1. Find Player HP address using Cheat Engine
   2. Do "Find what accesses this address" or "Pointer scan"
   3. The pointer chain will look like:
      Game.exe+2BB94C → [+0] → [+18] → [+0] → [+2760] = HP value
   
   4. Convert this to ReadMemEntry:
      OffsetToRead[0] = 0x2BB94C  (base offset from ExeBase)
      OffsetToRead[1] = 0x00      (first pointer offset)
      OffsetToRead[2] = 0x18      (second pointer offset)
      OffsetToRead[3] = 0x00      (third pointer offset)
      OffsetToRead[4] = 0x2760    (final offset to value)
      Count = 5
   
   ============================================================================
   SIMPLER DEBUGGING APPROACH:
   ============================================================================
   
   If you just want to test the ReadMemory logic without real game data:
   
   1. Set a breakpoint in ReadMemory method
   2. Before the breakpoint, add ONE mock entry manually:
   
      ReadMemEntry test = new ReadMemEntry();
      test.Identifier = "rm1";
      test.MemType = "int";
      test.Count = 2;
      test.OffsetToRead[0] = 0x100000;  // Any address
      test.OffsetToRead[1] = 0x00;
      account.Target.ReadmemContainer.Add(test);
   
   3. Step through ReadMemory and watch how it processes this entry
   4. Even if it can't read valid memory, you can see the logic flow
   
   ============================================================================
*/
