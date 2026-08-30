# ExtremeDumper [![Build status](https://ci.appveyor.com/api/projects/status/f6kyx4yv68lwain0?svg=true)](https://ci.appveyor.com/project/wwh1004/extremedumper)
Advanced .NET Assembly Dumper with Modern Features

## 🚀 New Features in v4.0

### Dual-Targeting Support
- **.NET Framework 4.6.2** - Legacy compatibility
- **.NET 8.0 Windows** - Modern runtime with enhanced performance and C# 12 features

### Enhanced Libraries
| Library | Version | Purpose |
|---------|---------|---------|
| Microsoft.Diagnostics.Runtime | 3.1.514801 | CLR debugging, memory analysis, multi-runtime support |
| AsmResolver.PE & DotNet | 5.5.1 | Professional PE and .NET metadata analysis |
| Iced | 1.21.0 | Fast x86/x64 disassembler for code analysis |
| Mono.Cecil | 0.12.0 | Alternative assembly manipulation |
| dnlib | 4.3.0 | Updated assembly loading and saving |
| SecureMemory | 2.0.0 | Secure handling of sensitive data |
| EasyHook | 2.7.7097 | Advanced hooking and injection capabilities |
| System.Text.Json | 8.0.5 | High-performance JSON export |

### New Capabilities

#### 1. Batch Dumping (Toplu Döküm)
Dump multiple assemblies simultaneously with parallel processing:
```csharp
var options = new BatchDumpOptions {
    ValidateDump = true,
    DetectObfuscation = true,
    ExportToJson = true,
    MaxConcurrency = Environment.ProcessorCount
};

var results = await BatchDumper.DumpModulesAsync(dumper, modules, outputPath, options);
```

**Features:**
- ✅ Parallel processing for speed
- ✅ Automatic validation
- ✅ JSON export
- ✅ Obfuscation detection
- ✅ Duplicate file handling

#### 2. Obfuscation Detection (Koruma Tespiti)
Automatically detects various obfuscation techniques:
- **Name Obfuscation** - Renamed types/methods
- **Control Flow Obfuscation** - Complex branching
- **String Encryption** - Encrypted strings
- **Anti-Tamper** - Integrity checks
- **Anti-Debug** - Debugger detection
- **Proxy Callers** - Indirect method calls
- **Invalid Metadata** - Corrupted metadata

**Detected Obfuscators:**
- ConfuserEx / ConfuserEx2
- .NET Reactor
- VMProtect (.NET)
- SmartAssembly
- Dotfuscator
- And more...

#### 3. Runtime Analysis
Analyze .NET runtimes in target processes:
```csharp
var runtimes = await RuntimeAnalyzer.AnalyzeProcessAsync(pid);
foreach (var runtime in runtimes) {
    Console.WriteLine($".NET {runtime.Version} ({runtime.Flavor})");
    foreach (var asm in runtime.Assemblies) {
        Console.WriteLine($"  - {asm.Name} [{asm.Size} bytes]");
    }
}
```

**Capabilities:**
- Multi-runtime detection (.NET Framework + .NET Core/5/6/7/8)
- AppDomain enumeration
- Assembly load information
- In-memory assembly detection
- NativeAOT detection (infrastructure ready)

#### 4. Dump Validation
- ✅ PE header verification
- ✅ .NET metadata validation
- ✅ Size consistency checks
- ✅ Corruption detection

#### 5. JSON Export
Export dump results to structured JSON format for:
- Reporting
- Debugging
- Integration with other tools
- Logging

#### 6. Security Enhancements
- SecureMemory integration for sensitive data
- Safe handle management
- Improved disposable patterns
- Protected memory regions

#### 7. Performance Optimizations
- Async/await throughout
- Parallel batch operations
- Memory-efficient streaming
- Lazy loading where appropriate
- Reduced allocations

#### 8. C# 12 Features
- Primary constructors
- Collection expressions
- Enhanced pattern matching
- Interceptors (ready)

[中文 README](./README.zh-CN.md)

[中文README](./README.zh-CN.md)

## Features
* List all processes and highlight .NET processes
* List all modules in a process and highlight .NET modules
* Walk memory pages and dump all valid .NET assemblies
* Dump specified module in modules view
* Inject .NET assembly into any process
* Enhanced anti-dump bypass mode
* .NET assembly loader hook
* Anti title keyword detection
* Portable and only one executable file

## Description

### View Processes
![](./Images/ProcessView.png)

The default page is process view. You can right click here to dump all .NET modules and view modules in selected process. And also you can click "Inject Dll" to inject a .NET assembly into any process. Any process which contains desktop clr or coreclr will be marked as green.

**New:** Now supports .NET 8 processes and enhanced detection with RuntimeAnalyzer!

### View Modules
![](./Images/ModuleView.png)

This page shows all modules in selected process and you can just view .NET modules by clicking "Only .NET Modules". Any .NET module will be marked as green.

**New:** Enhanced PE analysis with AsmResolver for better detection and obfuscation scanning!

### View Exported Functions
![](./Images/ExportFunctionView.png)

This page shows exported functions for unmanaged dlls.

**New:** Integrated Iced disassembler for native code analysis!

### Inject .NET Assemblies
![](./Images/InjectManagedDll.png)

