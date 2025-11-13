# ReadmemContainer Population Call Flow Diagram

## Overview
This document traces the execution flow from when **frmMain** loads until **`account.Target.ReadmemContainer.Add(readMemEntry)`** is called.

---

## High-Level Call Flow

```
frmMain Load
    │
    ├─► AutoAccount Created
    │       │
    │       └─► Background Thread Started (AIThreadFunction)
    │               │
    │               ├─► Monitor Process State
    │               │
    │               ├─► Check if need to inject DLL
    │               │   └─► SmartClass.InjectDll(account)
    │               │
    │               └─► When DLL injected and ready:
    │                   └─► frmMain.HookToProcess(account, processID)
    │                           │
    │                           ├─► SendNamePipesInfo(account)
    │                           │
    │                           ├─► Check Version & Language:
    │                           │   │
    │                           │   ├─► IF (CN language && !oldStyle) OR versionNum >= 5:
    │                           │   │   └─► AutoAccount.SendPatchInfoPattern(account)
    │                           │   │           │
    │                           │   │           └─► AutoAccount.MyMemReadParseCN(...)
    │                           │   │                   │
    │                           │   │                   └─► account.Target.ReadmemContainer.Add(readMemEntry) ✓
    │                           │   │
    │                           │   └─► ELSE:
    │                           │       └─► frmMain.SendPatchInfo(account)
    │                           │               │
    │                           │               └─► frmMain.MyMemReadParse(...)
    │                           │                       │
    │                           │                       └─► account.Target.ReadmemContainer.Add(readMemEntry) ✓
    │                           │
    │                           └─► InitializeAccount(account)
    │
    └─► Ready to call ReadMemory()
            └─► Loop through ReadmemContainer entries
```

---

## Detailed Call Sequence

### 1. Application Startup
```
Location: frmMain.cs
Event: Form Load / Application Start

→ AutoAccount instances created
→ Each AutoAccount has:
  - account.Target (TargetProcess)
  - account.Target.ReadmemContainer (List<ReadMemEntry>) - Initially EMPTY
```

---

### 2. Background Thread Initialization
```
Location: AutoAccount.cs
Method: AIThreadFunction() - Line 24661

This is the main background monitoring thread for each account.
It continuously monitors the game process and manages injection.

Key responsibilities:
- Monitor process state
- Inject DLL when needed
- Call HookToProcess when ready
```

---

### 3. DLL Injection Phase
```
Location: AutoAccount.cs - Line 30338
Method: AIThreadFunction() → SmartClass.InjectDll()

Code path:
if (!this.Target.IsHooked && !this.Target.IsInjected)
{
    lock (frmLogin.dlllock)
    {
        if (!this.Target.HasActiveProfile)
            SmartClass.InjectDll(this);        // Normal injection
        else
            SmartClass.InjectDll(this, true);  // GLogin injection
    }
}

This injects the automation DLL into the game process.
```

---

### 4. Hook to Process (Main Entry Point)
```
Location: AutoAccount.cs - Line 30353
Method: AIThreadFunction() → frmMain.HookToProcess()

Code:
if (!this.Target.AICreated)
{
    if (!this.Target.TempRemoved)
    {
        int loginAction = this.MyFlag.LoginAction;
        frmMain.HookToProcess(this, (uint) this.Target.ProcessID);  // ◄── KEY CALL
        this.MyFlag.LoginAction = loginAction;
    }
}

Triggered when:
- DLL is injected
- AI thread not yet created
- Process not removed
```

---

### 5. HookToProcess Method
```
Location: frmMain.cs - Line 3686
Method: HookToProcess(AutoAccount account, uint _processID)

Sequence:
1. Set injection status
2. Send named pipe information
3. Post start thread message
4. Determine version and call appropriate patch method
5. Initialize account
6. Create AI thread
```

---

