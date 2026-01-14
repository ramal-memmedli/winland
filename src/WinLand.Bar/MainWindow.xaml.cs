using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using WinLand.Core;
using static WinLand.Core.WindowsApi;

namespace WinLand.Bar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : System.Windows.Window
    {
        private IntPtr _lastWindow;

        public MainWindow()
        {
            InitializeComponent();

            barWindow.Width = SystemParameters.PrimaryScreenWidth;
            barWindow.Height = 32;

            barWindow.Left = 0;
            barWindow.Top = 0;

            WindowManager wm = new WindowManager();
            HookManager.CreateForegroundHook(UpdateBar);
            HookManager.CreateNameChangeHook(UpdateBar);
            HookManager.CreateObjectShowHook(UpdateBar);
        }

        public void UpdateBar(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            try
            {
                _lastWindow = hwnd;

                WindowManager wm = new WindowManager();

                if (!wm.IsManagableWindow(hwnd))
                {
                    if(eventType == EVENT_OBJECT_NAMECHANGE)
                        return;
                    else if(eventType == EVENT_SYSTEM_FOREGROUND)
                    {
                        activeWindowName.Text = "";
                        return;
                    }else if(eventType == EVENT_OBJECT_SHOW)
                    {
                        return;
                    }
                        
                    else
                        return;
                }

                if (hwnd == IntPtr.Zero)
                    return;

                if (eventType == EVENT_OBJECT_SHOW && _lastWindow != hwnd) return;

                string title = wm.GetWindowTitle(hwnd, GetWindowTextLength(hwnd));
                activeWindowName.Text = title;

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }
    }
}