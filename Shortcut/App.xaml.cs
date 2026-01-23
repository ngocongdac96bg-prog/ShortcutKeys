using System.Configuration;
using System.Data;
using System.Windows;
using System.Threading;

namespace Shortcut;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private static Mutex? _mutex = null;

    protected override void OnStartup(StartupEventArgs e)
    {
        const string mutexName = "Global\\MyShortcutUtilityUniqueName";

        _mutex = new Mutex(true, mutexName);

        if (!_mutex.WaitOne(TimeSpan.Zero, true))
        {
            MessageBox.Show("Tool đang chạy rồi! Vui lòng kiểm tra thanh Taskbar.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            Current.Shutdown();
            return;
        }

        base.OnStartup(e);
    }
}

