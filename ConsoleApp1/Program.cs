using System.Runtime.InteropServices;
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

        public class VirtualWorkspace
        {
            public VirtualTile RootTile { get; set; }

            public VirtualWorkspace(VirtualTile rootTile)
            {
                RootTile = rootTile;
            }
        }

        public class VirtualTile : IVirtualElement
        {
            public IVirtualElement FirstElement { get; set; }
            public IVirtualElement SecondElement { get; set; }
            public TileOrientation Orientation { get; set; }
            public POINT Position { get; set; }
            public RECT Size { get; set; }
        }

        public class VirtualWindow : IVirtualElement
        {
            public IntPtr HWnd { get; set; }
            public POINT Position { get; set; }
            public RECT Size { get; set; }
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







            VirtualTile rootTile = new VirtualTile();

            POINT rootPoint = new POINT();
            rootPoint.x = 0;
            rootPoint.y = 0;

            rootTile.Position = rootPoint;

            RECT rootSize = new RECT();
            rootSize.Left = 0;
            rootSize.Top = 0;
            rootSize.Right = 1920;
            rootSize.Bottom = 1020;

            rootTile.Size = rootSize;

            rootTile.Orientation = TileOrientation.LeftToRight;


            VirtualWorkspace workspace1 = new VirtualWorkspace(rootTile);

            workspace1.RootTile = rootTile;

            VirtualTile currentTile = workspace1.RootTile;

            VirtualWindow currentWindow;

            EnumWindows((hwnd, lParam) =>
            {
                if (IsManagable(hwnd))
                {
                    currentWindow = new VirtualWindow();
                    currentWindow.HWnd = hwnd;
                    Console.WriteLine(GetWindowTitle(hwnd, GetWindowTextLength(hwnd)));


                    if (currentTile.FirstElement is VirtualWindow)
                    {
                        if (currentTile.SecondElement is VirtualWindow)
                        {
                            VirtualTile newTile = new VirtualTile();
                            newTile.Position = currentTile.SecondElement.Position;
                            newTile.Size = currentTile.SecondElement.Size;
                            newTile.Orientation = TileOrientation.LeftToRight;

                            if (newTile.Orientation is TileOrientation.LeftToRight ||
                               newTile.Orientation is TileOrientation.TopToBottom)
                            {
                                newTile.FirstElement = currentTile.SecondElement;
                                newTile.SecondElement = currentWindow;
                                currentTile.SecondElement = newTile;
                                currentTile = newTile;

                                switch (currentTile.Orientation)
                                {
                                    case TileOrientation.LeftToRight:
                                        RECT newSizeForFirstElement = new RECT
                                        {
                                            Left = currentTile.Size.Left,
                                            Top = currentTile.Size.Top,
                                            Right = currentTile.Size.Left + (currentTile.Size.Width / 2),
                                            Bottom = currentTile.Size.Bottom
                                        };

                                        currentTile.FirstElement.Size = newSizeForFirstElement;

                                        POINT cwp = new POINT()
                                        {
                                            x = newSizeForFirstElement.Right,
                                            y = currentTile.Position.y
                                        };

                                        RECT cws = new RECT()
                                        {
                                            Left = newSizeForFirstElement.Right,
                                            Top = currentTile.Size.Top,
                                            Right = currentTile.Size.Right,
                                            Bottom = currentTile.Size.Bottom
                                        };

                                        currentWindow.Position = cwp;
                                        currentWindow.Size = cws;
                                        break;
                                    case TileOrientation.RightToLeft:
                                        break;
                                    case TileOrientation.TopToBottom:
                                        break;
                                    case TileOrientation.BottomToTop:
                                        break;
                                    default:
                                        break;
                                }
                            }
                            else
                            {
                                newTile.FirstElement = currentWindow;
                                newTile.SecondElement = currentTile.SecondElement;
                            }


                        }
                        else
                        {
                            currentTile.SecondElement = currentWindow;

                            switch (currentTile.Orientation)
                            {
                                case TileOrientation.LeftToRight:
                                    RECT newSizeForFirstElement = new RECT
                                    {
                                        Left = currentTile.Size.Left,
                                        Top = currentTile.Size.Top,
                                        Right = currentTile.FirstElement.Size.Right / 2,
                                        Bottom = currentTile.Size.Bottom
                                    };

                                    currentTile.FirstElement.Size = newSizeForFirstElement;

                                    currentWindow.Position = new POINT()
                                    {
                                        x = newSizeForFirstElement.Right,
                                        y = currentTile.Position.y
                                    };

                                    currentWindow.Size = new RECT()
                                    {
                                        Left = newSizeForFirstElement.Right,
                                        Top = currentTile.Size.Top,
                                        Right = currentTile.Size.Right,
                                        Bottom = currentTile.Size.Bottom
                                    };
                                    break;
                                case TileOrientation.RightToLeft:
                                    break;
                                case TileOrientation.TopToBottom:
                                    break;
                                case TileOrientation.BottomToTop:
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                    else
                    {
                        currentTile.FirstElement = currentWindow;

                        currentWindow.Position = new POINT()
                        {
                            x = currentTile.Position.x,
                            y = currentTile.Position.y
                        };

                        RECT cws = new RECT();
                        cws.Left = currentTile.Size.Left;
                        cws.Top = currentTile.Size.Top;
                        cws.Bottom = currentTile.Size.Bottom;

                        if (currentTile.SecondElement is null) cws.Right = currentTile.Size.Right;
                        else cws.Right = currentTile.Size.Right / 2;

                        currentWindow.Size = cws;
                    }

                    SetWindowPos(currentWindow.HWnd, -1, currentWindow.Size.Left, currentWindow.Size.Top, currentWindow.Size.Width, currentWindow.Size.Height, UFlags.SWP_NOZORDER);
                }
                return true;
            }, IntPtr.Zero);

            //foreach (var item in Traversal(rootTile))
            //{
            //    if(item is VirtualWindow)
            //    {
            //        VirtualWindow window = (VirtualWindow)item;

            //        Console.WriteLine("ID: " + window.HWnd);
            //        Console.WriteLine("Size: W" + window.Size.Width + " - H" + window.Size.Height);
            //        Console.WriteLine("Position: X" + window.Position.x + " - Y" + window.Position.y);
            //    }
            //}
        }

        public static IEnumerable<IVirtualElement> Traversal(IVirtualElement root)
        {
            if (root != null)
            {
                if (root is VirtualTile)
                {
                    VirtualTile tile = (VirtualTile)root;

                    // Visit Left subtree
                    foreach (VirtualTile value in Traversal(tile.FirstElement))
                    {
                        yield return value;
                    }

                    // Visit Root node
                    yield return tile;

                    // Visit Right subtree
                    foreach (VirtualTile value in Traversal(tile.SecondElement))
                    {
                        yield return value;
                    }
                }
                else
                {
                    yield return root;
                }


            }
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