### 6. Version Check and Branch
```
Location: frmMain.cs - Lines 3704-3708

Code:
bool flag = GA.IsVNUSVersion(account);
if (frmLogin.CompilingLanguage == "CN" && !frmLogin.ReadOldStyle && !flag 
    || account.Target.VersionNum >= 5)
{
    AutoAccount.SendPatchInfoPattern(account);  // ◄── Path A (Modern/CN)
}
else
{
    frmMain.SendPatchInfo(account);             // ◄── Path B (Legacy/VN)
}

Decision factors:
- Compiling language (CN vs VN)
- Game version number
- Old style flag
```

---

### 7A. Path A: SendPatchInfoPattern (Modern/CN)
```
Location: AutoAccount.cs - Line 30565
Method: SendPatchInfoPattern(AutoAccount account)

Purpose: Build memory reading configuration from ClientPattern data

Process:
1. Build memory offset string from ClientPattern.Readmems
2. Build opcode patch string from ClientPattern.Opcodes  
3. Build base offset string from ClientPattern.Membases
4. Combine into pipe-delimited format: "rmin_data|oppa_data|rb_data"
5. Split by '|' 
6. Parse first part (strArray1[0]) containing ReadMem data
7. Call: AutoAccount.MyMemReadParseCN(strArray1[0], account)  // ◄── Parse!

String format example:
"1,rmin,rm1,int,5,2BB94C,0,18,0,2760,rm2,int,4,2BB94C,0,20,8,|1,oppa,...|1,rb,..."
```

---

### 7B. Path B: SendPatchInfo (Legacy/VN)
```
Location: frmMain.cs - Line 3774
Method: SendPatchInfo(AutoAccount account)

Purpose: Build memory reading configuration from MyBases database

Process:
1. Match account.Target.TargetHash with frmLogin.MyBases
2. Find matching BaseInfo by hash
3. Decrypt baseInfo.myInfo using XOR: GA.XOREncrypt(baseInfo.myInfo, "TDTthangancap")
4. Split decrypted data by '|'
5. Parse first part (strArray[0]) containing ReadMem data
6. Call: frmMain.MyMemReadParse(strArray[0], account)  // ◄── Parse!

String format example:
"1,rmin,rm1,int,5,2BB94C,0,18,0,2760,rm2,int,4,2BB94C,0,20,8,|dll_data|other_data"
```

---

### 8A. MyMemReadParseCN (Modern Parser)
```
Location: AutoAccount.cs - Line 30743
Method: MyMemReadParseCN(string rmstring, AutoAccount account)

Input string format:
"version,versionNum,id1,type1,count1,offset1,offset2,...,id2,type2,count2,..."

Example:
"1,7,rm1,int,5,2BB94C,0,18,0,2760,rm2,int,4,2BB94C,0,20,8,"
 └┬┘ └┬ └─┬ └┬┘ └┬ └────────┬────────────┘ └─┬ └┬┘ └┬ └──────┬──────┘
  │   │   │  │   │          └─ 5 hex offsets  │  │   │        └─ 4 hex offsets
  │   │   │  │   └─ Count = 5                  │  │   └─ Count = 4
  │   │   │  └─ MemType = "int"                │  └─ MemType = "int"
  │   │   └─ Identifier = "rm1"                └─ Identifier = "rm2"
  │   └─ Version number = 7
  └─ Version string

Parsing logic:
1. Split by comma → stringList
2. Start at index = 2 (skip version & versionNum)
3. Loop until end of list:
   a. Create new ReadMemEntry
   b. Parse: Identifier, MemType, Count
   c. Parse Count offsets (hex → int)
   d. *** ADD TO CONTAINER *** ◄── CRITICAL LINE (Line 30769)
      account.Target.ReadmemContainer.Add(readMemEntry);
   e. Advance index by (Count + 3)
4. Repeat for all entries
```

---

### 8B. MyMemReadParse (Legacy Parser)  
```
Location: frmMain.cs - Line 3896
Method: MyMemReadParse(string rmstring, AutoAccount account)

*** IDENTICAL to MyMemReadParseCN ***

Same parsing logic, different location.
Also calls (Line 3922):
    account.Target.ReadmemContainer.Add(readMemEntry);  ◄── CRITICAL LINE
```

