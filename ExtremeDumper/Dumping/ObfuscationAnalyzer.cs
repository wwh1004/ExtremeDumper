using System;
using System.Collections.Generic;
using dnlib.DotNet;

namespace ExtremeDumper.Dumping;

/// <summary>
/// Information about detected obfuscation in an assembly
/// </summary>
public record ObfuscationInfo {
    public string? ObfuscatorName { get; init; }
    public List<string> DetectedPatterns { get; init; } = new();
    public double ConfidenceScore { get; init; }
    public bool IsObfuscated => ConfidenceScore > 0.3;
    public List<ObfuscationFeature> Features { get; init; } = new();
}

/// <summary>
/// Types of obfuscation features that can be detected
/// </summary>
public enum ObfuscationFeature {
    NameObfuscation,
    ControlFlowObfuscation,
    StringEncryption,
    AntiTamper,
    AntiDebug,
    ProxyCallers,
    InvalidMetadata,
    ResourceEncryption,
    Virtualization
}

/// <summary>
/// Analyzes assemblies for obfuscation patterns
/// </summary>
public class ObfuscationAnalyzer {
    private readonly ModuleDefMD module;
    private readonly Dictionary<string, Func<double>> detectors;
    private ObfuscationInfo info = new();

    public ObfuscationAnalyzer(ModuleDefMD module) {
        this.module = module ?? throw new ArgumentNullException(nameof(module));
        
        detectors = new Dictionary<string, Func<double>> {
            ["NameObfuscation"] = DetectNameObfuscation,
            ["ControlFlowObfuscation"] = DetectControlFlowObfuscation,
            ["StringEncryption"] = DetectStringEncryption,
            ["AntiTamper"] = DetectAntiTamper,
            ["AntiDebug"] = DetectAntiDebug,
            ["ProxyCallers"] = DetectProxyCallers,
            ["InvalidMetadata"] = DetectInvalidMetadata,
        };
    }

    /// <summary>
    /// Perform complete obfuscation analysis
    /// </summary>
    public ObfuscationInfo Analyze() {
        info = new ObfuscationInfo();
        double totalScore = 0;
        int detectorCount = 0;

        foreach (var detector in detectors) {
            try {
                double score = detector.Value();
                if (score > 0.5) {
                    info.DetectedPatterns.Add(detector.Key);
                    totalScore += score;
                    detectorCount++;
                }
            }
            catch {
                // Ignore detection errors
            }
        }

        double confidenceScore = detectorCount > 0 ? totalScore / Math.Max(detectorCount, 1) : 0;
        string? obfuscatorName = IdentifyObfuscator(info);

        return info with { ConfidenceScore = confidenceScore, ObfuscatorName = obfuscatorName };
    }

    private double DetectNameObfuscation() {
        int obfuscatedNames = 0;
        int totalNames = 0;

        foreach (var type in module.GetTypes()) {
            totalNames++;
            // Check for single character names or invalid characters
            if (type.Name.Length <= 2 || ContainsUnusualCharacters(type.Name)) {
                obfuscatedNames++;
            }
        }

        return totalNames > 0 ? (double)obfuscatedNames / totalNames : 0;
    }

    private double DetectControlFlowObfuscation() {
        int suspiciousMethods = 0;
        int totalMethods = 0;

        foreach (var type in module.GetTypes()) {
            foreach (var method in type.Methods) {
                if (!method.HasBody) continue;
                
                totalMethods++;
                var body = method.Body;
                
                // Check for excessive branches
                if (body.Instructions.Count > 100) {
                    int branchCount = 0;
                    foreach (var instr in body.Instructions) {
                        if (instr.OpCode.Code >= dnlib.DotNet.Emit.Code.Br && 
                            instr.OpCode.Code <= dnlib.DotNet.Emit.Code.Leave) {
                            branchCount++;
                        }
                    }
                    
                    if (branchCount > body.Instructions.Count * 0.3) {
                        suspiciousMethods++;
                        if (!info.Features.Contains(ObfuscationFeature.ControlFlowObfuscation))
                            info.Features.Add(ObfuscationFeature.ControlFlowObfuscation);
                    }
                }
            }
        }

        return totalMethods > 0 ? (double)suspiciousMethods / totalMethods : 0;
    }

    private double DetectStringEncryption() {
        int typesWithDecryptor = 0;
        
        foreach (var type in module.GetTypes()) {
            // Look for typical string decryptor patterns
            if (type.Name.Contains("Decrypt") || type.Name.Contains("String")) {
                foreach (var method in type.Methods) {
                    if (method.HasBody && method.ReturnType.FullName == "System.String") {
                        typesWithDecryptor++;
                        if (!info.Features.Contains(ObfuscationFeature.StringEncryption))
                            info.Features.Add(ObfuscationFeature.StringEncryption);
                        break;
                    }
                }
            }
        }

        return Math.Min(typesWithDecryptor / 5.0, 1.0);
    }

