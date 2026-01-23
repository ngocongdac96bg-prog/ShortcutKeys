using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Windows.Input;

namespace Shortcut.Models
{


    public class Profile
    {
        public string Name { get; set; } = "Default";
        public bool IsActive { get; set; }
        public ObservableCollection<KeyMap> Mappings { get; set; } = new ObservableCollection<KeyMap>();
    }
}
