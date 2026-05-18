using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MedicineReminder
{
    // DateTime을 "HH:mm" 문자열로 직렬화/역직렬화
    public class TimeOnlyConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string s = reader.GetString() ?? "00:00";
            if (DateTime.TryParseExact(s, "HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime dt))
                return dt;
            return DateTime.Today;
        }
        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.ToString("HH:mm"));
    }

    public static class DataStore
    {
        private static readonly string SavePath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MedicineReminder", "medicines.json");

        private static JsonSerializerOptions Opts => new()
        {
            WriteIndented = true,
            Converters = { new TimeOnlyConverter() }
        };

        public static void Save(List<Medicine> list)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
            File.WriteAllText(SavePath, JsonSerializer.Serialize(list, Opts));
        }

        public static List<Medicine> Load()
        {
            if (!File.Exists(SavePath)) return new List<Medicine>();
            try
            {
                string json = File.ReadAllText(SavePath);
                return JsonSerializer.Deserialize<List<Medicine>>(json, Opts)
                       ?? new List<Medicine>();
            }
            catch { return new List<Medicine>(); }
        }
    }
}
