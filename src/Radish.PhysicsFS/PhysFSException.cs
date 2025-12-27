namespace Radish.PhysicsFS;

public sealed class PhysFSException(PhysFS.PHYSFS_ErrorCode code)
    : IOException(PhysFS.PHYSFS_getErrorByCode(code))
{
    public PhysFS.PHYSFS_ErrorCode Code { get; } = code;
}