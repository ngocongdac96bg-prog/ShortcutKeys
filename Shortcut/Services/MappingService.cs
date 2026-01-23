using System.Linq;
using Shortcut.Models;
using System.Windows.Input;
using System.Diagnostics;

namespace Shortcut.Services
{
    public class MappingService
    {
        private readonly KeyboardHookService _hookService;
        private readonly ProfileService _profileService;
        private bool _isShortcutModeEnabled;

        public bool IsShortcutModeEnabled
        {
            get => _isShortcutModeEnabled;
            set
            {
                _isShortcutModeEnabled = value;
                Debug.WriteLine($"Shortcut Mode: {value}");
            }
        }

        public MappingService(KeyboardHookService hookService, ProfileService profileService)
        {
            _hookService = hookService;
            _profileService = profileService;
            _hookService.KeyDown += OnKeyDown;
        }

        private async void OnKeyDown(object? sender, HookKeyEventArgs e)
        {
            if (!_isShortcutModeEnabled) return;

            var activeProfile = _profileService.GetActiveProfile();
            if (activeProfile == null) return;

            var map = activeProfile.Mappings.FirstOrDefault(m => m.TriggerKey == e.Key);
            if (map != null)
            {
                e.Handled = true; // Swallow original key (Synchronous)
                Debug.WriteLine($"Mapped {e.Key} to Macro");

                // Execute Macro (Synchronous Loop)
                foreach (var action in map.Actions)
                {
                    _hookService.SimulateCombination(action.Keys.ToArray());
                }
            }
        }

        public void Start() => _hookService.Start();
        public void Stop() => _hookService.Stop();
    }
}
