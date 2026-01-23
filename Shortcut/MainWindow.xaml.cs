using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Shortcut;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            // Composition Root (Simple Manual DI for Phase 0)
            var hookService = new Services.KeyboardHookService();
            var profileService = new Services.ProfileService();
            var mappingService = new Services.MappingService(hookService, profileService);
            
            var viewModel = new ViewModels.MainViewModel(hookService, mappingService, profileService);
            
            this.DataContext = viewModel;

            // Start hook infrastructure (VM controls the logical state, but service needs start)
            mappingService.Start();

            // Handle Closing to Minimize
            this.Closing += (s, e) => 
            {
                // If application is shutting down, let it close.
                // Otherwise cancellation logic is needed to just hide.
                // However, determining if it's a real shutdown vs user click X is tricky.
                // Standard pattern: View Model exit command calls Shutdown(), which closes windows.
                // But normally we just cancel closing and Hide().
                
                // Let's use a flag or just assume X means Hide for Phase 0.
                // To exit really, we need to bypass this. 
                // A common way is to check the shutdown mode or use a custom flag.
                // For now, let's keep it simple: If MainViewModel.IsExiting, allow. 
                // But VM is decoupled. 
                // Simple trick: Hide and e.Cancel = true.
                // But then how to really exit? 
                // Application.Shutdown() forces closing. 
                // We will check Application.Current properties or use a static flag.
                
                e.Cancel = true;
                this.Hide();
            };
        }
        private void InputBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            
            // Ignore Modifier Keys alone
            if (e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl ||
                e.Key == Key.LeftAlt || e.Key == Key.RightAlt ||
                e.Key == Key.LeftShift || e.Key == Key.RightShift ||
                e.Key == Key.System || e.Key == Key.LWin || e.Key == Key.RWin)
            {
                return;
            }

            if (sender is System.Windows.Controls.TextBox textBox && 
                textBox.DataContext is ViewModels.InputRowViewModel row)
            {
                string tag = textBox.Tag as string ?? string.Empty;
                
                // Get Key
                Key key = (e.Key == Key.System ? e.SystemKey : e.Key);

                if (tag == "Trigger")
                {
                    row.SetTrigger(key);
                }
                else if (tag == "Target")
                {
                    // Capture modifiers + key for Target
                    var keys = new List<Key>();
                    if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control)) keys.Add(Key.LeftCtrl);
                    if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) keys.Add(Key.LeftShift);
                    if (Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)) keys.Add(Key.LeftAlt);
                    keys.Add(key);

                    row.SetTarget(keys);
                }
            }
        }
    }