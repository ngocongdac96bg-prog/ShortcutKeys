using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shortcut.Models;
using Shortcut.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace Shortcut.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly KeyboardHookService _hookService;
        private readonly MappingService _mappingService;
        private readonly ProfileService _profileService;

        [ObservableProperty]
        private bool _isShortcutModeEnabled;

        public ObservableCollection<KeyMap> Mappings => _profileService.GetActiveProfile()?.Mappings ?? new ObservableCollection<KeyMap>();

        public ObservableCollection<InputRowViewModel> InputRows { get; } = new ObservableCollection<InputRowViewModel>();

        [ObservableProperty]
        private KeyMap? _selectedMapping;

        public MainViewModel(KeyboardHookService hookService, MappingService mappingService, ProfileService profileService)
        {
            _hookService = hookService;
            _mappingService = mappingService;
            _profileService = profileService;

            // Initialize State
            IsShortcutModeEnabled = _mappingService.IsShortcutModeEnabled;

            // Initialize 1 Empty Row
            InputRows.Add(new InputRowViewModel());
        }

        [RelayCommand]
        private void AddInputRow()
        {
            InputRows.Add(new InputRowViewModel());
        }

        [RelayCommand]
        private void RemoveInputRow(InputRowViewModel row)
        {
            if (InputRows.Contains(row))
            {
                InputRows.Remove(row);
            }
        }

        [RelayCommand]
        private void SaveAll()
        {
            var activeProfile = _profileService.GetActiveProfile();
            if (activeProfile == null) return;

            bool anyAdded = false;
            foreach (var row in InputRows)
            {
                if (row.IsValid)
                {
                    var newMap = new KeyMap 
                    { 
                        TriggerKey = row.TriggerKey, 
                        Actions = new ObservableCollection<ActionStep>
                        {
                            new ActionStep { Keys = row.TargetKeys.ToList() }
                        }
                    };
                    
                    activeProfile.Mappings.Add(newMap);
                    row.Clear();
                    anyAdded = true;
                }
            }

            if (anyAdded)
            {
                _profileService.SaveProfiles();
                // Optional: Notify user or log
            }
        }

        [RelayCommand]
        private void ClearAllInputs()
        {
            foreach (var row in InputRows)
            {
                row.Clear();
            }
        }

        [RelayCommand]
        private void DeleteAll()
        {
            var result = System.Windows.MessageBox.Show("Are you sure you want to delete ALL shortcuts?", "Confirm Delete", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning);
            
            if (result == System.Windows.MessageBoxResult.Yes)
            {
                var activeProfile = _profileService.GetActiveProfile();
                if (activeProfile != null)
                {
                    activeProfile.Mappings.Clear();
                    _profileService.SaveProfiles();
                }
            }
        }

        [RelayCommand]
        private void RemoveItem(KeyMap item)
        {
            var activeProfile = _profileService.GetActiveProfile();
            if (item != null && activeProfile != null)
            {
                activeProfile.Mappings.Remove(item);
                _profileService.SaveProfiles();
            }
        }

        [RelayCommand]
        private void ExitApplication()
        {
            _mappingService?.Stop(); // Ensure hook is removed
            System.Windows.Application.Current.Shutdown();
        }

        [RelayCommand]
        private void ShowWindow()
        {
            System.Windows.Application.Current.MainWindow.Show();
            System.Windows.Application.Current.MainWindow.WindowState = System.Windows.WindowState.Normal;
            System.Windows.Application.Current.MainWindow.Activate();
        }

        partial void OnIsShortcutModeEnabledChanged(bool value)
        {
            _mappingService.IsShortcutModeEnabled = value;
        }
    }
}
