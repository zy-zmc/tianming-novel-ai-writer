using System;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using TM.Framework.UI.Windows;
using TM.Framework.User.Security.PasswordProtection;

namespace TM
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Obfuscation(Feature = "no NecroBit", Exclude = false, ApplyToMembers = true)]
    public partial class MainWindow : Window
    {
        private bool _wasDeactivated = false;

        public MainWindow()
        {
            InitializeComponent();

            if (App.IsDebugMode)
            {
                Console.WriteLine("[主窗口] 初始化...");
            }

            LayoutComponent.MinimizeBtn.Click += (s, e) => this.WindowState = WindowState.Minimized;
            LayoutComponent.MaximizeBtn.Click += (s, e) =>
            {
                this.WindowState = this.WindowState == WindowState.Maximized
                    ? WindowState.Normal
                    : WindowState.Maximized;
            };
            LayoutComponent.CloseBtn.Click += (s, e) => this.Close();

            this.MouseLeftButtonDown += (sender, e) =>
            {
                if (e.ChangedButton == MouseButton.Left)
                {
                    try
                    {
                        this.DragMove();
                    }
                    catch (Exception ex)
                    {
                        App.Log($"[MainWindow] DragMove失败: {ex.Message}");
                    }
                }
            };

            InitializeTrayIconService();

            this.Closing += (s, e) => SaveSharedWindowSize();

            this.Loaded += (s, e) =>
            {
                _ = System.Threading.Tasks.Task.Run(async () =>
                {
                    try
                    {
                        await System.Threading.Tasks.Task.Delay(800);
                        Application.Current?.Dispatcher.BeginInvoke(() =>
                            ToastNotification.ShowSuccess("欢迎使用天命", "程序已成功启动！", 4000));
                    }
                    catch (Exception ex) { App.Log($"[MainWindow] 欢迎Toast失败: {ex.Message}"); }
                });
                _ = TM.Framework.Common.Services.UIPreWarmService.PreWarmPriorityViewsAsync();
            };

            InitializePasswordProtection();

            this.PreviewMouseDown += OnGlobalMouseDown;

            if (App.IsDebugMode)
            {
                Console.WriteLine("[主窗口] 初始化完成");
            }
        }

        private void InitializeTrayIconService()
        {
            try
            {
                var trayService = ServiceLocator.Get<TM.Services.Framework.SystemIntegration.TrayIconService>();
                trayService.Initialize(this);
                App.Log("[主窗口] 托盘图标服务已初始化");
            }
            catch (Exception ex)
            {
                App.Log($"[主窗口] 托盘图标服务初始化失败: {ex.Message}");
            }
        }

        private void InitializePasswordProtection()
        {
            try
            {
                this.Deactivated += MainWindow_Deactivated;
                this.Activated += MainWindow_Activated;

                this.PreviewMouseMove += MainWindow_PreviewMouseMove;
                this.PreviewKeyDown += MainWindow_PreviewKeyDown;
                this.PreviewMouseDown += MainWindow_PreviewMouseDown;

                App.Log("[AppLock] init ok");
            }
            catch (Exception ex)
            {
                App.Log($"[AppLock] init err: {ex.Message}");
            }
        }

        private void MainWindow_Deactivated(object? sender, EventArgs e)
        {
            _wasDeactivated = true;
        }

        private void MainWindow_Activated(object? sender, EventArgs e)
        {
            if (_wasDeactivated)
            {
                _wasDeactivated = false;

                try
                {
                    var lockSettings = ServiceLocator.Get<AppLockSettings>();
                    if (lockSettings.ShouldLockOnSwitch())
                    {
                        App.Log("[AppLock] 窗口切换时需要锁定");
                        lockSettings.LockApp("切换锁定");
                        App.LockApplication();
                    }
                }
                catch (Exception ex)
                {
                    App.Log($"[AppLock] 窗口切换锁定检查失败: {ex.Message}");
                }
            }
        }

        private void MainWindow_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            UpdateUserActivity();
        }

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            UpdateUserActivity();
        }

        private void MainWindow_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            UpdateUserActivity();
        }

        private DateTime _lastActivityUpdate = DateTime.MinValue;

        private void UpdateUserActivity()
        {
            var now = DateTime.Now;
            if ((now - _lastActivityUpdate).TotalSeconds < 60)
                return;

            try
            {
                var lockSettings = ServiceLocator.Get<AppLockSettings>();
                var config = lockSettings.LoadConfig();
                if (!config.EnableAutoLock || !config.EnablePasswordLock)
                    return;

                _lastActivityUpdate = now;
                lockSettings.UpdateLastActivity();
            }
            catch (Exception ex)
            {
                App.Log($"[AppLock] 更新用户活动时间失败: {ex.Message}");
            }
        }

        private void OnGlobalMouseDown(object sender, MouseButtonEventArgs e)
        {
            var hitElement = e.OriginalSource as DependencyObject;
            while (hitElement != null)
            {
                if (hitElement is System.Windows.Controls.ListBoxItem)
                {
                    return;
                }

                if (hitElement is System.Windows.Media.Visual || hitElement is System.Windows.Media.Media3D.Visual3D)
                {
                    hitElement = System.Windows.Media.VisualTreeHelper.GetParent(hitElement);
                }
                else
                {
                    hitElement = LogicalTreeHelper.GetParent(hitElement);
                }
            }

            ServiceLocator.Get<TM.Framework.UI.Workspace.Services.PanelCommunicationService>()
                .RequestClearMessageSelection();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            try
            {
                var hwndSource = PresentationSource.FromVisual(this) as HwndSource;
                hwndSource?.AddHook(SingleInstanceWndProc);
            }
            catch (Exception ex)
            {
                App.Log($"[SingleInstance] 注册 WndProc Hook 失败: {ex.Message}");
            }

            try
            {
                var settings = TM.Framework.UI.Windows.UnifiedWindowSettings.Load();
                if (settings.Width > 0 && settings.Height > 0)
                {
                    Width = settings.Width;
                    Height = settings.Height;
                }
                if (settings.Left >= 0 && settings.Top >= 0)
                {
                    Left = settings.Left;
                    Top = settings.Top;
                }
                if (settings.IsMaximized)
                {
                    WindowState = WindowState.Maximized;
                }
                App.Log($"[MainWindow] 已从共享设置加载窗口状态: ({Left}, {Top}) {Width}x{Height}, 最大化: {settings.IsMaximized}");
            }
            catch (Exception ex)
            {
                App.Log($"[MainWindow] 加载共享窗口大小失败（忽略）: {ex.Message}");
            }
        }

        private IntPtr SingleInstanceWndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (App.SingleInstanceMessageId != 0 && (uint)msg == App.SingleInstanceMessageId)
            {
                try
                {
                    if (!IsVisible)
                    {
                        Show();
                    }

                    if (WindowState == WindowState.Minimized)
                    {
                        WindowState = WindowState.Normal;
                    }

                    var originalTopmost = Topmost;
                    Topmost = true;
                    Topmost = originalTopmost;

                    Activate();
                    Focus();

                    App.Log("[SingleInstance] 已响应激活消息，主窗口置前");
                }
                catch (Exception ex)
                {
                    App.Log($"[SingleInstance] 激活主窗口失败: {ex.Message}");
                }
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void SaveSharedWindowSize()
        {
            try
            {
                var settings = UnifiedWindowSettings.Update(currentSettings =>
                {
                    if (WindowState == WindowState.Maximized)
                    {
                        currentSettings.Left = RestoreBounds.Left;
                        currentSettings.Top = RestoreBounds.Top;
                        currentSettings.Width = RestoreBounds.Width;
                        currentSettings.Height = RestoreBounds.Height;
                    }
                    else
                    {
                        currentSettings.Left = Left;
                        currentSettings.Top = Top;
                        currentSettings.Width = ActualWidth;
                        currentSettings.Height = ActualHeight;
                    }

                    currentSettings.IsMaximized = WindowState == WindowState.Maximized;
                });
                App.Log($"[MainWindow] 已保存窗口状态到共享设置: ({settings.Left}, {settings.Top}) {settings.Width}x{settings.Height}, 最大化: {settings.IsMaximized}");
            }
            catch (Exception ex)
            {
                App.Log($"[MainWindow] 保存共享窗口大小失败（忽略）: {ex.Message}");
            }
        }

    }
}