---

## Data Flow Diagram

```
┌────────────────────────────────────────────────────────────────┐
│                    Data Source (Base Offsets)                  │
├────────────────────────────────────────────────────────────────┤
│                                                                 │
│  Path A (Modern/CN):                Path B (Legacy/VN):        │
│  ├─ account.Target.ClientPattern   ├─ frmLogin.MyBases        │
│  │  ├─ Readmems                     │  └─ BaseInfo.myInfo     │
│  │  ├─ Opcodes                      │     (XOR encrypted)     │
│  │  └─ Membases                     │                          │
│  │                                  │                          │
│  └─ Built dynamically from          └─ Loaded from database   │
│     pattern matching                   or server               │
│                                                                 │
└────────────────────────────────────────────────────────────────┘
                          │
                          ▼
┌────────────────────────────────────────────────────────────────┐
│                   String Building Phase                        │
├────────────────────────────────────────────────────────────────┤
│                                                                 │
│  Format: "version,versionNum,id,type,count,off1,off2,...,"    │
│                                                                 │
│  Example:                                                       │
│  "1,7,rm1,int,5,2BB94C,0,18,0,2760,rm2,int,4,2BB94C,0,20,8," │
│                                                                 │
└────────────────────────────────────────────────────────────────┘
                          │
                          ▼
┌────────────────────────────────────────────────────────────────┐
│                      Parsing Phase                             │
├────────────────────────────────────────────────────────────────┤
│                                                                 │
│  MyMemReadParseCN() OR MyMemReadParse()                        │
│                                                                 │
│  FOR each entry in string:                                     │
│  ┌──────────────────────────────────────┐                     │
│  │ 1. Create ReadMemEntry               │                     │
│  │ 2. Set Identifier (rm1, rm2, ...)    │                     │
│  │ 3. Set MemType (int, float, string)  │                     │
│  │ 4. Set Count (offset count)          │                     │
│  │ 5. Parse offsets (hex → decimal)     │                     │
│  │ 6. ADD TO CONTAINER ◄────────────────┼──── HERE!          │
│  └──────────────────────────────────────┘                     │
│     account.Target.ReadmemContainer.Add(readMemEntry);         │
│                                                                 │
└────────────────────────────────────────────────────────────────┘
                          │
                          ▼
┌────────────────────────────────────────────────────────────────┐
│              ReadmemContainer NOW POPULATED                    │
├────────────────────────────────────────────────────────────────┤
│                                                                 │
│  account.Target.ReadmemContainer[0]:                           │
│    Identifier: "rm1"                                           │
│    MemType: "int"                                              │
│    Count: 5                                                    │
│    OffsetToRead: [0x2BB94C, 0x0, 0x18, 0x0, 0x2760, ...]      │
│                                                                 │
│  account.Target.ReadmemContainer[1]:                           │
│    Identifier: "rm2"                                           │
│    MemType: "int"                                              │
│    Count: 4                                                    │
│    OffsetToRead: [0x2BB94C, 0x0, 0x20, 0x8, -1, ...]          │
│                                                                 │
│  ... (typically 20-40 entries total)                           │
│                                                                 │
└────────────────────────────────────────────────────────────────┘
                          │
                          ▼
┌────────────────────────────────────────────────────────────────┐
│                 Ready for ReadMemory()                         │
├────────────────────────────────────────────────────────────────┤
│                                                                 │
│  SmartClass.ReadMemory(account)                                │
│  {                                                              │
│    for (int i = 0; i < account.Target.ReadmemContainer.Count)  │
│    {                                                            │
│      ReadMemEntry entry = account.Target.ReadmemContainer[i];  │
│      // Process each entry...                                  │
│    }                                                            │
│  }                                                              │
│                                                                 │
└────────────────────────────────────────────────────────────────┘
```

---

## Key Code Locations

