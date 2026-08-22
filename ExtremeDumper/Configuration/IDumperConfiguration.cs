using System.Threading.Tasks;

namespace ExtremeDumper.Configuration;

/// <summary>
/// Interface for accessing dumper configuration
/// </summary>
public interface IDumperConfiguration {
	/// <summary>
	/// Get the current configuration options
	/// </summary>
	DumperOptions GetOptions();

	/// <summary>
	/// Load configuration from file asynchronously
	/// </summary>
	Task<DumperOptions> LoadFromFileAsync(string configFilePath);

	/// <summary>
	/// Save current configuration to file asynchronously
	/// </summary>
	Task SaveToFileAsync(string configFilePath);

	/// <summary>
	/// Update configuration options
	/// </summary>
	void UpdateOptions(DumperOptions options);
}
