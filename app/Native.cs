// Native helpers for the Smart Transfer app. Compiled at start-up by Add-Type
// (Windows PowerShell 5.1 uses the C# 5 compiler, so no newer syntax here).

using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;

namespace IPhoneTransferApp
{
    [ComImport, Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IShellItem
    {
        [PreserveSig] int BindToHandler(IntPtr pbc, [In] ref Guid bhid, [In] ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppv);
        [PreserveSig] int GetParent(out IShellItem ppsi);
        [PreserveSig] int GetDisplayName(uint sigdnName, out IntPtr ppszName);
        [PreserveSig] int GetAttributes(uint sfgaoMask, out uint psfgaoAttribs);
        [PreserveSig] int Compare(IShellItem psi, uint hint, out int piOrder);
    }

    // Method order must match shobjidl.h exactly.
    [ComImport, Guid("947aab5f-0a5c-4c13-b4d6-4bf7836fc9f8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IFileOperation
    {
        uint Advise(IntPtr pfops);
        void Unadvise(uint dwCookie);
        void SetOperationFlags(uint dwOperationFlags);
        void SetProgressMessage([MarshalAs(UnmanagedType.LPWStr)] string pszMessage);
        void SetProgressDialog(IntPtr popd);
        void SetProperties(IntPtr pproparray);
        void SetOwnerWindow(IntPtr hwndOwner);
        void ApplyPropertiesToItem(IShellItem psiItem);
        void ApplyPropertiesToItems(IntPtr punkItems);
        void RenameItem(IShellItem psiItem, [MarshalAs(UnmanagedType.LPWStr)] string pszNewName, IntPtr pfopsItem);
        void RenameItems(IntPtr pUnkItems, [MarshalAs(UnmanagedType.LPWStr)] string pszNewName);
        void MoveItem(IShellItem psiItem, IShellItem psiDestinationFolder, [MarshalAs(UnmanagedType.LPWStr)] string pszNewName, IntPtr pfopsItem);
        void MoveItems(IntPtr punkItems, IShellItem psiDestinationFolder);
        void CopyItem(IShellItem psiItem, IShellItem psiDestinationFolder, [MarshalAs(UnmanagedType.LPWStr)] string pszCopyName, IntPtr pfopsItem);
        void CopyItems(IntPtr punkItems, IShellItem psiDestinationFolder);
        void DeleteItem(IShellItem psiItem, IntPtr pfopsItem);
        void DeleteItems(IntPtr punkItems);
        uint NewItem(IShellItem psiDestinationFolder, uint dwFileAttributes, [MarshalAs(UnmanagedType.LPWStr)] string pszName, [MarshalAs(UnmanagedType.LPWStr)] string pszTemplateName, IntPtr pfopsItem);
        void PerformOperations();
        [return: MarshalAs(UnmanagedType.Bool)]
        bool GetAnyOperationsAborted();
    }

    public static class Native
    {
        static readonly Guid IID_IShellItem = new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");
        static readonly Guid CLSID_FileOperation = new Guid("3ad05575-8857-4850-9277-11b85bdb8e09");

        const uint SFGAO_CANDELETE = 0x20;
        const uint FOF_SILENT = 0x4;
        const uint FOF_NOCONFIRMATION = 0x10;
        const uint FOF_ALLOWUNDO = 0x40;
        const uint FOF_NOERRORUI = 0x400;
        const uint FOF_WANTNUKEWARNING = 0x4000;
        const uint FOFX_EARLYFAILURE = 0x00100000;

        const uint ES_CONTINUOUS = 0x80000000;
        const uint ES_SYSTEM_REQUIRED = 0x00000001;

        [DllImport("shell32.dll", PreserveSig = false)]
        static extern IShellItem SHCreateItemFromIDList(IntPtr pidl, [In] ref Guid riid);

        [DllImport("shell32.dll", PreserveSig = false)]
        static extern IntPtr SHGetIDListFromObject([MarshalAs(UnmanagedType.IUnknown)] object punk);

        [DllImport("ole32.dll")]
        static extern void CoTaskMemFree(IntPtr p);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GetDiskFreeSpaceEx(string lpDirectoryName, out ulong lpFreeBytesAvailable, out ulong lpTotalNumberOfBytes, out ulong lpTotalNumberOfFreeBytes);

        [DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint esFlags);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SetCurrentProcessExplicitAppUserModelID(string appID);

        // Gives the window its own taskbar button and icon instead of PowerShell's.
        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        // A dark title bar to go with the dark theme (Windows 10 2004 and later; older ones ignore it).
        public static void SetDarkTitleBar(IntPtr hwnd, bool dark)
        {
            try { int on = dark ? 1 : 0; if (DwmSetWindowAttribute(hwnd, 20, ref on, 4) != 0) DwmSetWindowAttribute(hwnd, 19, ref on, 4); }
            catch (Exception) { }
        }

        public static void SetAppId(string appId)
        {
            try { SetCurrentProcessExplicitAppUserModelID(appId); } catch (Exception) { }
        }

        public static IShellItem ItemFromObject(object folderItem)
        {
            IntPtr pidl = SHGetIDListFromObject(folderItem);
            try
            {
                Guid iid = IID_IShellItem;
                return SHCreateItemFromIDList(pidl, ref iid);
            }
            finally { CoTaskMemFree(pidl); }
        }

        // Bytes free for the current user, or -1 when the path cannot be asked.
        public static long GetFreeBytes(string path)
        {
            ulong free, total, totalFree;
            if (!GetDiskFreeSpaceEx(path, out free, out total, out totalFree)) return -1;
            return (long)free;
        }

        public static long GetTotalBytes(string path)
        {
            ulong free, total, totalFree;
            if (!GetDiskFreeSpaceEx(path, out free, out total, out totalFree)) return -1;
            return (long)total;
        }

        // Stops the PC from going to sleep while a long copy runs. Applies to the calling
        // thread, so call it from the thread doing the work, and switch it off again.
        public static void KeepAwake(bool on)
        {
            if (on) SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED);
            else SetThreadExecutionState(ES_CONTINUOUS);
        }

        [StructLayout(LayoutKind.Sequential)]
        struct BY_HANDLE_FILE_INFORMATION
        {
            public uint FileAttributes;
            public System.Runtime.InteropServices.ComTypes.FILETIME CreationTime, LastAccessTime, LastWriteTime;
            public uint VolumeSerialNumber, FileSizeHigh, FileSizeLow, NumberOfLinks, FileIndexHigh, FileIndexLow;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GetFileInformationByHandle(Microsoft.Win32.SafeHandles.SafeFileHandle hFile, out BY_HANDLE_FILE_INFORMATION info);

        static bool TryGetFileId(string path, out string id)
        {
            id = null;
            try
            {
                using (System.IO.FileStream fs = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read,
                           System.IO.FileShare.ReadWrite | System.IO.FileShare.Delete))
                {
                    BY_HANDLE_FILE_INFORMATION info;
                    if (!GetFileInformationByHandle(fs.SafeFileHandle, out info)) return false;
                    id = string.Format("{0:X8}-{1:X8}{2:X8}", info.VolumeSerialNumber, info.FileIndexHigh, info.FileIndexLow);
                    return true;
                }
            }
            catch (Exception) { return false; }
        }

        // True when two paths lead to the very same file on disk - also through junctions,
        // SUBST drives, mapped drives, UNC paths and hard links. Unknown counts as "same",
        // because the caller uses this to refuse a delete.
        public static bool IsSameFile(string a, string b)
        {
            if (string.Equals(System.IO.Path.GetFullPath(a), System.IO.Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase)) return true;
            string ia, ib;
            if (!TryGetFileId(a, out ia) || !TryGetFileId(b, out ib)) return true;
            return ia == ib;
        }

        public static bool CanDelete(object folderItem)
        {
            IShellItem item = ItemFromObject(folderItem);
            try
            {
                uint attributes;
                if (item.GetAttributes(SFGAO_CANDELETE, out attributes) < 0) return false;
                return (attributes & SFGAO_CANDELETE) != 0;
            }
            finally { Marshal.ReleaseComObject(item); }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        static extern IShellItem SHCreateItemFromParsingName([MarshalAs(UnmanagedType.LPWStr)] string pszPath, IntPtr pbc, [In] ref Guid riid);

        // Deletes one shell item without any dialog. Throws when the shell refuses or aborts.
        // allowUndo sends ordinary files to the Recycle Bin; a phone has no Recycle Bin.
        public static void DeleteItem(object folderItem, bool allowUndo)
        {
            Delete(ItemFromObject(folderItem), allowUndo);
        }

        // The same for a file on the PC, by its path.
        public static void DeletePath(string path, bool allowUndo)
        {
            Guid iid = IID_IShellItem;
            Delete(SHCreateItemFromParsingName(path, IntPtr.Zero, ref iid), allowUndo);
        }

        // Several files or folders in one go, without dialogs - except Windows' own warning when
        // one is too big for the Recycle Bin and would be destroyed instead. Items that fail are
        // left alone: the caller looks at what is still there.
        public static void DeletePaths(string[] paths, bool allowUndo)
        {
            IFileOperation op = (IFileOperation)Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_FileOperation));
            System.Collections.Generic.List<IShellItem> items = new System.Collections.Generic.List<IShellItem>();
            try
            {
                uint flags = FOF_SILENT | FOF_NOCONFIRMATION | FOF_NOERRORUI;
                if (allowUndo) flags |= FOF_ALLOWUNDO | FOF_WANTNUKEWARNING;
                op.SetOperationFlags(flags);
                Guid iid = IID_IShellItem;
                foreach (string path in paths)
                {
                    IShellItem item;
                    try { item = SHCreateItemFromParsingName(path, IntPtr.Zero, ref iid); }
                    catch (Exception) { continue; }
                    items.Add(item);
                    op.DeleteItem(item, IntPtr.Zero);
                }
                if (items.Count > 0) { try { op.PerformOperations(); } catch (Exception) { } }
            }
            finally
            {
                Marshal.ReleaseComObject(op);
                foreach (IShellItem item in items) Marshal.ReleaseComObject(item);
            }
        }

        static void Delete(IShellItem item, bool allowUndo)
        {
            IFileOperation op = null;
            try
            {
                op = (IFileOperation)Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_FileOperation));
                uint flags = FOF_SILENT | FOF_NOCONFIRMATION | FOF_NOERRORUI | FOFX_EARLYFAILURE;
                if (allowUndo) flags |= FOF_ALLOWUNDO;
                op.SetOperationFlags(flags);
                op.DeleteItem(item, IntPtr.Zero);
                op.PerformOperations();
                if (op.GetAnyOperationsAborted()) throw new InvalidOperationException("Windows refused or cancelled the delete.");
            }
            finally
            {
                if (op != null) Marshal.ReleaseComObject(op);
                Marshal.ReleaseComObject(item);
            }
        }
    }

    [ComImport, Guid("70629033-e363-4a28-a567-0db78006e6d7"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IEnumShellItems
    {
        [PreserveSig] int Next(uint celt, [MarshalAs(UnmanagedType.Interface)] out IShellItem rgelt, out uint pceltFetched);
        [PreserveSig] int Skip(uint celt);
        [PreserveSig] int Reset();
        [PreserveSig] int Clone(out IEnumShellItems ppenum);
    }

    // Thrown by the engine when the source stopped answering in the middle of a read.
    public class SourceStuckException : System.IO.IOException
    {
        public SourceStuckException(string message) : base(message) { HResult = 0; }   // no error code: nothing failed, it just stopped
    }

    // Shell plumbing the background threads below use. Everything here runs on the thread that
    // calls it, so a phone that stops answering only ever blocks that thread.
    static class Shell
    {
        public static readonly Guid IID_IShellItem = new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");
        public static readonly Guid IID_IStream = new Guid("0000000c-0000-0000-C000-000000000046");
        public static readonly Guid IID_IEnumShellItems = new Guid("70629033-e363-4a28-a567-0db78006e6d7");
        public static readonly Guid BHID_Stream = new Guid("1CEBB3AB-7C10-499a-A417-92CA16C4CB83");
        public static readonly Guid BHID_EnumItems = new Guid("94F60519-2850-4924-AA5A-D15E84868039");
        public static readonly Guid FOLDERID_ComputerFolder = new Guid("0AC0837C-BBF8-452A-850D-79D08E667CA7");
        public static readonly Guid CLSID_FileOperation = new Guid("3ad05575-8857-4850-9277-11b85bdb8e09");

        [DllImport("shell32.dll", PreserveSig = false)]
        public static extern IShellItem SHCreateItemFromIDList(IntPtr pidl, [In] ref Guid riid);

        [DllImport("shell32.dll", PreserveSig = false)]
        public static extern IntPtr SHGetIDListFromObject([MarshalAs(UnmanagedType.IUnknown)] object punk);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        public static extern IShellItem SHCreateItemFromParsingName([MarshalAs(UnmanagedType.LPWStr)] string pszPath, IntPtr pbc, [In] ref Guid riid);

        [DllImport("shell32.dll", PreserveSig = false)]
        public static extern IShellItem SHGetKnownFolderItem([In] ref Guid rfid, uint dwFlags, IntPtr hToken, [In] ref Guid riid);

        [DllImport("ole32.dll")]
        public static extern void CoTaskMemFree(IntPtr p);

        [DllImport("shell32.dll")]
        public static extern IntPtr ILClone(IntPtr pidl);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        public static extern int SHCreateItemFromRelativeName(IShellItem parent, [MarshalAs(UnmanagedType.LPWStr)] string name, IntPtr pbc, [In] ref Guid riid, out IShellItem item);

        // The address of a shell item as plain memory (to free with CoTaskMemFree): from a
        // Shell.Application FolderItem, or from an ItemRef found by ItemLocator.
        public static IntPtr PidlOf(object item)
        {
            ItemRef r = item as ItemRef;
            if (r != null) return ILClone(r.Pidl);
            return SHGetIDListFromObject(item);
        }

        // A child by its name: asked for directly, or - when the folder cannot do that - found by listing it.
        public static IShellItem ChildByName(IShellItem folder, string name)
        {
            Guid iid = IID_IShellItem;
            IShellItem found;
            try { if (SHCreateItemFromRelativeName(folder, name, IntPtr.Zero, ref iid, out found) >= 0 && found != null) return found; }
            catch (Exception) { }
            return Child(folder, name);
        }

        public static void Release(object o)
        {
            if (o != null) { try { Marshal.ReleaseComObject(o); } catch (Exception) { } }
        }

        public static string Name(IShellItem item, uint sigdn)
        {
            IntPtr p;
            if (item.GetDisplayName(sigdn, out p) < 0 || p == IntPtr.Zero) return "";
            try { return Marshal.PtrToStringUni(p); }
            finally { CoTaskMemFree(p); }
        }

        // The first child of a shell folder whose name passes the test, or null.
        public static IShellItem Child(IShellItem folder, string name)
        {
            Guid bhid = BHID_EnumItems, iid = IID_IEnumShellItems;
            object o;
            if (folder.BindToHandler(IntPtr.Zero, ref bhid, ref iid, out o) < 0 || o == null) return null;
            IEnumShellItems e = (IEnumShellItems)o;
            try
            {
                while (true)
                {
                    IShellItem child; uint fetched;
                    if (e.Next(1, out child, out fetched) != 0 || fetched == 0 || child == null) return null;
                    // The name as the folder lists it (Shell.Application's FolderItem.Name), or the plain display name.
                    if (name == null
                        || string.Equals(Name(child, 0 /* SIGDN_NORMALDISPLAY */), name, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(Name(child, 0x80080001 /* SIGDN_PARENTRELATIVE */), name, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(Name(child, 0x80031001 /* SIGDN_PARENTRELATIVEEDITING: with the extension */), name, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(Name(child, 0x80018001 /* SIGDN_PARENTRELATIVEPARSING */), name, StringComparison.OrdinalIgnoreCase)) return child;
                    Release(child);
                }
            }
            finally { Release(e); }
        }

        public static Thread StartThread(ThreadStart body, string name)
        {
            Thread t = new Thread(body);
            t.IsBackground = true;                 // never keeps the app open
            t.SetApartmentState(ApartmentState.STA);
            t.Name = name;
            t.Start();
            return t;
        }
    }

    // Reads one source file start to end on a thread of its own: hashing on the way, keeping
    // the first bytes (to recognise the file type), and writing a copy when a target is given.
    //
    // Why a thread of its own: a phone can stop answering in the middle of a read, and the
    // read then simply never returns - no error, no timeout, and it cannot be interrupted.
    // The engine watches the byte count instead, and walks away from a read that stopped
    // moving, so it can tell the user and carry on instead of hanging with them.
    //
    // ShellCopy is the same idea for Explorer's own copy (the last-resort engine).
    public sealed class SourceTask
    {
        const int BufferSize = 4 * 1024 * 1024;
        static readonly System.Collections.Generic.Stack<byte[]> Buffers = new System.Collections.Generic.Stack<byte[]>();
        static int _unfinished;

        // Tasks whose thread has not returned yet - including ones the engine walked away from.
        public static int Unfinished { get { return Thread.VolatileRead(ref _unfinished); } }

        readonly ManualResetEvent _finished = new ManualResetEvent(false);
        IntPtr _pidl = IntPtr.Zero;
        string _path, _target, _copyTo;
        long _bytes;
        volatile bool _abandoned, _failed;
        volatile Exception _writeError;
        struct Chunk { public byte[] Data; public int Count; }
        System.Collections.Concurrent.BlockingCollection<Chunk> _chunks;

        public long Expected = -1;
        public string Sha;
        public byte[] Head;
        public Exception Error;
        public long Bytes { get { return Interlocked.Read(ref _bytes); } }
        public bool Wait(int milliseconds) { return _finished.WaitOne(milliseconds); }

        // Stops at the next chunk; a read that is stuck inside the phone is left behind, and its
        // half-written target is removed if it ever comes back.
        public void Abandon() { _abandoned = true; }

        // Exactly one of folderItem (a shell item, on a phone) or path (a file on the PC).
        public static SourceTask Read(object folderItem, string path, string target)
        {
            SourceTask t = new SourceTask();
            if (!string.IsNullOrEmpty(path)) t._path = path;
            else t._pidl = Shell.PidlOf(folderItem);   // plain memory: fine to hand to another thread
            if (!string.IsNullOrEmpty(target)) t._target = target;
            t.Begin(t.RunRead, "source read");
            return t;
        }

        public static SourceTask ShellCopy(object folderItem, string intoFolder)
        {
            SourceTask t = new SourceTask();
            t._pidl = Shell.PidlOf(folderItem);
            t._copyTo = intoFolder;
            t.Begin(t.RunShellCopy, "explorer copy");
            return t;
        }

        void Begin(ThreadStart body, string name)
        {
            Interlocked.Increment(ref _unfinished);
            try { Shell.StartThread(body, name); }
            catch (Exception) { Interlocked.Decrement(ref _unfinished); Free(); throw; }
        }

        void Free()
        {
            if (_pidl != IntPtr.Zero) { Shell.CoTaskMemFree(_pidl); _pidl = IntPtr.Zero; }
        }

        void Finish()
        {
            Free();
            Interlocked.Decrement(ref _unfinished);
            _finished.Set();
        }

        static byte[] RentBuffer()
        {
            lock (Buffers) { if (Buffers.Count > 0) return Buffers.Pop(); }
            return new byte[BufferSize];
        }

        static void ReturnBuffer(byte[] b)
        {
            lock (Buffers) { if (Buffers.Count < 8) Buffers.Push(b); }
        }

        // The reading thread. With a target, the bytes go through a short queue to a second
        // thread that writes and hashes them - so a slow disk never holds up the phone (a
        // phone hands over ~25 MB/s; a laptop hard disk writing in between halves that).
        void RunRead()
        {
            System.IO.FileStream fileIn = null;
            IShellItem item = null;
            IStream stream = null;
            IntPtr pRead = IntPtr.Zero;
            System.Security.Cryptography.SHA256 sha = null;
            Thread writer = null;
            byte[] buffer = null;
            bool clean = false;
            try
            {
                if (_path != null)
                {
                    fileIn = new System.IO.FileStream(_path, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read, 65536, System.IO.FileOptions.SequentialScan);
                    Expected = fileIn.Length;
                }
                else
                {
                    Guid iidItem = Shell.IID_IShellItem;
                    item = Shell.SHCreateItemFromIDList(_pidl, ref iidItem);
                    Guid bhid = Shell.BHID_Stream, iid = Shell.IID_IStream;
                    object o;
                    int hr = item.BindToHandler(IntPtr.Zero, ref bhid, ref iid, out o);
                    if (hr != 0) Marshal.ThrowExceptionForHR(hr);
                    stream = (IStream)o;
                    try
                    {
                        System.Runtime.InteropServices.ComTypes.STATSTG st;
                        stream.Stat(out st, 1 /* STATFLAG_NONAME */);
                        Expected = st.cbSize;
                    }
                    catch (Exception) { Expected = -1; }
                    pRead = Marshal.AllocHGlobal(8);
                }
                if (_target != null)
                {
                    _chunks = new System.Collections.Concurrent.BlockingCollection<Chunk>(6);
                    writer = new Thread(RunWrite);
                    writer.IsBackground = true;
                    writer.Name = "copy writer";
                    writer.Start();
                }
                else sha = new System.Security.Cryptography.SHA256CryptoServiceProvider();
                while (true)
                {
                    if (_abandoned) throw new OperationCanceledException();
                    if (_writeError != null) throw _writeError;
                    buffer = RentBuffer();
                    int n;
                    if (fileIn != null) n = fileIn.Read(buffer, 0, buffer.Length);
                    else
                    {
                        Marshal.WriteInt32(pRead, 0);
                        stream.Read(buffer, buffer.Length, pRead);
                        n = Marshal.ReadInt32(pRead);
                    }
                    if (_abandoned) { buffer = null; throw new OperationCanceledException(); }   // that buffer is never used again
                    if (n <= 0) { ReturnBuffer(buffer); buffer = null; break; }
                    if (Head == null) { byte[] h = new byte[Math.Min(32, n)]; Array.Copy(buffer, h, h.Length); Head = h; }
                    if (writer != null)
                    {
                        Chunk c = new Chunk(); c.Data = buffer; c.Count = n;
                        buffer = null;
                        while (!_chunks.TryAdd(c, 200))
                        {
                            if (_abandoned) throw new OperationCanceledException();
                            if (_writeError != null) throw _writeError;
                        }
                    }
                    else
                    {
                        sha.TransformBlock(buffer, 0, n, null, 0);
                        ReturnBuffer(buffer); buffer = null;
                    }
                    Interlocked.Add(ref _bytes, n);
                }
                if (writer != null)
                {
                    _chunks.CompleteAdding();
                    while (!writer.Join(200)) { if (_abandoned) throw new OperationCanceledException(); }
                    if (_writeError != null) throw _writeError;
                }
                else
                {
                    sha.TransformFinalBlock(new byte[0], 0, 0);
                    Sha = BitConverter.ToString(sha.Hash).Replace("-", "");
                }
                clean = true;
            }
            catch (Exception e) { Error = e; }
            finally
            {
                if (!clean) _failed = true;   // tells the writer to stop and remove the half-written file
                if (_chunks != null && !_chunks.IsAddingCompleted) { try { _chunks.CompleteAdding(); } catch (Exception) { } }
                if (fileIn != null) { try { fileIn.Dispose(); } catch (Exception) { } }
                Shell.Release(stream);
                Shell.Release(item);
                if (pRead != IntPtr.Zero) Marshal.FreeHGlobal(pRead);
                if (sha != null) sha.Dispose();
                if (buffer != null && !_abandoned) ReturnBuffer(buffer);
                Finish();
            }
        }

        // The writing thread: takes the chunks in order, writes and hashes them. It ends by
        // itself when the reader is done, failed, or was left behind stuck inside the phone.
        void RunWrite()
        {
            System.IO.FileStream output = null;
            System.Security.Cryptography.SHA256 sha = null;
            bool clean = false;
            try
            {
                // ShareDelete: the engine can remove the file even while a stuck thread holds it.
                output = new System.IO.FileStream(_target, System.IO.FileMode.Create, System.IO.FileAccess.Write,
                    System.IO.FileShare.Read | System.IO.FileShare.Delete, 1024 * 1024, System.IO.FileOptions.SequentialScan);
                sha = new System.Security.Cryptography.SHA256CryptoServiceProvider();
                while (true)
                {
                    Chunk c;
                    if (!_chunks.TryTake(out c, 200))
                    {
                        if (_abandoned || _failed) return;
                        if (_chunks.IsCompleted) break;
                        continue;
                    }
                    output.Write(c.Data, 0, c.Count);
                    sha.TransformBlock(c.Data, 0, c.Count, null, 0);
                    ReturnBuffer(c.Data);
                }
                if (_abandoned || _failed) return;
                output.Flush();
                sha.TransformFinalBlock(new byte[0], 0, 0);
                Sha = BitConverter.ToString(sha.Hash).Replace("-", "");
                clean = true;
            }
            catch (Exception e) { _writeError = e; }
            finally
            {
                if (output != null) { try { output.Dispose(); } catch (Exception) { } }
                if (!clean) { try { System.IO.File.Delete(_target); } catch (Exception) { } }
                if (sha != null) sha.Dispose();
            }
        }

        void RunShellCopy()
        {
            IShellItem item = null, folder = null;
            IFileOperation op = null;
            try
            {
                Guid iid = Shell.IID_IShellItem;
                item = Shell.SHCreateItemFromIDList(_pidl, ref iid);
                folder = Shell.SHCreateItemFromParsingName(_copyTo, IntPtr.Zero, ref iid);
                op = (IFileOperation)Activator.CreateInstance(Type.GetTypeFromCLSID(Shell.CLSID_FileOperation));
                // silent, no confirmations, no error dialogs, no "create folder?" prompt, stop at the first failure
                op.SetOperationFlags(0x4 | 0x10 | 0x200 | 0x400 | 0x00100000);
                op.CopyItem(item, folder, null, IntPtr.Zero);
                op.PerformOperations();
                if (op.GetAnyOperationsAborted()) throw new InvalidOperationException("Explorer's copy was cancelled or refused.");
            }
            catch (Exception e) { Error = e; }
            finally
            {
                Shell.Release(op);
                Shell.Release(folder);
                Shell.Release(item);
                Finish();
            }
        }
    }

    // Is the phone there, unlocked and answering? Asked on a thread of its own, from the top
    // of This PC, so a phone that has stopped answering cannot block the engine.
    public sealed class DeviceProbe
    {
        static readonly object Gate = new object();
        static DeviceProbe _current;
        readonly ManualResetEvent _finished = new ManualResetEvent(false);
        string _device, _storage;

        // 1 = there and lists files, 0 = missing, locked or empty, -1 = no answer yet
        public int Result = -1;
        public bool Wait(int milliseconds) { return _finished.WaitOne(milliseconds); }

        // When an earlier probe has not come back yet, that one is returned again rather than
        // piling up threads that wait on the same stuck phone.
        public static DeviceProbe Start(string device, string storage)
        {
            lock (Gate)
            {
                if (_current != null && !_current.Wait(0)) return _current;
                DeviceProbe p = new DeviceProbe();
                p._device = device; p._storage = storage;
                _current = p;
                Shell.StartThread(p.Run, "device probe");
                return p;
            }
        }

        void Run()
        {
            IShellItem computer = null, device = null, storage = null, first = null;
            int result = 0;
            try
            {
                Guid rfid = Shell.FOLDERID_ComputerFolder, iid = Shell.IID_IShellItem;
                computer = Shell.SHGetKnownFolderItem(ref rfid, 0, IntPtr.Zero, ref iid);
                device = Shell.Child(computer, _device);
                if (device != null) storage = Shell.Child(device, _storage);
                if (storage != null) first = Shell.Child(storage, null);
                if (first != null) result = 1;
            }
            catch (Exception) { result = 0; }
            finally
            {
                Shell.Release(first); Shell.Release(storage); Shell.Release(device); Shell.Release(computer);
                Result = result;
                _finished.Set();
            }
        }
    }

    // Thrown by the engine when the user pressed "Skip this file".
    public class SkippedException : System.IO.IOException
    {
        public SkippedException(string message) : base(message) { HResult = 0; }
    }

    // A file on the phone, found again after a hiccup. Stands in for a shell item.
    public sealed class ItemRef
    {
        internal IntPtr Pidl;
        public bool IsFileSystem { get { return false; } }
        public bool IsFolder { get { return false; } }
        ~ItemRef() { if (Pidl != IntPtr.Zero) { Shell.CoTaskMemFree(Pidl); Pidl = IntPtr.Zero; } }
    }

    // Finds a file on the phone by its place (device, storage, folders, name) on a thread of
    // its own - walking a phone that has stopped answering would otherwise hang the engine.
    public sealed class ItemLocator
    {
        readonly ManualResetEvent _finished = new ManualResetEvent(false);
        string _device, _storage, _name;
        string[] _folders;
        public ItemRef Result;
        public Exception Error;
        public bool Wait(int milliseconds) { return _finished.WaitOne(milliseconds); }

        public static ItemLocator Start(string device, string storage, string[] folders, string name)
        {
            ItemLocator l = new ItemLocator();
            l._device = device; l._storage = storage; l._folders = folders ?? new string[0]; l._name = name;
            Shell.StartThread(l.Run, "item locator");
            return l;
        }

        void Run()
        {
            System.Collections.Generic.List<IShellItem> held = new System.Collections.Generic.List<IShellItem>();
            try
            {
                Guid rfid = Shell.FOLDERID_ComputerFolder, iid = Shell.IID_IShellItem;
                IShellItem at = Shell.SHGetKnownFolderItem(ref rfid, 0, IntPtr.Zero, ref iid);
                held.Add(at);
                at = Shell.Child(at, _device);
                if (at == null) throw new System.IO.IOException("the phone is not connected");
                held.Add(at);
                at = Shell.Child(at, _storage);
                if (at == null) throw new System.IO.IOException("the phone is locked");
                held.Add(at);
                foreach (string part in _folders)
                {
                    if (string.IsNullOrEmpty(part)) continue;
                    at = Shell.ChildByName(at, part);
                    if (at == null) throw new System.IO.FileNotFoundException("the folder '" + part + "' is no longer there");
                    held.Add(at);
                }
                at = Shell.ChildByName(at, _name);
                if (at == null) throw new System.IO.FileNotFoundException("'" + _name + "' is no longer there");
                held.Add(at);
                ItemRef r = new ItemRef();
                r.Pidl = Shell.SHGetIDListFromObject(at);
                Result = r;
            }
            catch (Exception e) { Error = e; }
            finally
            {
                foreach (IShellItem i in held) Shell.Release(i);
                _finished.Set();
            }
        }
    }

    // The last steps of a copy, done in the background while the next file is already being
    // read: force the staged file onto the disk, read it back and compare it with what was
    // received, give it the original's dates, and only then move it into place (under a free
    // name - nothing is ever overwritten). One file at a time, in the order they came.
    public sealed class FinishTask
    {
        static readonly System.Collections.Concurrent.BlockingCollection<FinishTask> Queue = new System.Collections.Concurrent.BlockingCollection<FinishTask>();
        static Thread _worker;
        static int _pending;
        static long _pendingBytes;
        public static int Pending { get { return Thread.VolatileRead(ref _pending); } }
        public static long PendingBytes { get { return Interlocked.Read(ref _pendingBytes); } }

        readonly ManualResetEvent _finished = new ManualResetEvent(false);
        string _staging, _sha, _directory, _landing;
        long _size, _modTicks, _creTicks;
        bool _readBack;
        long _read;

        public object Tag;            // whatever the engine wants back with the result
        public string FinalPath;
        public bool Renamed;
        public Exception Error;
        public double Seconds;
        public long BytesRead { get { return Interlocked.Read(ref _read); } }
        public bool IsDone { get { return _finished.WaitOne(0); } }
        public bool Wait(int milliseconds) { return _finished.WaitOne(milliseconds); }

        // Ticks are UTC; 0 = unknown.
        public static FinishTask Start(string staging, string sha, long size, bool readBack, string directory, string landing, long modTicks, long creTicks, object tag)
        {
            FinishTask t = new FinishTask();
            t._staging = staging; t._sha = sha; t._size = size; t._readBack = readBack;
            t._directory = directory; t._landing = landing; t._modTicks = modTicks; t._creTicks = creTicks; t.Tag = tag;
            lock (Queue)
            {
                if (_worker == null)
                {
                    _worker = new Thread(Work);
                    _worker.IsBackground = true;
                    _worker.Name = "copy finisher";
                    _worker.Start();
                }
            }
            Interlocked.Increment(ref _pending);
            Interlocked.Add(ref _pendingBytes, size);
            Queue.Add(t);
            return t;
        }

        static void Work()
        {
            byte[] buffer = new byte[1024 * 1024];
            while (true)
            {
                FinishTask t = Queue.Take();
                System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
                try { t.Run(buffer); }
                catch (Exception e)
                {
                    t.Error = e;
                    try { System.IO.File.Delete(t._staging); } catch (Exception) { }
                }
                t.Seconds = sw.Elapsed.TotalSeconds;
                Interlocked.Decrement(ref _pending);
                Interlocked.Add(ref _pendingBytes, -t._size);
                t._finished.Set();
            }
        }

        void Run(byte[] buffer)
        {
            using (System.IO.FileStream f = new System.IO.FileStream(_staging, System.IO.FileMode.Open, System.IO.FileAccess.ReadWrite, System.IO.FileShare.Read, 4096, System.IO.FileOptions.SequentialScan))
            {
                if (f.Length != _size) throw new System.IO.IOException(string.Format("the staged file holds {0} bytes, expected {1}", f.Length, _size));
                f.Flush(true);
                if (_readBack)
                {
                    using (System.Security.Cryptography.SHA256 sha = new System.Security.Cryptography.SHA256CryptoServiceProvider())
                    {
                        int n;
                        while ((n = f.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            sha.TransformBlock(buffer, 0, n, null, 0);
                            Interlocked.Add(ref _read, n);
                        }
                        sha.TransformFinalBlock(buffer, 0, 0);
                        string again = BitConverter.ToString(sha.Hash).Replace("-", "");
                        if (!string.Equals(again, _sha, StringComparison.OrdinalIgnoreCase))
                            throw new System.IO.InvalidDataException("the copy read back from disk differs from what was received");
                    }
                }
            }
            try
            {
                if (_modTicks > 0) System.IO.File.SetLastWriteTimeUtc(_staging, new DateTime(_modTicks, DateTimeKind.Utc));
                long cre = _creTicks > 0 ? _creTicks : _modTicks;
                if (cre > 0) System.IO.File.SetCreationTimeUtc(_staging, new DateTime(cre, DateTimeKind.Utc));
            }
            catch (Exception) { }

            System.IO.Directory.CreateDirectory(_directory);
            string final = _landing;
            if (System.IO.File.Exists(final) || System.IO.Directory.Exists(final))
            {
                string dir = System.IO.Path.GetDirectoryName(_landing);
                string stem = System.IO.Path.GetFileNameWithoutExtension(_landing);
                string ext = System.IO.Path.GetExtension(_landing);
                for (int n = 1; ; n++)
                {
                    final = System.IO.Path.Combine(dir, string.Format("{0}_{1}{2}", stem, n, ext));
                    if (!System.IO.File.Exists(final) && !System.IO.Directory.Exists(final)) break;
                }
                Renamed = true;
            }
            try { System.IO.File.Move(_staging, final); }
            catch (Exception)
            {
                if (System.IO.File.Exists(final)) throw;
                System.IO.File.Copy(_staging, final, false);
                System.IO.File.Delete(_staging);
            }
            FinalPath = final;
        }
    }

    // Hashes a list of files on the PC ahead of the check that needs them. On a hard disk one
    // file at a time is fastest (two at once make the head jump back and forth); on an SSD the
    // processor is the limit, so more threads join in once the first one shows the disk is fast.
    public sealed class HashAhead
    {
        sealed class Slot { public string Path; public string Sha; public Exception Error; public readonly ManualResetEvent Done = new ManualResetEvent(false); }
        readonly System.Collections.Generic.Dictionary<string, Slot> _byPath = new System.Collections.Generic.Dictionary<string, Slot>(StringComparer.OrdinalIgnoreCase);
        readonly System.Collections.Generic.List<Slot> _order = new System.Collections.Generic.List<Slot>();
        int _next = -1, _threads;
        long _bytes;
        volatile bool _stop;
        readonly int _maxThreads;
        readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();

        public int Threads { get { return Thread.VolatileRead(ref _threads); } }
        public long BytesDone { get { return Interlocked.Read(ref _bytes); } }

        public HashAhead(string[] paths, int maxThreads)
        {
            foreach (string p in paths)
            {
                if (string.IsNullOrEmpty(p) || _byPath.ContainsKey(p)) continue;
                Slot s = new Slot(); s.Path = p;
                _byPath[p] = s; _order.Add(s);
            }
            _maxThreads = Math.Max(1, maxThreads);
            AddThread();
        }

        void AddThread()
        {
            Interlocked.Increment(ref _threads);
            Thread t = new Thread(Work);
            t.IsBackground = true;
            t.Name = "hash ahead";
            t.Start();
        }

        public bool Contains(string path) { return _byPath.ContainsKey(path); }
        public bool Wait(string path, int milliseconds) { return _byPath[path].Done.WaitOne(milliseconds); }
        public string Sha(string path) { return _byPath[path].Sha; }
        public Exception Error(string path) { return _byPath[path].Error; }
        public void Stop() { _stop = true; }

        void Work()
        {
            byte[] buffer = new byte[1024 * 1024];
            bool grew = false;
            while (!_stop)
            {
                int i = Interlocked.Increment(ref _next);
                if (i >= _order.Count) return;
                Slot s = _order[i];
                try
                {
                    using (System.IO.FileStream f = new System.IO.FileStream(s.Path, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read, 65536, System.IO.FileOptions.SequentialScan))
                    using (System.Security.Cryptography.SHA256 sha = new System.Security.Cryptography.SHA256CryptoServiceProvider())
                    {
                        int n;
                        while ((n = f.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            if (_stop) throw new OperationCanceledException();
                            sha.TransformBlock(buffer, 0, n, null, 0);
                            Interlocked.Add(ref _bytes, n);
                        }
                        sha.TransformFinalBlock(buffer, 0, 0);
                        s.Sha = BitConverter.ToString(sha.Hash).Replace("-", "");
                    }
                }
                catch (Exception e) { s.Error = e; }
                s.Done.Set();

                // A fast disk (well over what a hard disk can do): let more threads help, once.
                if (!grew && _maxThreads > 1 && Threads == 1)
                {
                    long done = BytesDone;
                    double seconds = _clock.Elapsed.TotalSeconds;
                    if (done >= 192L * 1024 * 1024 && seconds > 0.2)
                    {
                        grew = true;
                        if (done / seconds >= 230.0 * 1024 * 1024) { for (int k = 1; k < _maxThreads; k++) AddThread(); }
                    }
                }
            }
        }
    }

    // One row in the folder lists. Change notification lets the window update in place.
    public class Row : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        void Set<T>(ref T field, T value, string name)
        {
            if (object.Equals(field, value)) return;
            field = value;
            PropertyChangedEventHandler h = PropertyChanged;
            if (h != null) h(this, new PropertyChangedEventArgs(name));
        }

        string _name = ""; public string Name { get { return _name; } set { Set(ref _name, value, "Name"); } }
        bool _selected; public bool Selected { get { return _selected; } set { Set(ref _selected, value, "Selected"); } }
        bool _canSelect = true; public bool CanSelect { get { return _canSelect; } set { Set(ref _canSelect, value, "CanSelect"); } }
        string _dates = ""; public string Dates { get { return _dates; } set { Set(ref _dates, value, "Dates"); } }
        string _files = ""; public string Files { get { return _files; } set { Set(ref _files, value, "Files"); } }
        string _photos = ""; public string Photos { get { return _photos; } set { Set(ref _photos, value, "Photos"); } }
        string _videos = ""; public string Videos { get { return _videos; } set { Set(ref _videos, value, "Videos"); } }
        string _other = ""; public string Other { get { return _other; } set { Set(ref _other, value, "Other"); } }
        string _size = ""; public string Size { get { return _size; } set { Set(ref _size, value, "Size"); } }
        string _status = ""; public string Status { get { return _status; } set { Set(ref _status, value, "Status"); } }
        // Status colours are kept as their light-theme text; in the dark theme they are shown through ColorMap.
        public static System.Collections.Generic.Dictionary<string, string> ColorMap;
        string _statusColor = "#64748B";
        public string StatusColor
        {
            get { System.Collections.Generic.Dictionary<string, string> m = ColorMap; string v; if (m != null && _statusColor != null && m.TryGetValue(_statusColor.ToUpperInvariant(), out v)) return v; return _statusColor; }
            set { Set(ref _statusColor, value, "StatusColor"); }
        }
        public void RefreshColor() { PropertyChangedEventHandler h = PropertyChanged; if (h != null) h(this, new PropertyChangedEventArgs("StatusColor")); }
        string _note = ""; public string Note { get { return _note; } set { Set(ref _note, value, "Note"); } }
        string _phone = ""; public string Phone { get { return _phone; } set { Set(ref _phone, value, "Phone"); } }
        string _laptop = ""; public string Laptop { get { return _laptop; } set { Set(ref _laptop, value, "Laptop"); } }
        double _percent; public double Percent { get { return _percent; } set { Set(ref _percent, value, "Percent"); } }
        string _types = ""; public string Types { get { return _types; } set { Set(ref _types, value, "Types"); } }

        // Plain numbers for the window's own arithmetic (not shown directly).
        public long Bytes;
        public long FileCount;
        public long BytesToCopy;
        public long FilesToCopy;
        public long PresentFiles;
        public bool Scanned;
        public bool Recommended;
        public bool Verified;
        public string Sort = "";
    }
}
