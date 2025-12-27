using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace Radish.PhysicsFS;

public unsafe partial class PhysFS
{
    #region Init and shutdown
    
    public static void Initialize(string? argv0)
    {
        var ptr = Utf8StringMarshaller.ConvertToUnmanaged(argv0);
        if (PHYSFS_init(ptr) == 0)
        {
            Utf8StringMarshaller.Free(ptr);
            throw new PhysFSException(PHYSFS_getLastErrorCode());
        }
        Utf8StringMarshaller.Free(ptr);
    }

    public static void InitializeAndroid(in PHYSFS_AndroidInit androidInit)
    {
        fixed (PHYSFS_AndroidInit* ptr = &androidInit)
        {
            if (PHYSFS_init(ptr) == 0)
                throw new PhysFSException(PHYSFS_getLastErrorCode());
        }
    }

    public static void Quit()
    {
        if (PHYSFS_deinit() == 0)
            throw new PhysFSException(PHYSFS_getLastErrorCode());
    }
    
    #endregion
    
    #region Advanced Stuff

    public static Version LibraryVersion
    {
        get
        {
            PHYSFS_getLinkedVersion(out var v);
            return new Version(v.major, v.minor, v.patch);
        }
    }

    public static PHYSFS_Allocator Allocator
    {
        get => *PHYSFS_getAllocator();
        set => PHYSFS_setAllocator(in value);
    }
    
    #endregion
    
    #region Mounting API

    public static bool PermitSymbolicLinks
    {
        get => PHYSFS_symbolicLinksPermitted() != 0;
        set => PHYSFS_permitSymbolicLinks(value ? 1 : 0);
    }

    public static string WriteDirectory
    {
        get
        {
            var result = PHYSFS_getWriteDir();
            return result ?? throw new PhysFSException(PHYSFS_getLastErrorCode());
        }
        set => PHYSFS_setWriteDir(value);
    }

