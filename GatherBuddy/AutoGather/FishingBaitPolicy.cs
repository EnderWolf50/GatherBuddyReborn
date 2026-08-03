namespace GatherBuddy.AutoGather;

internal static class FishingBaitPolicy
{
    public static bool ShouldLetGatherBuddySelectBait(bool useAutoHook, bool autoHookAvailable, uint currentBait)
        => !useAutoHook || !autoHookAvailable || currentBait == 0;
}
