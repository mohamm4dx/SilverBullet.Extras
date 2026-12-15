using System.Runtime.InteropServices;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Declares P/Invoke bindings for Windows and Unix native libraries.
/// Stateless and thread-safe; each call inherits the thread-affinity rules of the underlying native API.
/// </summary>
public static class NativeMethods
{
    /// <summary>
    /// Declares Win32 P/Invoke bindings for Kernel32, User32, and Psapi.
    /// Stateless; window-handle calls must run on the thread that owns the target window.
    /// </summary>
    public static class Windows
    {
        /// <summary>
        /// Defines a Win32 RECT with edge coordinates in screen space.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            /// <summary>
            /// Specifies the x-coordinate of the left edge.
            /// </summary>
            public int Left;

            /// <summary>
            /// Specifies the y-coordinate of the top edge.
            /// </summary>
            public int Top;

            /// <summary>
            /// Specifies the x-coordinate of the right edge, exclusive.
            /// </summary>
            public int Right;

            /// <summary>
            /// Specifies the y-coordinate of the bottom edge, exclusive.
            /// </summary>
            public int Bottom;
        }

        /// <summary>
        /// Defines a Win32 POINT with X and Y coordinates in screen space.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            /// <summary>
            /// Specifies the x-coordinate of the point.
            /// </summary>
            public int X;

