using Microsoft.UI.Xaml;
using System;
using System.Runtime.InteropServices;

namespace WinUI3.RtlHelper.Helpers
{
    /// <summary>
    /// Provides extension methods to manage Win32 Window styles for WinUI 3 Applications.
    /// </summary>
    public static class WindowExtensions
    {
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_LAYOUTRTL = 0x00400000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr newProc);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        /// <summary>
        /// Applies or removes Right-To-Left (RTL) layout direction to the Window's TitleBar.
        /// </summary>
        /// <param name="window">The WinUI 3 Window instance.</param>
        /// <param name="isRtl">If set to <c>true</c>, applies RTL layout.</param>
        public static void SetLayoutDirection(this Window window, bool isRtl)
        {
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
            if (hwnd == IntPtr.Zero) return;

            var exStyle = GetWindowLongPtr(hwnd, GWL_EXSTYLE);
            long currentStyle = exStyle.ToInt64();

            long newStyle = isRtl
                ? currentStyle | WS_EX_LAYOUTRTL
                : currentStyle & ~WS_EX_LAYOUTRTL;

            if (currentStyle != newStyle)
            {
                SetWindowLongPtr(hwnd, GWL_EXSTYLE, (IntPtr)newStyle);
            }
        }
    }
}