using System.Runtime.InteropServices;
using JetBrains.Annotations;

// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming

namespace Radish.PhysicsFS;

[PublicAPI]
public static unsafe partial class PhysFS
{
    public const string LibraryName = "physfs";

    #region Enums

    [PublicAPI]
    public enum PHYSFS_EnumerateCallbackResult
    {
        PHYSFS_ENUM_ERROR = -1,
        PHYSFS_ENUM_STOP = 0,
        PHYSFS_ENUM_OK = 1
    }

    [PublicAPI]
    public enum PHYSFS_ErrorCode
    {
        PHYSFS_ERR_OK,
        PHYSFS_ERR_OTHER_ERROR,
        PHYSFS_ERR_OUT_OF_MEMORY,
        PHYSFS_ERR_NOT_INITIALIZED,
        PHYSFS_ERR_IS_INITIALIZED,
        PHYSFS_ERR_ARGV0_IS_NULL,
        PHYSFS_ERR_UNSUPPORTED,
        PHYSFS_ERR_PAST_EOF,
        PHYSFS_ERR_FILES_STILL_OPEN,
        PHYSFS_ERR_INVALID_ARGUMENT,
        PHYSFS_ERR_NOT_MOUNTED,
        PHYSFS_ERR_NOT_FOUND,
        PHYSFS_ERR_SYMLINK_FORBIDDEN,
        PHYSFS_ERR_NO_WRITE_DIR,
        PHYSFS_ERR_OPEN_FOR_READING,
        PHYSFS_ERR_OPEN_FOR_WRITING,
        PHYSFS_ERR_NOT_A_FILE,
        PHYSFS_ERR_READ_ONLY,
        PHYSFS_ERR_CORRUPT,
        PHYSFS_ERR_SYMLINK_LOOP,
        PHYSFS_ERR_IO,
        PHYSFS_ERR_PERMISSION,
        PHYSFS_ERR_NO_SPACE,
        PHYSFS_ERR_BAD_FILENAME,
        PHYSFS_ERR_BUSY,
        PHYSFS_ERR_DIR_NOT_EMPTY,
        PHYSFS_ERR_OS_ERROR,
        PHYSFS_ERR_DUPLICATE,
        PHYSFS_ERR_BAD_PASSWORD,
        PHYSFS_ERR_APP_CALLBACK
    }

    [PublicAPI]
    public enum PHYSFS_FileType
    {
        PHYSFS_FILETYPE_REGULAR,
        PHYSFS_FILETYPE_DIRECTORY,
        PHYSFS_FILETYPE_SYMLINK,
        PHYSFS_FILETYPE_OTHER
    }

    #endregion

    #region Structs

    [PublicAPI]
    public struct PHYSFS_Allocator
    {
        public delegate* unmanaged[Cdecl]<int> Init;
        public delegate* unmanaged[Cdecl]<void> Deinit;
        public delegate* unmanaged[Cdecl]<ulong, void*> Malloc;
        public delegate* unmanaged[Cdecl]<void*, ulong, void*> Realloc;
        public delegate* unmanaged[Cdecl]<void*, void> Free;
    }

    [PublicAPI]
    public struct PHYSFS_Version
    {
        public byte major;
        public byte minor;
        public byte patch;
    }

    [PublicAPI]
    public struct PHYSFS_Io
    {
        public uint version;
        public void* opaque;
        public delegate* unmanaged[Cdecl]<PHYSFS_Io*, void*, ulong, long> read;
        public delegate* unmanaged[Cdecl]<PHYSFS_Io*, void*, ulong, long> write;
        public delegate* unmanaged[Cdecl]<PHYSFS_Io*, ulong, int> seek;
        public delegate* unmanaged[Cdecl]<PHYSFS_Io*, long> tell;
        public delegate* unmanaged[Cdecl]<PHYSFS_Io*, long> length;
        public delegate* unmanaged[Cdecl]<PHYSFS_Io*, PHYSFS_Io*> duplicate;
        public delegate* unmanaged[Cdecl]<PHYSFS_Io*, int> flush;
        public delegate* unmanaged[Cdecl]<PHYSFS_Io*, void> destroy;
    }

    [PublicAPI]
    public struct PHYSFS_ArchiveInfo
    {
        public byte* extension;
        public byte* description;
        public byte* author;
        public byte* url;
        public int supportsSymlinks;
    }

