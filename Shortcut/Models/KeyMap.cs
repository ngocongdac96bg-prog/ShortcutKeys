using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Shortcut.Models
{
    public partial class KeyMap : ObservableObject
    {
        [ObservableProperty]
        private Key _triggerKey;

        public ObservableCollection<ActionStep> Actions { get; set; } = new ObservableCollection<ActionStep>();

        public string ActionSummary => string.Join(" -> ", Actions);
    }
}