    private double DetectAntiTamper() {
        foreach (var type in module.GetTypes()) {
            if (type.Name.Contains("Tamper") || type.Name.Contains("Integrity")) {
                if (!info.Features.Contains(ObfuscationFeature.AntiTamper))
                    info.Features.Add(ObfuscationFeature.AntiTamper);
                return 0.8;
            }
            
            // Check for MD5/SHA checks
            foreach (var method in type.Methods) {
                if (method.HasBody) {
                    foreach (var instr in method.Body.Instructions) {
                        if (instr.Operand is IMethod methodRef) {
                            if (methodRef.DeclaringType?.FullName?.Contains("MD5") == true ||
                                methodRef.DeclaringType?.FullName?.Contains("SHA") == true) {
                                if (!info.Features.Contains(ObfuscationFeature.AntiTamper))
                                    info.Features.Add(ObfuscationFeature.AntiTamper);
                                return 0.7;
                            }
                        }
                    }
                }
            }
        }

        return 0;
    }

    private double DetectAntiDebug() {
        foreach (var type in module.GetTypes()) {
            foreach (var method in type.Methods) {
                if (method.HasBody) {
                    foreach (var instr in method.Body.Instructions) {
                        if (instr.Operand is IMethod methodRef) {
                            string fullName = methodRef.DeclaringType?.FullName ?? "";
                            if (fullName.Contains("Debugger") || fullName.Contains("Process") ||
                                methodRef.Name.Contains("IsAttached") || methodRef.Name.Contains("Check")) {
                                if (!info.Features.Contains(ObfuscationFeature.AntiDebug))
                                    info.Features.Add(ObfuscationFeature.AntiDebug);
                                return 0.7;
                            }
                        }
                    }
                }
            }
        }

        return 0;
    }

    private double DetectProxyCallers() {
        int proxyMethods = 0;
        int totalMethods = 0;

        foreach (var type in module.GetTypes()) {
            foreach (var method in type.Methods) {
                if (!method.HasBody) continue;
                
                totalMethods++;
                var body = method.Body;
                
                // Proxy callers typically have very few instructions with a single call
                if (body.Instructions.Count >= 3 && body.Instructions.Count <= 10) {
                    int callCount = 0;
                    foreach (var instr in body.Instructions) {
                        if (instr.OpCode.Code == dnlib.DotNet.Emit.Code.Call ||
                            instr.OpCode.Code == dnlib.DotNet.Emit.Code.Callvirt) {
                            callCount++;
                        }
                    }
                    
                    if (callCount == 1) {
                        proxyMethods++;
                        if (!info.Features.Contains(ObfuscationFeature.ProxyCallers))
                            info.Features.Add(ObfuscationFeature.ProxyCallers);
                    }
                }
            }
        }

        return totalMethods > 0 ? Math.Min((double)proxyMethods / totalMethods * 5, 1.0) : 0;
    }

    private double DetectInvalidMetadata() {
        try {
            // Try to access various metadata tables
            _ = module.TablesStream.TypeDefTable.Rows;
            _ = module.TablesStream.MethodTable.Rows;
            _ = module.TablesStream.FieldTable.Rows;
            return 0;
        }
        catch {
            if (!info.Features.Contains(ObfuscationFeature.InvalidMetadata))
                info.Features.Add(ObfuscationFeature.InvalidMetadata);
            return 1.0;
        }
    }

    private static bool ContainsUnusualCharacters(string name) {
        foreach (char c in name) {
            if (!char.IsLetterOrDigit(c) && c != '.' && c != '_' && c != '<' && c != '>') {
                return true;
            }
        }
        return false;
    }

    private static string? IdentifyObfuscator(ObfuscationInfo info) {
        if (info.DetectedPatterns.Count == 0) return null;
        
        // Simple heuristic-based identification
        if (info.Features.Contains(ObfuscationFeature.ControlFlowObfuscation) &&
            info.Features.Contains(ObfuscationFeature.ProxyCallers)) {
            return "Possibly ConfuserEx or derivative";
        }
        
        if (info.Features.Contains(ObfuscationFeature.StringEncryption) &&
            info.Features.Contains(ObfuscationFeature.AntiTamper)) {
            return "Possibly .NET Reactor";
        }
        
        if (info.Features.Contains(ObfuscationFeature.Virtualization)) {
            return "Possibly VMProtect or similar";
        }
        
        return "Unknown obfuscator";
    }
}