            /// <summary>
            /// Specifies the y-coordinate of the point.
            /// </summary>
            public int Y;
        }

        #region Methods
        // --- Kernel32 ---

        /// <summary>
        /// Adds a directory to the DLL search path of the calling process.
        /// </summary>
        /// <param name="lpPathName">The directory to add; <see langword="null"/> restores the default search order.</param>
        /// <returns><see langword="true"/> on success; <see langword="false"/> otherwise, with the cause available from <see cref="Marshal.GetLastWin32Error"/>.</returns>
        /// <exception cref="DllNotFoundException">Thrown when kernel32.dll cannot be loaded.</exception>
        [DllImport("kernel32.dll", EntryPoint = "SetDllDirectoryW", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetDllDirectory(string? lpPathName);

        /// <summary>
        /// Loads the specified module into the address space of the calling process.
        /// </summary>
        /// <param name="libname">The module file name or path. Must not be <see langword="null"/>.</param>
        /// <returns>A handle to the loaded module. An invalid handle indicates failure.</returns>
        /// <exception cref="DllNotFoundException">Thrown when kernel32.dll cannot be loaded.</exception>
        [DllImport("kernel32.dll", EntryPoint = "LoadLibraryA", CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern SafeWin32LibraryHandle LoadLibrary(string libname);

        /// <summary>
        /// Retrieves the address of an exported function or variable from a loaded module.
        /// </summary>
        /// <param name="hModule">A handle to a module returned by <see cref="LoadLibrary"/>. Must be valid.</param>
        /// <param name="procName">The export name, or an ordinal encoded as a string. Must not be <see langword="null"/>.</param>
        /// <returns>The export address, or <see cref="IntPtr.Zero"/> when the export does not exist.</returns>
        /// <exception cref="DllNotFoundException">Thrown when kernel32.dll cannot be loaded.</exception>
        [DllImport("kernel32.dll", EntryPoint = "GetProcAddress", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr GetProcAddress(SafeWin32LibraryHandle hModule, string procName);

        /// <summary>
        /// Decrements the reference count of a loaded module and unloads it when the count reaches zero.
        /// </summary>
        /// <param name="hModule">A module handle returned by <c>LoadLibrary</c>. Passing an invalid handle fails.</param>
        /// <returns><see langword="true"/> on success; <see langword="false"/> otherwise.</returns>
        /// <exception cref="DllNotFoundException">Thrown when kernel32.dll cannot be loaded.</exception>
        [DllImport("kernel32.dll", EntryPoint = "FreeLibrary", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FreeLibrary(IntPtr hModule);

        /// <summary>
        /// Retrieves the last-error code set by the most recent failed Win32 call on the current thread.
        /// </summary>
        /// <returns>The calling thread's last-error code; zero indicates no error.</returns>
        /// <exception cref="DllNotFoundException">Thrown when kernel32.dll cannot be loaded.</exception>
        [DllImport("kernel32.dll", EntryPoint = "GetLastError", SetLastError = true)]
        public static extern uint GetLastError();

        /// <summary>
        /// Reserves or commits a region of virtual memory in another process.
        /// </summary>
        /// <param name="hProcess">A process handle with <c>PROCESS_VM_OPERATION</c> access. Must be valid.</param>
        /// <param name="lpAddress">The preferred start address, or <see cref="IntPtr.Zero"/> to let the system choose.</param>
        /// <param name="dwSize">The region size in bytes. Must be greater than zero.</param>
        /// <param name="flAllocationType">The allocation type flags, such as <c>MEM_COMMIT</c> and <c>MEM_RESERVE</c>.</param>
        /// <param name="flProtect">The page protection, such as <c>PAGE_READWRITE</c>.</param>
        /// <returns>The base address of the region, or <see cref="IntPtr.Zero"/> on failure.</returns>
        /// <exception cref="DllNotFoundException">Thrown when kernel32.dll cannot be loaded.</exception>
        // Cross-process memory writes require the caller to own or be authorized for the target process.
        [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
        public static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint flAllocationType, uint flProtect);

        /// <summary>
        /// Writes bytes into the memory of another process.
        /// </summary>
        /// <param name="hProcess">A process handle with <c>PROCESS_VM_WRITE</c> and <c>PROCESS_VM_OPERATION</c> access. Must be valid.</param>
        /// <param name="lpBaseAddress">The destination address in the target process. Must be writable across the full write length.</param>
        /// <param name="lpBuffer">The source bytes. Must not be <see langword="null"/>.</param>
        /// <param name="nSize">The number of bytes to write. Must not exceed <paramref name="lpBuffer"/> length.</param>
        /// <param name="lpNumberOfBytesWritten">Receives the number of bytes written; zero on failure.</param>
        /// <returns><see langword="true"/> when all bytes are written; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="DllNotFoundException">Thrown when kernel32.dll cannot be loaded.</exception>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, UIntPtr nSize, out UIntPtr lpNumberOfBytesWritten);

        /// <summary>
        /// Releases or decommits a region of virtual memory in another process.
        /// </summary>
        /// <param name="hProcess">A process handle with <c>PROCESS_VM_OPERATION</c> access. Must be valid.</param>
        /// <param name="lpAddress">The region start address. For <c>MEM_RELEASE</c>, must be the base address from <see cref="VirtualAllocEx"/>.</param>
        /// <param name="dwSize">The region size in bytes. Must be zero when <paramref name="dwFreeType"/> is <c>MEM_RELEASE</c>.</param>
        /// <param name="dwFreeType">The free operation, such as <c>MEM_RELEASE</c> or <c>MEM_DECOMMIT</c>.</param>
        /// <returns><see langword="true"/> on success; <see langword="false"/> otherwise.</returns>
        /// <exception cref="DllNotFoundException">Thrown when kernel32.dll cannot be loaded.</exception>
        [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint dwFreeType);

        /// <summary>
        /// Retrieves the window handle of the console attached to the calling process.
        /// </summary>
        /// <returns>The console window handle, or <see cref="IntPtr.Zero"/> when no console is attached.</returns>
        /// <exception cref="DllNotFoundException">Thrown when kernel32.dll cannot be loaded.</exception>
        [DllImport("kernel32.dll", EntryPoint = "GetConsoleWindow")]
        public static extern IntPtr GetConsoleWindow();

        // --- User32 ---

        /// <summary>
        /// Finds a child window whose class and title match the specified values, starting after a given sibling.
        /// </summary>
        /// <param name="parentHandle">The parent window. <see cref="IntPtr.Zero"/> searches top-level windows of the desktop.</param>
        /// <param name="childAfter">The sibling to start after. <see cref="IntPtr.Zero"/> starts from the first child.</param>
        /// <param name="className">The window class name or class atom. Must not be <see langword="null"/>.</param>
        /// <param name="windowTitle">The window title to match. <see langword="null"/> matches any title.</param>
        /// <returns>The matching window handle, or <see cref="IntPtr.Zero"/> when no window matches.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "FindWindowExW", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string? windowTitle);

        /// <summary>
        /// Finds a top-level window whose class and title match the specified values.
        /// </summary>
        /// <param name="lpClassName">The class name to match. <see langword="null"/> matches any class.</param>
        /// <param name="lpWindowName">The title to match. <see langword="null"/> matches any title.</param>
        /// <returns>The matching window handle, or <see cref="IntPtr.Zero"/> when no window matches.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindow(string? lpClassName, string? lpWindowName);

        /// <summary>
        /// Sets the title of a window or the text of a control.
        /// </summary>
        /// <param name="hwnd">The window or control handle. Must be valid.</param>
        /// <param name="lpString">The new text. Must not be <see langword="null"/>.</param>
        /// <returns><see langword="true"/> on success; <see langword="false"/> otherwise.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "SetWindowTextW", SetLastError = true, CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetWindowText(IntPtr hwnd, string lpString);

        /// <summary>
        /// Retrieves the length of a window's title text.
        /// </summary>
        /// <param name="hWnd">The window or control handle. Must be valid.</param>
        /// <returns>The title length in characters, excluding the terminating null; zero when the title is empty or the call fails.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "GetWindowTextLengthW", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        /// <summary>
        /// Copies a window's title text into a buffer.
        /// </summary>
        /// <param name="hWnd">The window or control handle. Must be valid.</param>
        /// <param name="lpString">The destination buffer. Its capacity must be at least <paramref name="nMaxCount"/> characters.</param>
        /// <param name="nMaxCount">The buffer capacity in characters, including the terminating null. Must be greater than zero.</param>
        /// <returns>The number of characters copied, excluding the terminating null; zero when the title is empty or the call fails.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "GetWindowTextW", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        /// <summary>
        /// Sets the show state of a window and waits for the change to complete.
        /// </summary>
        /// <param name="hWnd">The window handle. Must be valid.</param>
        /// <param name="nCmdShow">The show command, such as 0 for hide or 5 for show.</param>
        /// <returns><see langword="true"/> if the window was previously visible; <see langword="false"/> if it was previously hidden.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "ShowWindow", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        /// <summary>
        /// Retrieves the thread and process identifiers that created a window.
        /// </summary>
        /// <param name="hWnd">The window handle. Must be valid.</param>
        /// <param name="lpdwProcessId">Receives the owning process identifier; zero when the window handle is invalid.</param>
        /// <returns>The owning thread identifier; zero when the window handle is invalid.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId", SetLastError = true)]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        /// <summary>
        /// Sends a string message to a window and waits for the window procedure to return.
        /// </summary>
        /// <param name="hWnd">The target window handle. Must be valid.</param>
        /// <param name="Msg">The message identifier.</param>
        /// <param name="wParam">The message-specific first parameter.</param>
        /// <param name="lParam">The message-specific string parameter. <see langword="null"/> passes a null pointer.</param>
        /// <returns>The message-specific result.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "SendMessageW", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string? lParam);

        /// <summary>
        /// Sends a message that fills a buffer, such as <c>WM_GETTEXT</c>, and waits for the window procedure to return.
        /// </summary>
        /// <param name="hWnd">The target window handle. Must be valid.</param>
        /// <param name="Msg">The message identifier.</param>
        /// <param name="wParam">The buffer capacity in characters, for messages that copy text.</param>
        /// <param name="lParam">The buffer that receives the result. Must not be <see langword="null"/>.</param>
        /// <returns>The message-specific result; for <c>WM_GETTEXT</c>, the number of characters copied.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, StringBuilder lParam);

        /// <summary>
        /// Sends a message with pointer-sized parameters and waits for the window procedure to return.
        /// </summary>
        /// <param name="hWnd">The target window handle. Must be valid.</param>
        /// <param name="Msg">The message identifier.</param>
        /// <param name="wParam">The message-specific first parameter.</param>
        /// <param name="lParam">The message-specific second parameter.</param>
        /// <returns>The message-specific result.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "SendMessageW", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        /// <summary>
        /// Posts a message to the message queue of the thread that owns a window without waiting for processing.
        /// </summary>
        /// <param name="hWnd">The target window handle. Must be valid.</param>
        /// <param name="Msg">The message identifier.</param>
        /// <param name="wParam">The message-specific first parameter.</param>
        /// <param name="lParam">The message-specific second parameter.</param>
        /// <returns><see langword="true"/> when the message is queued; <see langword="false"/> otherwise.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "PostMessageW", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        /// <summary>
        /// Callback signature for <see cref="EnumChildWindows"/>.
        /// </summary>
        /// <param name="hwnd">A child window handle.</param>
        /// <param name="lParam">The value passed to <see cref="EnumChildWindows"/>.</param>
        /// <returns><see langword="true"/> to continue enumeration; <see langword="false"/> to stop.</returns>
        public delegate bool EnumWindowProc(IntPtr hwnd, IntPtr lParam);

        /// <summary>
        /// Invokes a callback for each direct child window of a parent window.
        /// </summary>
        /// <param name="hwndParent">The parent window handle. Must be valid.</param>
        /// <param name="lpEnumFunc">The callback invoked per child. Must not be <see langword="null"/>.</param>
        /// <param name="lParam">The value forwarded to each callback invocation.</param>
        /// <returns><see langword="true"/> when enumeration completes; <see langword="false"/> when the callback stops it or the call fails.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumChildWindows(IntPtr hwndParent, EnumWindowProc lpEnumFunc, IntPtr lParam);

        /// <summary>
        /// Retrieves the registered class name of a window.
        /// </summary>
        /// <param name="hWnd">The window handle. Must be valid.</param>
        /// <param name="lpClassName">The destination buffer. Must hold at least <paramref name="nMaxCount"/> characters.</param>
        /// <param name="nMaxCount">The buffer capacity in characters. Must be greater than zero.</param>
        /// <returns>The number of characters copied; zero on failure.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        /// <summary>
        /// Brings a window to the foreground and activates it.
        /// </summary>
        /// <param name="hWnd">The window handle. Must be valid.</param>
        /// <returns><see langword="true"/> when the window becomes the foreground window; <see langword="false"/> when the system denies activation.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        /// <summary>
        /// Determines whether a window is minimized.
        /// </summary>
        /// <param name="hWnd">The window handle. Must be valid.</param>
        /// <returns><see langword="true"/> if the window is minimized; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsIconic(IntPtr hWnd);

        /// <summary>
        /// Retrieves the bounding rectangle of a window in screen coordinates.
        /// </summary>
        /// <param name="hWnd">The window handle. Must be valid.</param>
        /// <param name="lpRect">Receives the window rectangle; all members are zero on failure.</param>
        /// <returns><see langword="true"/> on success; <see langword="false"/> otherwise.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "GetWindowRect", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        /// <summary>
        /// Retrieves the handle of the current foreground window.
        /// </summary>
        /// <returns>The foreground window handle; <see cref="IntPtr.Zero"/> when none exists.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
        public static extern IntPtr GetForegroundWindow();

        /// <summary>
        /// Sets the show state of a window without waiting for the target thread to process the change.
        /// </summary>
        /// <param name="hWnd">The window handle. Must be valid.</param>
        /// <param name="nCmdShow">The show command, such as 0 for hide or 5 for show.</param>
        /// <returns><see langword="true"/> if the window was previously visible; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "ShowWindowAsync")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

        /// <summary>
        /// Renders a window into a device context, such as for capturing a screenshot.
        /// </summary>
        /// <param name="hwnd">The window handle. Must be valid.</param>
        /// <param name="hDC">The target device context. Must be valid.</param>
        /// <param name="nFlags">The rendering options; zero renders the full window.</param>
        /// <returns><see langword="true"/> on success; <see langword="false"/> otherwise.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "PrintWindow", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PrintWindow(IntPtr hwnd, IntPtr hDC, uint nFlags);

        /// <summary>
        /// Retrieves the current mouse cursor position in screen coordinates.
        /// </summary>
        /// <param name="lpPoint">Receives the cursor position; zero on failure.</param>
        /// <returns><see langword="true"/> on success; <see langword="false"/> otherwise.</returns>
        /// <exception cref="DllNotFoundException">Thrown when user32.dll cannot be loaded.</exception>
        [DllImport("user32.dll", EntryPoint = "GetCursorPos", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetCursorPos(out POINT lpPoint);

        // --- Psapi ---

        /// <summary>
        /// Trims the working set of a process by moving unused pages out of physical memory.
        /// </summary>
        /// <param name="hProcess">A process handle with <c>PROCESS_QUERY_INFORMATION</c> or <c>PROCESS_QUERY_LIMITED_INFORMATION</c> and <c>PROCESS_SET_QUOTA</c> access. Must be valid.</param>
        /// <returns><see langword="true"/> on success; <see langword="false"/> otherwise.</returns>
        /// <exception cref="DllNotFoundException">Thrown when psapi.dll cannot be loaded.</exception>
        [DllImport("psapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EmptyWorkingSet(IntPtr hProcess);
        #endregion
    }

    /// <summary>
    /// Declares P/Invoke bindings for Unix-like native libraries (glibc, libdl, macOS libSystem).
    /// Stateless; <see cref="GetLastError"/> reads per-thread state and must run on the thread that invoked the failing call.
    /// </summary>
    public static class Unix
    {
        #region Constants
        /// <summary>
        /// Identifies the <c>RTLD_LAZY</c> flag for <see cref="dlopen"/>, which defers symbol resolution until first use.
        /// </summary>
        public const int RTLD_LAZY = 1;

        /// <summary>
        /// Identifies the <c>RTLD_NOW</c> flag for <see cref="dlopen"/>, which resolves all symbols before returning.
        /// </summary>
        public const int RTLD_NOW = 2;
        #endregion

        #region Methods
        // --- libdl ---

        /// <summary>
        /// Loads a shared object and returns a handle to it.
        /// </summary>
        /// <param name="filename">The library name or absolute path. Must not be <see langword="null"/>.</param>
        /// <param name="flags">The resolution flags, such as <see cref="RTLD_NOW"/> or <see cref="RTLD_LAZY"/>.</param>
        /// <returns>A handle to the loaded library. An invalid handle indicates failure; call <see cref="GetLastError"/> for the reason.</returns>
        /// <exception cref="DllNotFoundException">Thrown when the libdl binding cannot be resolved on the host.</exception>
        [DllImport("libdl", EntryPoint = "dlopen", CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern SafeLibdlHandle dlopen(string filename, int flags = RTLD_NOW);

        /// <summary>
        /// Unloads a shared object opened by <see cref="dlopen"/>.
        /// </summary>
        /// <param name="handle">The handle returned by <see cref="dlopen"/>. Must not be used after a successful call.</param>
        /// <returns>Zero on success; non-zero on failure.</returns>
        /// <exception cref="DllNotFoundException">Thrown when the libdl binding cannot be resolved on the host.</exception>
        [DllImport("libdl", EntryPoint = "dlclose", SetLastError = true)]
        public static extern int dlclose(IntPtr handle);

        /// <summary>
        /// Returns the message describing the most recent failure in <c>dlopen</c>, <c>dlsym</c>, or <c>dlclose</c>.
        /// </summary>
        /// <returns>A pointer to the message, or <see cref="IntPtr.Zero"/> when no error is pending.</returns>
        /// <exception cref="DllNotFoundException">Thrown when the libdl binding cannot be resolved on the host.</exception>
        [DllImport("libdl", EntryPoint = "dlerror")]
        public static extern IntPtr dlerror();

        /// <summary>
        /// Resolves the address of a symbol exported by a loaded shared object.
        /// </summary>
        /// <param name="handle">A handle returned by <see cref="dlopen"/>. Must be valid.</param>
        /// <param name="name">The symbol name. Must not be <see langword="null"/>.</param>
        /// <returns>The symbol address, or <see cref="IntPtr.Zero"/> when the symbol is not found.</returns>
        /// <exception cref="DllNotFoundException">Thrown when the libdl binding cannot be resolved on the host.</exception>
        [DllImport("libdl", EntryPoint = "dlsym", CharSet = CharSet.Ansi, ExactSpelling = true)]
        public static extern IntPtr dlsym(SafeLibdlHandle handle, string name);

        /// <summary>
        /// Returns the pending <c>dlerror</c> message as a managed string.
        /// </summary>
        /// <returns>The message text, or <see langword="null"/> when no error is pending.</returns>
        /// <exception cref="DllNotFoundException">Thrown when the libdl binding cannot be resolved on the host.</exception>
        // dlerror clears its state on every call, so read it exactly once after a failed dlopen or dlsym.
        public static string? GetLastError()
        {
            IntPtr errPtr = dlerror();
            return errPtr != IntPtr.Zero ? Marshal.PtrToStringAnsi(errPtr) : null;
        }

        // --- libc ---

        /// <summary>
        /// Returns the process identifier of the calling process.
        /// </summary>
        /// <returns>The process identifier.</returns>
        /// <exception cref="DllNotFoundException">Thrown when the libc binding cannot be resolved on the host.</exception>
        [DllImport("libc", EntryPoint = "getpid", SetLastError = true)]
        public static extern int getpid();

        /// <summary>
        /// Changes the permission bits of a file.
        /// </summary>
        /// <param name="path">The file path. Must not be <see langword="null"/>.</param>
        /// <param name="mode">The permission bits, such as <c>0755</c>.</param>
        /// <returns>Zero on success; -1 on failure.</returns>
        /// <exception cref="DllNotFoundException">Thrown when the libc binding cannot be resolved on the host.</exception>
        [DllImport("libc", EntryPoint = "chmod", SetLastError = true, CharSet = CharSet.Ansi)]
        public static extern int chmod(string path, uint mode);

        // --- Memory (glibc) ---

        /// <summary>
        /// Returns free heap memory at the top of the break to the operating system.
        /// </summary>
        /// <param name="pad">The bytes to keep unreleased; zero releases as much as possible.</param>
        /// <returns>1 when memory was released; 0 otherwise.</returns>
        /// <exception cref="DllNotFoundException">Thrown when the libc binding cannot be resolved on the host.</exception>
        [DllImport("libc", EntryPoint = "malloc_trim")]
        public static extern int MallocTrim(UIntPtr pad);

        // --- Memory (macOS) ---

        /// <summary>
        /// Asks a malloc zone to release unused memory under memory pressure.
        /// </summary>
        /// <param name="zone">The malloc zone to relieve; <see cref="IntPtr.Zero"/> targets the default zone.</param>
        /// <param name="goal">The target number of bytes to release; zero requests as much as possible.</param>
        /// <exception cref="DllNotFoundException">Thrown when libSystem.dylib cannot be loaded.</exception>
        [DllImport("libSystem.dylib", EntryPoint = "malloc_zone_pressure_relief")]
        public static extern void MallocZonePressureRelief(IntPtr zone, UIntPtr goal);
        #endregion
    }
}
