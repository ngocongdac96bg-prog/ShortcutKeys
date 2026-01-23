using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Shortcut.Views
{
    public partial class KeyRecorderControl : UserControl
    {
        // Dependency Property for binding could be added, but simple property for Phase 0 is adequate.
        public List<Key> RecordedKeys { get; private set; } = new List<Key>();
        
        // Mode: Single Key vs Combination
        public bool IsSingleKeyMode { get; set; } = false;

        public KeyRecorderControl()
        {
            InitializeComponent();
            this.Focusable = true;
            this.PreviewKeyDown += OnPreviewKeyDown;
            this.PreviewKeyDown += OnPreviewKeyDown;
            this.MouseDown += (s, e) => { this.Focus(); };
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            
            // Ignore system keys to some extent or process them
            Key key = (e.Key == Key.System ? e.SystemKey : e.Key);

            // If we are in Single Key Mode, clear first
            if (IsSingleKeyMode)
            {
                RecordedKeys.Clear();
                RecordedKeys.Add(key);
            }
            else
            {
                // Multi-key mode (Combination)
                // If it's a modifier key, we add it. 
                // If it's a non-modifier, we append.
                // Logic: 
                // 1. If keys are already recorded and the last one was a non-modifier, we might be starting a new sequence? created complex
                // For this simple recorder: Just accumulate keys that are currently pressed?
                // Or simplified: Just Add to list if not present.
                
                if (!RecordedKeys.Contains(key))
                {
                    RecordedKeys.Add(key);
                }
            }
            
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (RecordedKeys.Any())
            {
                DisplayBlock.Text = string.Join(" + ", RecordedKeys);
                DisplayBlock.Foreground = (Brush)FindResource("MaterialDesignBody");
            }
            else
            {
                DisplayBlock.Text = "Press keys...";
                DisplayBlock.Foreground = (Brush)FindResource("MaterialDesignBodyLight");
            }
        }

        public void Clear()
        {
            RecordedKeys.Clear();
            UpdateDisplay();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Clear();
            this.Focus();
        }
    }
}
