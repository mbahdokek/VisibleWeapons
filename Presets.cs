using GTA.Math;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using VisibleWpn;

namespace VisibleWeapons
{
    public class Presets
    {
        public string Model { get; set; }
        public Dictionary<string, (Vector3 Position, Vector3 Rotation)> Slots { get; set; } = new Dictionary<string, (Vector3, Vector3)>();
    }

    public static class PresetHandler
    {
        private static readonly string PresetPath = Path.Combine(Config.GetPath(), "VisibleWeapons.xml");
        private static readonly Dictionary<string, WeaponPreset> Presets = new Dictionary<string, WeaponPreset>();

        public static void LoadPresets()
        {
            if (!File.Exists(PresetPath)) return;

            var serializer = new XmlSerializer(typeof(List<WeaponPreset>), new XmlRootAttribute("Presets"));
            using var reader = new StreamReader(PresetPath);
            var loaded = (List<WeaponPreset>)serializer.Deserialize(reader);

            Presets.Clear();
            foreach (var p in loaded) Presets[p.Model.ToLower()] = p;
        }

        public static bool TryGetPreset(string model, out WeaponPreset preset)
            => Presets.TryGetValue(model.ToLower(), out preset);
    }
}
