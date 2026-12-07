using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace PharmaApp.Hardware;

// Append-only local audit trail for hardware actions (drawer pulses, terminal requests). JSONL so a
// crash can never corrupt earlier entries; no card data, no patient data - only the amount, the
// local reference and the outcome.
public sealed class HardwareEventLog
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly string _path;
    private readonly object _gate = new();

    public HardwareEventLog(IWebHostEnvironment env)
    {
        _path = Path.Combine(env.ContentRootPath, "hardware-events.jsonl");
    }

    public string FilePath => _path;

    public void Append(object entry)
    {
        lock (_gate)
        {
            File.AppendAllText(_path, JsonSerializer.Serialize(entry, Json) + Environment.NewLine);
        }
    }
}