    [PublicAPI]
    public struct PHYSFS_Archiver
    {
        public uint version;
        public PHYSFS_ArchiveInfo info;

        public delegate* unmanaged[Cdecl]<PHYSFS_Io*, byte*, int, int*, void*> openArchive;

        public delegate* unmanaged[Cdecl]<void*, byte*, delegate* unmanaged[Cdecl]<PHYSFS_File*, string, string,
            PHYSFS_EnumerateCallbackResult>, byte*, void*, PHYSFS_EnumerateCallbackResult> enumerate;

        public delegate* unmanaged[Cdecl]<void*, byte*, PHYSFS_Io*> openRead;

        public delegate* unmanaged[Cdecl]<void*, byte*, PHYSFS_Io*> openWrite;

        public delegate* unmanaged[Cdecl]<void*, byte*, PHYSFS_Io*> openAppend;

        public delegate* unmanaged[Cdecl]<void*, byte*, int> remove;

        public delegate* unmanaged[Cdecl]<void*, byte*, int> mkdir;

        public delegate* unmanaged[Cdecl]<void*, byte*, PHYSFS_Stat*, int> stat;

        public delegate* unmanaged[Cdecl]<void*, void> closeArchive;
    }

    [PublicAPI]
    public struct PHYSFS_Stat
    {
        public long filesize;
        public long modtime;
        public long createtime;
        public long accesstime;
        public PHYSFS_FileType filetype;
        public int readOnly;
    }

    [PublicAPI]
    public struct PHYSFS_AndroidInit
    {
        public void* jnienv;
        public void* context;
    }

    [PublicAPI]
    public struct PHYSFS_File
    {
        public void* opaque;
    }

    #endregion

    #region Functions

    [Obsolete("As of PhysicsFS 2.0, use PHYSFS_mount() instead. This function just wraps it anyhow.")]
    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_addToSearchPath(string newDir, int appendToPath);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_caseFold(uint from, [Out] uint[] to);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_close(PHYSFS_File* handle);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_deinit();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_delete(string filename);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_deregisterArchiver(string ext);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_enumerate(string dir,
        delegate* unmanaged[Cdecl]<void*, byte*, byte*, PHYSFS_EnumerateCallbackResult> c, void* d);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial byte** PHYSFS_enumerateFiles(string dir);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_eof(PHYSFS_File* handle);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_exists(string fname);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial long PHYSFS_fileLength(PHYSFS_File* handle);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_flush(PHYSFS_File* handle);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial void PHYSFS_freeList(void* listVar);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial PHYSFS_Allocator* PHYSFS_getAllocator();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial string PHYSFS_getBaseDir();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial byte** PHYSFS_getCdRomDirs();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial void PHYSFS_getCdRomDirsCallback(delegate* unmanaged[Cdecl]<void*, byte*, void> c, void* d);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial string PHYSFS_getDirSeparator();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial string PHYSFS_getErrorByCode(PHYSFS_ErrorCode code);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial string PHYSFS_getLastError();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial PHYSFS_ErrorCode PHYSFS_getLastErrorCode();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial long PHYSFS_getLastModTime(string filename);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial void PHYSFS_getLinkedVersion(out PHYSFS_Version ver);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial string? PHYSFS_getMountPoint(string dir);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial string? PHYSFS_getPrefDir(string org, string app);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial string? PHYSFS_getRealDir(string filename);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial byte** PHYSFS_getSearchPath();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial void PHYSFS_getSearchPathCallback(delegate* unmanaged[Cdecl]<void*, byte*, void> c, void* d);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial string PHYSFS_getUserDir();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial string? PHYSFS_getWriteDir();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_init(void* argv0);

    [Obsolete("As of PhysicsFS 2.1, use PHYSFS_stat() instead. This function just wraps it anyhow.")]
    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_isDirectory(string fname);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_isInit();

