using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static ConsoleApp1.Program;

namespace ConsoleApp1
{
    internal class Program
    {
        // SET API

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, UFlags uFlags);

        // GET API

        [DllImport("user32.dll")]
        public static extern IntPtr GetParent(IntPtr hWnd);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern IntPtr WindowFromPoint(POINT point);

        [DllImport("user32.dll")]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hWnd, GetAncestorFlags gaFlags);

        [DllImport("user32.dll")]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        public delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

        const int DWMWA_CLOAKED = 14;

        public enum UFlags
        {
            SWP_NOZORDER = 0x0004
        }

        public enum GetAncestorFlags
        {
            GA_ROOT = 2,
            GA_ROOTOWNER = 3
        }

        public enum TileOrientation
        {
            LeftToRight = 1,
            RightToLeft = 2,
            TopToBottom = 3,
            BottomToTop = 4

        }

        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;

            public int Width => Right - Left;
            public int Height => Bottom - Top;
        }

        public interface IVirtualElement
        {
            public POINT Position { get; set; }
            public RECT Size { get; set; }
        }

        public class VirtualTile : IVirtualElement
        {
            public IVirtualElement FirstElement { get; set; }
            public IVirtualElement SecondElement { get; set; }
            public TileOrientation Orientation { get; set; }
            public POINT Position { get; set; }
            public RECT Size { get; set; }

            public VirtualTile InsertWindow(VirtualWindow window)
            {
                VirtualTile returnTile = null;

                if(FirstElement is VirtualWindow &&  SecondElement is VirtualWindow)
                {
                    VirtualTile newTile = new VirtualTile()
                    {
                        Position = SecondElement.Position,
                        Size = SecondElement.Size,
                        FirstElement = SecondElement,
                        SecondElement = window
                    };

                    SecondElement = newTile;

                    VirtualWindow firstWindow = (VirtualWindow)newTile.FirstElement;

                    switch (Orientation)
                    {
                        case TileOrientation.LeftToRight:
                            newTile.Orientation = TileOrientation.TopToBottom;
                            
                            firstWindow.Size = new RECT
                            {
                                Left = newTile.Size.Left,
                                Top = newTile.Size.Top,
                                Right = newTile.Size.Right,
                                Bottom = newTile.Size.Top + (newTile.Size.Height / 2)
                            };

                            window.Position = new POINT()
                            {
                                x = newTile.Position.x,
                                y = firstWindow.Size.Bottom
                            };

                            window.Size = new RECT()
                            {
                                Left = newTile.Size.Left,
                                Top = firstWindow.Size.Bottom,
                                Right = newTile.Size.Right,
                                Bottom = newTile.Size.Bottom
                            };
                            break;
                        case TileOrientation.TopToBottom:
                            newTile.Orientation = TileOrientation.LeftToRight;

                            firstWindow.Size = new RECT
                            {
                                Left = newTile.Size.Left,
                                Top = newTile.Size.Top,
                                Right = newTile.Size.Left + (newTile.Size.Width / 2),
                                Bottom = newTile.Size.Bottom
                            };

                            window.Position = new POINT()
                            {
                                x = firstWindow.Size.Right,
                                y = newTile.Position.y
                            };

                            window.Size = new RECT()
                            {
                                Left = firstWindow.Size.Right,
                                Top = newTile.Size.Top,
                                Right = newTile.Size.Right,
                                Bottom = newTile.Size.Bottom
                            };
                            break;
                        default:
                            break;
                    }

                    SetWindowPos(firstWindow.HWnd, -1, firstWindow.Size.Left, firstWindow.Size.Top, firstWindow.Size.Width, firstWindow.Size.Height, UFlags.SWP_NOZORDER);
                Console.WriteLine("Size (LAST): L(" + firstWindow.Size.Left + ") T(" + firstWindow.Size.Top + ") W(" + firstWindow.Size.Width + ") H(" + firstWindow.Size.Height);

                    returnTile = newTile;
                }else if(FirstElement == null)
                {
                    FirstElement = window;

                    FirstElement.Position = new POINT()
                    {
                        x = Position.x,
                        y = Position.y
                    };

                    FirstElement.Size = new RECT()
                    {
                        Left = Size.Left,
                        Top = Size.Top,
                        Right = SecondElement == null ? Size.Right : Size.Right / 2,
                        Bottom = Size.Bottom
                    };

                    returnTile = this;
                }else if (SecondElement == null)
                {
                    SecondElement = window;

                    switch (Orientation)
                    {
                        case TileOrientation.LeftToRight:
                            FirstElement.Size = new RECT
                            {
                                Left = Size.Left,
                                Top = Size.Top,
                                Right = FirstElement.Size.Right / 2,
                                Bottom = Size.Bottom
                            };

                            window.Position = new POINT()
                            {
                                x = FirstElement.Size.Right,
                                y = Position.y
                            };

                            window.Size = new RECT()
                            {
                                Left = FirstElement.Size.Right,
                                Top = Size.Top,
                                Right = Size.Right,
                                Bottom = Size.Bottom
                            };
                            break;
                        default:
                            break;
                    }

                    returnTile = this;
                }

                SetWindowPos(window.HWnd, -1, window.Size.Left, window.Size.Top, window.Size.Width, window.Size.Height, UFlags.SWP_NOZORDER);

                Console.WriteLine("Size(CURRENT): L(" + window.Size.Left + ") T(" + window.Size.Top + ") W(" + window.Size.Width + ") H(" + window.Size.Height);
                return returnTile;
            }
        }

        public class VirtualWindow : IVirtualElement
        {
            public IntPtr HWnd { get; set; }
            public POINT Position { get; set; }
            public RECT Size { get; set; }
            public VirtualTile Parent { get; set; }
        }

        public class Layout
        {
            public VirtualTile RootTile { get; set; }

            public Layout()
            {
                RootTile = new VirtualTile()
                {
                    Orientation = TileOrientation.LeftToRight,
                    Position = new POINT()
                    {
                        x = 0,
                        y = 0
                    },
                    Size = new RECT()
                    {
                        Left = 0,
                        Top = 0,
                        Right = 1366,
                        Bottom = 720
                    }
                };
            }
        }

        static void Main(string[] args)
        {
            //POINT point = new POINT();
            //GetCursorPos(out point);

            //Console.WriteLine("X: " + point.x + " - Y: " + point.y);

            //IntPtr hWnd = WindowFromPoint(point);

            //SetForegroundWindow(hWnd);

            //IntPtr window = GetAncestor(hWnd, GetAncestorFlags.GA_ROOT);

            //int titleLength = GetWindowTextLength(window) + 1;

            //StringBuilder title = new StringBuilder(titleLength);

            //GetWindowText(window, title, titleLength);


            //Console.WriteLine(title);

            //Console.ReadKey();




            Layout layout = new Layout();

            VirtualWindow currentWindow;

            VirtualTile currentTile = layout.RootTile;

            EnumWindows((hwnd, lParam) =>
            {
                if (IsManagable(hwnd))
                {
                    currentWindow = new VirtualWindow()
                    {
                        HWnd = hwnd
                    };

                    Console.WriteLine(GetWindowTitle(hwnd, GetWindowTextLength(hwnd)));

                    currentTile = currentTile.InsertWindow(currentWindow);
                }
                return true;
            }, IntPtr.Zero);
        }
        public static string GetWindowTitle(IntPtr hWnd, int length)
        {
            StringBuilder sb = new StringBuilder(length + 1);

            GetWindowText(hWnd, sb, sb.Capacity);

            return sb.ToString();
        }

        public static string GetWindowClass(IntPtr hWnd)
        {
            StringBuilder clsName = new StringBuilder(256);

            GetClassName(hWnd, clsName, clsName.Capacity);

            return clsName.ToString();
        }

        public static RECT GetWindowsRect(IntPtr hWnd)
        {
            RECT rect = new RECT();
            GetWindowRect(hWnd, out rect);
            return rect;
        }

        public static string GetFocusedWindowTitle()
        {
            IntPtr hwnd = GetForegroundWindow();
            StringBuilder titleSb = new StringBuilder(GetWindowTextLength(hwnd));
            GetWindowText(hwnd, titleSb, titleSb.Capacity);
            return titleSb.ToString();
        }

        public static bool IsManagable(IntPtr hWnd)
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

        public static bool DoesHaveTitle(IntPtr hWnd)
        {
            return GetWindowTextLength(hWnd) != 0;
        }

        public static bool DoesHaveBody(IntPtr hWnd)
        {
            RECT currentWindowRect = new RECT();

            GetWindowRect(hWnd, out currentWindowRect);

            if (currentWindowRect.Width == 0 || currentWindowRect.Height == 0) return false;

            return true;
        }

        public static bool DoesHaveParent(IntPtr hWnd)
        {
            return GetParent(hWnd) != IntPtr.Zero;
        }

        public static bool IsBlacklisted(IntPtr hWnd)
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

        public static bool IsCloaked(IntPtr hWnd)
        {
            int cloaked = 0;

            int hr = DwmGetWindowAttribute(hWnd, DWMWA_CLOAKED, out cloaked, sizeof(int));

            return hr == 0 && cloaked != 0;
        }
    }
}
