namespace Radish.PhysicsFS;

internal sealed unsafe class PhysFileStream(PhysFS.PHYSFS_File* fp, bool write) : Stream
{
    public PhysFS.PHYSFS_File* Handle { get; private set; } = fp;

    public override bool CanRead => true;

    public override bool CanSeek => true;

    public override bool CanWrite { get; } = write;

    public override long Length
    {
        get
        {
            ThrowIfInvalid();
            return PhysFS.PHYSFS_fileLength(Handle);
        }
    }

    public override long Position
    {
        get
        {
            ThrowIfInvalid();
            var result = PhysFS.PHYSFS_tell(Handle);
            return result < 0 ? throw new PhysFSException(PhysFS.PHYSFS_getLastErrorCode()) : result;
        }
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            ThrowIfInvalid();
            var result = PhysFS.PHYSFS_seek(Handle, (ulong)value);
            if (result < 0)
                throw new PhysFSException(PhysFS.PHYSFS_getLastErrorCode());
        }
    }
    
    public override void Flush()
    {
        ThrowIfInvalid();
        if (PhysFS.PHYSFS_flush(Handle) == 0)
            throw new PhysFSException(PhysFS.PHYSFS_getLastErrorCode());
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        ThrowIfInvalid();
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfNegative(offset);

        fixed (byte* b = buffer)
        {
            var result = PhysFS.PHYSFS_readBytes(Handle, b + offset, (ulong)count);
            if (result < count)
            {
                var err = PhysFS.PHYSFS_getLastErrorCode();
                switch (err)
                {
                    case PhysFS.PHYSFS_ErrorCode.PHYSFS_ERR_PAST_EOF:
                        return (int)result;
                    default:
                        throw new PhysFSException(err);
                }
            }
            return (int)result;
        }
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        if (origin != SeekOrigin.Current)
            ArgumentOutOfRangeException.ThrowIfNegative(offset);
        
        var pos = origin switch
        {
            SeekOrigin.Begin => (ulong)offset,
            SeekOrigin.Current => (ulong)(Position + offset),
            SeekOrigin.End => (ulong)(Length - offset - 1),
            _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, null)
        };

        var result = PhysFS.PHYSFS_seek(Handle, pos);
        if (result < 0)
            throw new PhysFSException(PhysFS.PHYSFS_getLastErrorCode());
        return result;
    }

    public override void SetLength(long value)
    {
        throw new NotSupportedException("PhysFS provides no API to set the size of a file");
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        ThrowIfInvalid();
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        
        if (!CanWrite)
            throw new NotSupportedException("Cannot write to this stream");
        
        fixed (byte* b = buffer)
        {
            var result = PhysFS.PHYSFS_writeBytes(Handle, b + offset, (ulong)count);
            if (result < count)
            {
                var err = PhysFS.PHYSFS_getLastErrorCode();
                switch (err)
                {
                    case PhysFS.PHYSFS_ErrorCode.PHYSFS_ERR_PAST_EOF:
                        return;
                    default:
                        throw new PhysFSException(err);
                }
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && Handle != null)
        {
            if (PhysFS.PHYSFS_close(Handle) == 0)
                throw new PhysFSException(PhysFS.PHYSFS_getLastErrorCode());
            Handle = null;
        }
    }

    private void ThrowIfInvalid()
    {
        if (Handle == null)
            throw new ObjectDisposedException(nameof(Handle), "PHYSFS_File has been closed");
    }
}