    [Obsolete("As of PhysicsFS 2.1, use PHYSFS_stat() instead. This function just wraps it anyhow.")]
    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_isSymbolicLink();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_mkdir(string dirName);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_mount(string newDir, string? mountPoint, int appendToPath);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_mountHandle(PHYSFS_File* file, string newDir, string? mountPoint,
        int appendToPath);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_mountIo(ref PHYSFS_Io io, string newDir, string? mountPoint, int appendToPath);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_mountMemory(void* buf, ulong len, delegate* unmanaged[Cdecl]<void*, void> del,
        string newDir, string? mountPoint, int appendToPath);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial PHYSFS_File* PHYSFS_openAppend(string filename);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial PHYSFS_File* PHYSFS_openRead(string filename);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial PHYSFS_File* PHYSFS_openWrite(string filename);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial void PHYSFS_permitSymbolicLinks(int allow);

    [Obsolete("As of PhysicsFS 2.1, use PHYSFS_readBytes() instead. This function just wraps it anyhow.")]
    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial long PHYSFS_read(PHYSFS_File* handle, void* buffer, uint objSize, uint objCount);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial long PHYSFS_readBytes(PHYSFS_File* handle, void* buffer, ulong len);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readSBE16(PHYSFS_File* handle, out short val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readSBE32(PHYSFS_File* handle, out int val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readSBE64(PHYSFS_File* handle, out long val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readSLE16(PHYSFS_File* handle, out short val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readSLE32(PHYSFS_File* handle, out int val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readSLE64(PHYSFS_File* handle, out long val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readUBE16(PHYSFS_File* handle, out ushort val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readUBE32(PHYSFS_File* handle, out uint val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readUBE64(PHYSFS_File* handle, out ulong val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readULE16(PHYSFS_File* handle, out ushort val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readULE32(PHYSFS_File* handle, out uint val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_readULE64(PHYSFS_File* handle, out ulong val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_registerArchiver(in PHYSFS_Archiver archiver);

    [Obsolete("As of PhysicsFS 2.1, use PHYSFS_unmount() instead. This function just wraps it anyhow.")]
    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_removeFromSearchPath(string oldDir);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_seek(PHYSFS_File* handle, ulong pos);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_setAllocator(in PHYSFS_Allocator allocator);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_setBuffer(PHYSFS_File* handle, ulong bufsize);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial void PHYSFS_setErrorCode(PHYSFS_ErrorCode code);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_setRoot(string archive, string subdir);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_setSaneConfig(string organization, string appName, string? archiveExt,
        int includeCdRoms, int archivesFirst);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_setWriteDir(string? newDir);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_stat(string fname, out PHYSFS_Stat stat);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial PHYSFS_ArchiveInfo** PHYSFS_supportedArchiveTypes();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial short PHYSFS_swapSBE16(short val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_swapSBE32(int val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial long PHYSFS_swapSBE64(long val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial short PHYSFS_swapSLE16(short val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_swapSLE32(int val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial long PHYSFS_swapSLE64(long val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial ushort PHYSFS_swapUBE16(ushort val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial uint PHYSFS_swapUBE32(uint val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial ulong PHYSFS_swapUBE64(ulong val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial ushort PHYSFS_swapULE16(ushort val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial uint PHYSFS_swapULE32(uint val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial ulong PHYSFS_swapULE64(ulong val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_symbolicLinksPermitted();

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial long PHYSFS_tell(PHYSFS_File* handle);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_unmount(string oldDir);

    [Obsolete("As of PhysicsFS 2.1, use PHYSFS_writeBytes() instead. This function just wraps it anyhow.")]
    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial long PHYSFS_write(PHYSFS_File* handle, void* buffer, uint objSize, uint objCount);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial long PHYSFS_writeBytes(PHYSFS_File* handle, void* buffer, ulong len);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeSBE16(PHYSFS_File* file, short val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeSBE32(PHYSFS_File* file, int val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeSBE64(PHYSFS_File* file, long val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeSLE16(PHYSFS_File* file, short val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeSLE32(PHYSFS_File* file, int val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeSLE64(PHYSFS_File* file, long val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeUBE16(PHYSFS_File* file, ushort val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeUBE32(PHYSFS_File* file, uint val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeUBE64(PHYSFS_File* file, ulong val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeULE16(PHYSFS_File* file, ushort val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeULE32(PHYSFS_File* file, uint val);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int PHYSFS_writeULE64(PHYSFS_File* file, ulong val);

    #endregion
}