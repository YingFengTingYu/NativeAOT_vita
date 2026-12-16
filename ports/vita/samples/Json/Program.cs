using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

var race = new Race("赛道", [11, 13, 18]);
byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(race, RaceContext.Default.Race);
var copy = JsonSerializer.Deserialize(bytes, RaceContext.Default.Race);
if (copy?.Name != race.Name || copy.Scores.Sum() != 42) return 1;
using var doc = JsonDocument.Parse(bytes);
return doc.RootElement.GetProperty("Scores")[2].GetInt32() == 18 ? 0 : 2;
public record Race(string Name, int[] Scores);

[JsonSerializable(typeof(Race))]
internal partial class RaceContext : JsonSerializerContext { }
