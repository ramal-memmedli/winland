using System.Drawing;
using System.Text;
using System.Windows;
using static WinLand.Core.WindowsApi;

namespace WinLand.Core
{
    public class WindowLayout
    {
        public WindowTile RootTile { get; set; } = new WindowTile(WindowTileType.VIEW, new VirtualWindow(0));

        public bool Apply(WindowManager windowManager)
        {

            return true;
        }
    }

    public class WindowTile : IVirtualElement
    {
        public WindowTileType Type { get; set; }

        public IVirtualElement FirstChild { get; set; }
        public IVirtualElement LastChild { get; set; }

        public WindowTileOrientation Orientation { get; set; }

        public WindowTile(WindowTileType type, IVirtualElement firstChild, IVirtualElement lastChild = null, WindowTileOrientation orientation = WindowTileOrientation.HORIZONTAL)
        {
        }

        public bool Initialize(WindowTileType type, IVirtualElement firstChild, IVirtualElement lastChild = null, WindowTileOrientation orientation = WindowTileOrientation.HORIZONTAL)
        {
            Type = type;
            FirstChild = firstChild;

            if (lastChild != null)
            {
                LastChild = lastChild;
                Orientation = WindowTileOrientation.HORIZONTAL;
            }
            else
            {
                Orientation = WindowTileOrientation.NONE;
            }

            Orientation = orientation;

            return true;
        }
    }

    public enum WindowTileType
    {
        WINDOW,
        VIEW
    }

    public enum WindowTileOrientation
    {
        HORIZONTAL,
        VERTICAL,
        NONE
    }

    public interface IVirtualElement
    {

    }

    public class VirtualWindow : IVirtualElement
    {
        public IntPtr HWnd;
        public string? Title;
        public int TitleLength;
        public RECT Rect;
        public VirtualWindowState State;

        public VirtualWindow(IntPtr hWnd)
        {
            HWnd = hWnd;
            State = VirtualWindowState.CREATED;
        }
    }

    public enum VirtualWindowState
    {
        CREATED,
        VISIBLE,
        FOREGROUND,
        INACTIVE,
        DESTROYED
    }

    public class WindowManager
    {
        public Dictionary<IntPtr, VirtualWindow> virtualWindows = new Dictionary<IntPtr, VirtualWindow>();

        const int DWMWA_CLOAKED = 14;

        public void GetWindows()
        {
            EnumWindows((hWnd, lParam) =>
            {
                if (IsManagableWindow(hWnd))
                {
                    int titleLength = GetWindowTextLength(hWnd);

                    VirtualWindow window = new VirtualWindow(hWnd);

                    virtualWindows.Add(hWnd, window);
                }
                return true;
            }, IntPtr.Zero);
        }
        public string GetWindowTitle(IntPtr hWnd, int length)
        {
            StringBuilder sb = new StringBuilder(length + 1);

            GetWindowText(hWnd, sb, sb.Capacity);

            return sb.ToString();
        }

        public string GetWindowClass(IntPtr hWnd)
        {
            StringBuilder clsName = new StringBuilder(256);

            GetClassName(hWnd, clsName, clsName.Capacity);

            return clsName.ToString();
        }

        public RECT GetWindowsRect(IntPtr hWnd)
        {
            RECT rect = new RECT();
            GetWindowRect(hWnd, out rect);
            return rect;
        }

        public string GetFocusedWindowTitle()
        {
            IntPtr hwnd = GetForegroundWindow();
            StringBuilder titleSb = new StringBuilder(GetWindowTextLength(hwnd));
            GetWindowText(hwnd, titleSb, titleSb.Capacity);
            return titleSb.ToString();
        }

        public bool IsManagableWindow(IntPtr hWnd)
        {
            if (IsCloaked(hWnd) ||
               !IsWindowVisible(hWnd) ||
               !DoesHaveTitle(hWnd) ||
               IsIconic(hWnd) ||
               !DoesHaveBody(hWnd) ||
               IsBlacklisted(hWnd) ||
               DoesHaveParent(hWnd)
               ) return false;
            else return true;
        }

        public bool DoesHaveTitle(IntPtr hWnd)
        {
            return GetWindowTextLength(hWnd) != 0;
        }

        public bool DoesHaveBody(IntPtr hWnd)
        {
            RECT currentWindowRect = new RECT();

            GetWindowRect(hWnd, out currentWindowRect);

            if (currentWindowRect.Width == 0 || currentWindowRect.Height == 0) return false;

            return true;
        }

        public bool DoesHaveParent(IntPtr hWnd)
        {
            return GetParent(hWnd) != IntPtr.Zero;
        }

        public bool IsBlacklisted(IntPtr hWnd)
        {
            StringBuilder className = new StringBuilder(256);

            GetClassName(hWnd, className, className.Capacity);

            string classNameStr = className.ToString();

            return classNameStr switch
            {
                "Progman" => true,
                "WorkerW" => true,
                "Shell_TrayWnd" => true,
                _ => false
            };
        }

        public bool IsCloaked(IntPtr hWnd)
        {
            int cloaked = 0;

            int hr = DwmGetWindowAttribute(hWnd, DWMWA_CLOAKED, out cloaked, sizeof(int));

            return hr == 0 && cloaked != 0;
        }
    }
}
