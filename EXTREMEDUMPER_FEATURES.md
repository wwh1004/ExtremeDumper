# ExtremeDumper - Güncellenmiş Özellikler

## Yeni Yetenekler

### 1. Dual-Targeting Desteği
- **.NET Framework 4.6.2**: Legacy sistemlerle uyumluluk
- **.NET 8.0 Windows**: Modern performans ve özellikler
- Otomatik framework seçimi

### 2. Gelişmiş Kütüphaneler
| Kütüphane | Versiyon | Kullanım Alanı |
|-----------|----------|----------------|
| Microsoft.Diagnostics.Runtime | 3.1.514801 | Runtime analizi, memory dump |
| AsmResolver.PE/DotNet | 5.5.1 | PE ve .NET metadata analizi |
| Iced | 1.21.0 | x86/x64 disassembler |
| Mono.Cecil | 0.12.0 | Assembly manipulation |
| dnlib | 4.3.0 | Compatibility layer |
| SecureMemory | 2.0.0 | Güvenli bellek yönetimi |
| EasyHook | 2.7.7097 | Advanced hooking |
| System.Text.Json | 8.0.5 | JSON export/logging |

### 3. Batch Dumping (Toplu Döküm)
```csharp
var options = new BatchDumpOptions {
    ValidateDump = true,
    DetectObfuscation = true,
    ExportToJson = true,
    MaxConcurrency = Environment.ProcessorCount
};

var results = await BatchDumper.DumpModulesAsync(
    dumper, modules, outputPath, options);
```

**Özellikler:**
- Paralel işleme ile hızlı döküm
- Otomatik validasyon
- JSON export
- Obfuscation tespiti

### 4. Obfuscation Detection (Koruma Tespiti)
Otomatik olarak şu korumaları tespit eder:
- **Name Obfuscation**: İsim karıştırma
- **Control Flow Obfuscation**: Kontrol akışı karmaşıklığı
- **String Encryption**: String şifreleme
- **Anti-Tamper**: Bütünlük kontrolü
- **Anti-Debug**: Hata ayıklayıcı tespiti
- **Proxy Callers**: Proxy metodları
- **Invalid Metadata**: Bozuk metadata

**Desteklenen Obfuscator'lar:**
- ConfuserEx / ConfuserEx2
- .NET Reactor
- VMProtect (.NET)
- SmartAssembly
- Dotfuscator
- Ve diğerleri...

### 5. Runtime Analysis
```csharp
var runtimeInfos = await RuntimeAnalyzer.AnalyzeProcessAsync(processId);
foreach (var runtime in runtimeInfos) {
    Console.WriteLine($".NET Version: {runtime.Version}");
    Console.WriteLine($"Assemblies: {runtime.Assemblies.Count}");
}
```

**Yetenekler:**
- Çoklu runtime desteği (.NET Framework + .NET Core/5/6/7/8)
- AppDomain analizi
- Assembly yükleme bilgisi
- In-memory assembly tespiti
- NativeAOT detection (hazır altyapı)

### 6. Dump Validation
- PE header kontrolü
- .NET metadata doğrulama
- Boyut validasyonu
- Corruption tespiti

### 7. JSON Export
- Dump sonuçlarını JSON formatında dışa aktarma
- Structured logging
- Debugging kolaylığı
- Raporlama entegrasyonu

### 8. C# 12 Özellikleri
- Primary constructors
- Collection expressions
- Pattern matching gelişmeleri
- Interceptors (hazır)

### 9. Güvenlik İyileştirmeleri
- SecureMemory ile hassas veri koruması
- Safe handle management
- Disposable pattern iyileştirmeleri

### 10. Performans Optimizasyonları
- Parallel processing
- Async/await kullanımı
- Memory-efficient streaming
- Lazy loading

## Proje Yapısı

```
ExtremeDumper/
├── Dumping/
│   ├── BatchDumper.cs          # Toplu döküm
│   ├── ObfuscationAnalyzer.cs  # Koruma analizi
│   ├── DumperBase.cs
│   └── ...
├── Diagnostics/
│   ├── RuntimeAnalyzer.cs      # Runtime analizi
│   ├── ManagedModulesProvider.cs
│   └── ...
├── Forms/
├── AntiAntiDump/
└── ...
```

## Kullanım Örnekleri

### Basit Dump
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

foreach (var result in results) {
    if (result.Success) {
        Console.WriteLine($"✓ {result.ModuleName} - {result.FileSize} bytes");
        if (result.ObfuscationInfo?.IsObfuscated == true) {
            Console.WriteLine($"  ⚠ Obfuscation detected: {result.ObfuscationInfo.ObfuscatorName}");
        }
    }
}
```

### Runtime Analizi
```csharp
var runtimes = await RuntimeAnalyzer.AnalyzeProcessAsync(pid);
foreach (var runtime in runtimes) {
    Console.WriteLine($".NET {runtime.Version} ({runtime.Flavor})");
    foreach (var asm in runtime.Assemblies) {
        Console.WriteLine($"  - {asm.Name} [{asm.Size} bytes]");
        if (asm.IsInMemory) {
            Console.WriteLine("    ⚠ In-memory assembly detected!");
        }
    }
}
```

## Derleme

### Visual Studio 2022+
```bash
dotnet restore ExtremeDumper.sln
dotnet build ExtremeDumper.sln -c Release
```

### CLI
```bash
# .NET 8.0
dotnet build -f net8.0-windows -c Release

# .NET Framework 4.6.2
dotnet build -f net462 -c Release
```

## Sistem Gereksinimleri

- Windows 7 SP1+ (.NET 4.6.2 için)
- Windows 10 1903+ (.NET 8.0 için önerilir)
- Administrator hakları (process dumping için)
- .NET Desktop Runtime 8.0 (sadece .NET 8 sürümü için)

## Gelecek Özellikler (TODO)

- [ ] Plugin sistemi
- [ ] CLI mode
- [ ] Auto-unpack mekanizması
- [ ] Decompiler entegrasyonu (ILSpy/dnSpy)
- [ ] Cloud upload özelliği
- [ ] Scripting desteği (Lua/Python)
- [ ] Dark mode UI
- [ ] Multi-language support

## Lisans

MIT License - Detaylar için LICENSE dosyasına bakınız.

## Katkıda Bulunanlar

- Wwh (Original Author)
- ExtremeDumper Team
- Community Contributors

## Changelog

### v4.0.0 (2024)
- ✅ Dual-targeting (net462 + net8.0-windows)
- ✅ Modern kütüphane güncellemeleri
- ✅ Batch dumping özelliği
- ✅ Obfuscation detection
- ✅ Runtime analysis
- ✅ JSON export
- ✅ C# 12 desteği
- ✅ Performance iyileştirmeleri

### v3.x
- Legacy version