    public static IReadOnlyList<string> SearchPath
    {
        get
        {
            var l = new List<string>();
            var handle = GCHandle.Alloc(l);
            PHYSFS_getSearchPathCallback(&Callback, (void*)GCHandle.ToIntPtr(handle));
            handle.Free();
            return l;

            [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
            static void Callback(void* data, byte* str)
            {
                var handle = GCHandle.FromIntPtr((IntPtr)data);
                if (handle.Target is not List<string> l)
                    return;
                
                l.Add(Utf8StringMarshaller.ConvertToManaged(str) ?? string.Empty);
            }
        }
    }

    public static void Mount(string fileOrDir, string? mountPoint, bool append)
    {
        var result = PHYSFS_mount(fileOrDir, mountPoint, append ? 1 : 0);
        if (result == 0)
            throw new PhysFSException(PHYSFS_getLastErrorCode());
    }

    public static void Unmount(string fileOrDir)
    {
        var result = PHYSFS_unmount(fileOrDir);
        if (result == 0)
            throw new PhysFSException(PHYSFS_getLastErrorCode());
    }

    public static void SetRoot(string archive, string subdirectory)
    {
        var result = PHYSFS_setRoot(archive, subdirectory);
        if (result == 0)
            throw new PhysFSException(PHYSFS_getLastErrorCode());
    }
    
    #endregion
    
    #region File Open API

    public static PHYSFS_Stat? GetFileStatus(string file)
    {
        if (PHYSFS_stat(file, out var s) == 0)
        {
            var err = PHYSFS_getLastErrorCode();
            switch (err)
            {
                case PHYSFS_ErrorCode.PHYSFS_ERR_NOT_A_FILE:
                case PHYSFS_ErrorCode.PHYSFS_ERR_NOT_FOUND:
                    return null;
                default:
                    throw new PhysFSException(err);
            }
        }
        
        return s;
    }
    
    public static Stream OpenRead(string path, ulong? bufferSize = null)
    {
        var h = PHYSFS_openRead(path);
        if (h == null)
        {
            var err = PHYSFS_getLastErrorCode();
            switch (err)
            {
                case PHYSFS_ErrorCode.PHYSFS_ERR_NOT_A_FILE:
                case PHYSFS_ErrorCode.PHYSFS_ERR_NOT_FOUND:
                    throw new FileNotFoundException("File was not found", path);
                case PHYSFS_ErrorCode.PHYSFS_ERR_PERMISSION:
                    throw new UnauthorizedAccessException("Open permission denied");
                default:
                    throw new PhysFSException(err);
            }
        }

        if (bufferSize.HasValue && PHYSFS_setBuffer(h, bufferSize.Value) == 0)
        {
            throw new PhysFSException(PHYSFS_getLastErrorCode());
        }
        
        return new PhysFileStream(h, false);
    }

    public static Stream OpenWrite(string path, ulong? bufferSize = null)
    {
        var h = PHYSFS_openWrite(path);
        if (h == null)
        {
            var err = PHYSFS_getLastErrorCode();
            switch (err)
            {
                case PHYSFS_ErrorCode.PHYSFS_ERR_NOT_A_FILE:
                case PHYSFS_ErrorCode.PHYSFS_ERR_NOT_FOUND:
                    throw new FileNotFoundException("File was not found", path);
                case PHYSFS_ErrorCode.PHYSFS_ERR_PERMISSION:
                    throw new UnauthorizedAccessException("Open permission denied");
                default:
                    throw new PhysFSException(err);
            }
        }

        if (bufferSize.HasValue && PHYSFS_setBuffer(h, bufferSize.Value) == 0)
        {
            throw new PhysFSException(PHYSFS_getLastErrorCode());
        }
        
        return new PhysFileStream(h, true);
    }

    public static Stream OpenAppend(string path, ulong? bufferSize = null)
    {
        var h = PHYSFS_openAppend(path);
        if (h == null)
        {
            var err = PHYSFS_getLastErrorCode();
            throw err switch
            {
                PHYSFS_ErrorCode.PHYSFS_ERR_NOT_A_FILE or PHYSFS_ErrorCode.PHYSFS_ERR_NOT_FOUND 
                    => new FileNotFoundException("File was not found", path),
                
                PHYSFS_ErrorCode.PHYSFS_ERR_PERMISSION 
                    => new UnauthorizedAccessException("Open permission denied"),
                
                _ => new PhysFSException(err)
            };
        }

        if (bufferSize.HasValue && PHYSFS_setBuffer(h, bufferSize.Value) == 0)
        {
            throw new PhysFSException(PHYSFS_getLastErrorCode());
        }
        
        return new PhysFileStream(h, true);
    }
    
    #endregion
    
    #region File General API

    public static bool Exists(string file)
    {
        return PHYSFS_exists(file) != 0;
    }

    public static IReadOnlyList<string> EnumerateFiles(string directory)
    {
        var l = new List<string>();
        var handle = GCHandle.Alloc(l);
        var result = PHYSFS_enumerate(directory, &Callback, (void*)GCHandle.ToIntPtr(handle));
        handle.Free();
        return result == 0 ? throw new PhysFSException(PHYSFS_getLastErrorCode()) : l;

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
        static PHYSFS_EnumerateCallbackResult Callback(void* data, byte* orgDir, byte* fileName)
        {
            var handle = GCHandle.FromIntPtr((IntPtr)data);
            if (handle.Target is not List<string> l)
                return PHYSFS_EnumerateCallbackResult.PHYSFS_ENUM_ERROR;
            
            l.Add(Utf8StringMarshaller.ConvertToManaged(fileName) ?? string.Empty);
            return PHYSFS_EnumerateCallbackResult.PHYSFS_ENUM_OK;
        }
    }

    public static void CreateDirectory(string directory)
    {
        var result = PHYSFS_mkdir(directory);
        if (result == 0)
            throw new PhysFSException(PHYSFS_getLastErrorCode());
    }

    public static void DeleteFile(string file)
    {
        var result = PHYSFS_delete(file);
        if (result == 0)
            throw new PhysFSException(PHYSFS_getLastErrorCode());
    }
    
    #endregion
}