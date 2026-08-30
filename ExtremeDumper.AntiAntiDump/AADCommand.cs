namespace ExtremeDumper.AntiAntiDump;

enum AADCommand : uint {
	Invalid,

	Disconnect,
	EnableMultiDomain,
	GetAppDomainInfo,
	GetRuntimeInfo,
	GetModules,
	GetMetadataInfo,
	GetPEInfo,
	WarmupJit,
	WaitForJitHit,
	// Client -> Server

	Success = ushort.MaxValue + 1,
	Failure,
	UnhandledException,
	// Server -> Client
}
