#if WINDOWS
using System.Diagnostics;

namespace ComfyUI_Nexus.Platform.Windows;

public sealed class WindowsShellService : IPlatformShellService
{
	private readonly SemaphoreSlim _shellLaunchGate = new(1, 1);

	public Task<PlatformFeatureResult<bool>> OpenPathAsync(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return Task.FromResult(PlatformFeatureResult<bool>.Failed("Path is required."));
		}

		return LaunchAsync(() =>
		{
			string cleanPath = path.Replace("\"", "");
			if (Directory.Exists(cleanPath))
			{
				Process.Start("explorer.exe", $"\"{cleanPath}\"");
			}
			else
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = cleanPath,
					UseShellExecute = true,
				});
			}

			return PlatformFeatureResult<bool>.Success(true);
		});
	}

	public Task<PlatformFeatureResult<bool>> RevealInFileManagerAsync(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return Task.FromResult(PlatformFeatureResult<bool>.Failed("Path is required."));
		}

		return LaunchAsync(() =>
		{
			string cleanPath = path.Replace("\"", "");
			if (File.Exists(cleanPath))
			{
				Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{cleanPath}\"") { UseShellExecute = true });
			}
			else if (Directory.Exists(cleanPath))
			{
				Process.Start("explorer.exe", $"\"{cleanPath}\"");
			}
			else
			{
				return PlatformFeatureResult<bool>.Failed($"Path was not found: {cleanPath}");
			}

			return PlatformFeatureResult<bool>.Success(true);
		});
	}

	private async Task<PlatformFeatureResult<bool>> LaunchAsync(Func<PlatformFeatureResult<bool>> launch)
	{
		await _shellLaunchGate.WaitAsync().ConfigureAwait(false);
		try
		{
			return await Task.Run(launch).ConfigureAwait(false);
		}
		catch (Exception ex)
		{
			return PlatformFeatureResult<bool>.Failed(ex.Message);
		}
		finally
		{
			_shellLaunchGate.Release();
		}
	}
}
#endif
