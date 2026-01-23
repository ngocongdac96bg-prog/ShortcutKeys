using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Shortcut.Models;

namespace Shortcut.ViewModels
{
    public partial class InputRowViewModel : ObservableObject
    {
        [ObservableProperty]
        private Key _triggerKey = Key.None;

        [ObservableProperty]
        private string _triggerDisplay = string.Empty;

        [ObservableProperty]
        private List<Key> _targetKeys = new List<Key>();

        [ObservableProperty]
        private string _targetDisplay = string.Empty;

        public void Clear()
        {
            TriggerKey = Key.None;
            TriggerDisplay = string.Empty;
            TargetKeys.Clear();
            TargetDisplay = string.Empty;
        }

        public bool IsValid => TriggerKey != Key.None && TargetKeys.Any();

        public void SetTrigger(Key key)
        {
            TriggerKey = key;
            TriggerDisplay = key.ToString();
        }

        public void SetTarget(List<Key> keys)
        {
            TargetKeys = keys;
            TargetDisplay = string.Join(" + ", keys);
        }
    }
}
