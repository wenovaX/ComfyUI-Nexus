namespace ComfyUI_Nexus.Configuration;

internal static class NexusBuildProfile
{
#if NEXUS_MICROSOFT_STORE_DISTRIBUTION
	internal const string DistributionProfile = "MicrosoftStore";
	internal const bool IsMicrosoftStoreDistribution = true;
#else
	internal const string DistributionProfile = "Portable";
	internal const bool IsMicrosoftStoreDistribution = false;
#endif
}