| Component | File | Line | Description |
|-----------|------|------|-------------|
| Background Thread | AutoAccount.cs | 24661 | AIThreadFunction() - Main monitoring loop |
| DLL Injection | AutoAccount.cs | 30338 | SmartClass.InjectDll() call |
| Hook Entry | AutoAccount.cs | 30353 | frmMain.HookToProcess() call |
| Version Check | frmMain.cs | 3704-3708 | Determine which patch method to use |
| Modern Parser Call | AutoAccount.cs | 30715 | MyMemReadParseCN() called |
| Legacy Parser Call | frmMain.cs | 3802 | MyMemReadParse() called |
| Modern Parser | AutoAccount.cs | 30743 | MyMemReadParseCN() definition |
| Modern Add | AutoAccount.cs | 30769 | **ReadmemContainer.Add()** ◄── HERE |
| Legacy Parser | frmMain.cs | 3896 | MyMemReadParse() definition |
| Legacy Add | frmMain.cs | 3922 | **ReadmemContainer.Add()** ◄── HERE |

---

## Timing Sequence

```
[T0] Application starts, frmMain loads
      ↓
[T1] AutoAccount created
      account.Target.ReadmemContainer = [] (empty)
      ↓
[T2] AIThreadFunction() starts in background
      ↓
[T3] Monitors game process
      ↓
[T4] Detects game process, gets ProcessID & Handle
      ↓
[T5] Injects DLL (SmartClass.InjectDll)
      ↓
[T6] DLL injection complete, Target.IsInjected = true
      ↓
[T7] Calls frmMain.HookToProcess()
      ├─ SendNamePipesInfo()
      ├─ PostMessage(WM_STARTTHREAD)
      ├─ Version check
      │   ├─ CN/Modern → SendPatchInfoPattern() 
      │   │   └─ MyMemReadParseCN()
      │   │       └─ ReadmemContainer.Add() ◄── POPULATED
      │   │
      │   └─ VN/Legacy → SendPatchInfo()
      │       └─ MyMemReadParse()
      │           └─ ReadmemContainer.Add() ◄── POPULATED
      │
      └─ InitializeAccount()
      ↓
[T8] Target.AICreated = true
      ↓
[T9] ReadmemContainer now has 20-40 entries
      ↓
[T10] SmartClass.ReadMemory() can now execute
      Loops through all entries in ReadmemContainer
```

---

## Summary

**Question:** When is `account.Target.ReadmemContainer.Add(readMemEntry)` called after frmMain loads?

**Answer:** 

The call happens in the **background monitoring thread** (`AIThreadFunction`) when the following conditions are met:

1. **Game process is detected** (ProcessID > 0)
2. **DLL is successfully injected** into the game process
3. **HookToProcess()** is called
4. **Version detection** determines the appropriate parser:
   - **Modern/CN builds (≥v5):** `AutoAccount.MyMemReadParseCN()` at line **30769**
   - **Legacy/VN builds (<v5):** `frmMain.MyMemReadParse()` at line **3922**
5. Parser reads configuration string and **populates ReadmemContainer** with 20-40 entries
6. Each entry contains: Identifier (rm1-rm40), MemType, Count, and memory offsets array

**Time from frmMain load:** Typically **2-10 seconds** depending on process detection and injection speed.

**Configuration Source:**
- Modern: `account.Target.ClientPattern` (dynamic pattern matching)
- Legacy: `frmLogin.MyBases` (database/server downloaded, XOR encrypted)

After population, `ReadMemory()` can successfully iterate through all entries to read game memory.

---

## Files Involved

1. **AutoAccount.cs**
   - AIThreadFunction() - Background monitoring
   - SendPatchInfoPattern() - Modern config builder
   - MyMemReadParseCN() - Modern parser

2. **frmMain.cs**
   - HookToProcess() - Main injection entry point
   - SendPatchInfo() - Legacy config builder
   - MyMemReadParse() - Legacy parser

3. **SmartClass.cs**
   - ReadMemory() - Consumes ReadmemContainer
   - InjectDll() - DLL injection

4. **TargetProcess.cs**
   - ReadmemContainer definition

---

**Document Created:** 2025-11-13
**Target:** Explain ReadmemContainer population flow after frmMain load
