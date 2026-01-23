using System.Collections.Generic;
using System.Windows.Input;

namespace Shortcut.Models
{
    public class ActionStep
    {
        public List<Key> Keys { get; set; } = new List<Key>();

        public override string ToString()
        {
            return Keys != null ? string.Join(" + ", Keys) : string.Empty;
        }
    }
}