Currently the injector supports:
- Any .NET Framework assembly (2.0 - 4.8)
- .NET Core 3.1, 5, 6, 7, 8 assemblies
- Any platform target (x86, x64, AnyCPU)

You can pass a string argument to injection main method in injector.

**New:** Full .NET 8 support with modern runtime injection!

## Technical Improvements

### Memory Dump Enhancements
- Better handling of anti-dump techniques
- Improved section reconstruction
- Enhanced import table fixing
- TLS callback preservation
- Managed resource extraction
- Batch processing support

### Security Features
- Secure string handling for sensitive operations
- Protected memory regions during dump operations
- Safe disposal of native resources
- SecureMemory integration

### Performance Optimizations
- Parallel processing for batch operations
- Async/await patterns throughout
- Reduced memory footprint
- Faster assembly loading with caching
- Optimized UI rendering
- Lazy loading strategies

### Code Quality
- Nullable reference types enabled
- C# 12 language features
- Modern .NET APIs
- Improved error handling
- Better logging with JSON export

## Build Instructions

### Requirements
- Visual Studio 2022 17.8+ with .NET 8 SDK
- Windows SDK for native components
- NuGet package restore enabled

### Building
```bash
# Restore packages
dotnet restore ExtremeDumper.sln

# Release build for all targets
dotnet build ExtremeDumper.sln -c Release

# Specific framework
dotnet build ExtremeDumper\ExtremeDumper.csproj -f net8.0-windows -c Release
dotnet build ExtremeDumper\ExtremeDumper.csproj -f net462 -c Release
```

### Output Structure
```
bin/Release/
├── net462/
│   ├── ExtremeDumper.exe (.NET Framework 4.6.2)
│   └── ExtremeDumper-x86.exe
└── net8.0-windows/
    ├── ExtremeDumper.exe (.NET 8.0)
    └── ExtremeDumper-x86.exe
```

## Usage Examples

### Simple Dump
```csharp
using var dumper = DumperFactory.Create(processId);
dumper.DumpModule(moduleHandle, ImageLayout.Memory, "output.dll");
```

### Batch Dump with Validation
```csharp
var modules = process.Modules
    .Where(m => m.IsManaged)
    .Select(m => (m.Handle, ImageLayout.Memory, m.Name));

var results = await BatchDumper.DumpModulesAsync(
    dumper, 
    modules, 
    @"C:\Dumps",
    new BatchDumpOptions {
        ValidateDump = true,
        DetectObfuscation = true,
        ExportToJson = true,
        JsonOutputPath = @"C:\Dumps\report.json"
    });

foreach (var result in results.Where(r => r.Success)) {
    Console.WriteLine($"✓ {result.ModuleName} - {result.FileSize} bytes");
    if (result.ObfuscationInfo?.IsObfuscated == true) {
        Console.WriteLine($"  ⚠ Obfuscation: {result.ObfuscationInfo.ObfuscatorName}");
    }
}
```

### Runtime Analysis
```csharp
var runtimes = await RuntimeAnalyzer.AnalyzeProcessAsync(pid);
foreach (var runtime in runtimes) {
    Console.WriteLine($".NET {runtime.Version} ({runtime.Flavor})");
    foreach (var asm in runtime.Assemblies) {
        Console.WriteLine($"  - {asm.Name} [{asm.Size} bytes]");
        if (asm.IsInMemory) {
            Console.WriteLine("    ⚠ In-memory assembly!");
        }
    }
}
```

### Bypass Anti-Dump
Before:
![](./Images/AntiAntiDump1.png)
![](./Images/AntiAntiDump3.png)
After:
![](./Images/AntiAntiDump2.png)
![](./Images/AntiAntiDump4.png)

#### Usage
Open context menu in modules view and click 'Enable AntiAntiDump'. After enabling it, you can directly and easily dump all .NET assembly which contains anti-dump protection.

#### Principle
ExtremeDumper will inject core dll into target process and read metadata info from clr internal object. Unlike AntiAntiDump in V2, this one has almost perfect compatibility.

### .NET Assembly Loader Hook
![](./Images/LoaderHook1.png)
![](./Images/LoaderHook2.png)

#### Usage
Click 'Open Loader Hook' in main window and you will see 'Loader Hook' window. Select a program to dump and click 'Run With Hook'. 

#### Advanced Usage
Rename 'ExtremeDumper.LoaderHook.dll' to 'version.dll' and put it in the root of the program. It can be loaded in dll hijack mode.

#### Principle
Loader hook will hook 'clr!AssemblyNative::LoadImage' at startup of the application. When any .NET assembly is loaded by apis like 'Assembly.Load(byte[])', loader hook will save raw byte array to disk.

## Downloads
GitHub: [Latest release](https://github.com/wwh1004/ExtremeDumper/releases/latest/download/ExtremeDumper.zip)

AppVeyor: [![Build status](https://ci.appveyor.com/api/projects/status/f6kyx4yv68lwain0?svg=true)](https://ci.appveyor.com/project/wwh1004/extremedumper)

## License
See LICENSE file for details.

## Credits
- Original author: Wwh
- Modern enhancements: ExtremeDumper Team
- Libraries: See package references for individual library licenses

## Documentation
For detailed feature documentation, see [EXTREMEDUMPER_FEATURES.md](./EXTREMEDUMPER_FEATURES.md)
