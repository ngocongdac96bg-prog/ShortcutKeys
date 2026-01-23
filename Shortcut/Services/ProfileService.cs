using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Input;
using Shortcut.Models;

namespace Shortcut.Services
{
    public class ProfileService
    {
        private const string FileName = "profiles.json";
        private readonly string _filePath;

        public List<Profile> Profiles { get; private set; } = new List<Profile>();

        public ProfileService()
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);
            LoadProfiles();
        }

        public void LoadProfiles()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    string json = File.ReadAllText(_filePath);
                    Profiles = JsonSerializer.Deserialize<List<Profile>>(json) ?? new List<Profile>();
                }
                catch (Exception)
                {
                    // Fallback if corrupt
                    Profiles = new List<Profile>();
                }
            }

            if (!Profiles.Any())
            {
                CreateDefaultProfile();
                SaveProfiles();
            }
        }

        public void SaveProfiles()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(Profiles, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                // Handle error (log in future)
                System.Diagnostics.Debug.WriteLine($"Error saving profiles: {ex.Message}");
            }
        }

        public Profile? GetActiveProfile()
        {
            return Profiles.FirstOrDefault(p => p.IsActive) ?? Profiles.FirstOrDefault();
        }

        public void SetActiveProfile(Profile profile)
        {
            foreach (var p in Profiles) p.IsActive = false;
            if (profile != null) profile.IsActive = true;
            SaveProfiles();
        }

        private void CreateDefaultProfile()
        {
            var defaultProfile = new Profile
            {
                Name = "Default",
                IsActive = true,
                Mappings = new System.Collections.ObjectModel.ObservableCollection<KeyMap>
                {
                    new KeyMap 
                    { 
                        TriggerKey = Key.F1, 
                        Actions = new System.Collections.ObjectModel.ObservableCollection<ActionStep>
                        {
                            new ActionStep { Keys = new List<Key> { Key.LeftCtrl, Key.C } },
                            new ActionStep { Keys = new List<Key> { Key.LeftAlt, Key.Tab } },
                            new ActionStep { Keys = new List<Key> { Key.LeftCtrl, Key.V } }
                        }
                    }
                }
            };
            Profiles.Add(defaultProfile);
        }
    }
}
