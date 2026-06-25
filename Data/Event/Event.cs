namespace PetHealthHistory.Data;

public class Event
{
    public int Id { get; set; }

    public DateOnly Date
    {
        get;
        set
        {
            if (value == default || value > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentOutOfRangeException(nameof(Date), "Date cannot be in the future or invalid.");
            }
            field = value;
        }
    }

    public int PetId { get; set; }

    public EventType EventType { get; set; }

    public string? Doctor { get; set; }
    public string? Clinic { get; set; }
    public string? Description { get; set; }
    public string? ProcedureName { get; set; }
    public string? LabName { get; set; }
    public string? OrderedBy { get; set; }
    public ICollection<LabTestResult>? Results { get; set; }

    public bool Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return true;
        return Date.ToShortDateString().Contains(query, StringComparison.OrdinalIgnoreCase)
               || (Doctor != null && Doctor.Contains(query, StringComparison.OrdinalIgnoreCase))
               || (Clinic != null && Clinic.Contains(query, StringComparison.OrdinalIgnoreCase))
               || (Description != null && Description.Contains(query, StringComparison.OrdinalIgnoreCase))
               || (ProcedureName != null && ProcedureName.Contains(query, StringComparison.OrdinalIgnoreCase))
               || (LabName != null && LabName.Contains(query, StringComparison.OrdinalIgnoreCase))
               || (OrderedBy != null && OrderedBy.Contains(query, StringComparison.OrdinalIgnoreCase))
               || (Results != null && Results.Any(r =>
                      r.TestName.Contains(query, StringComparison.OrdinalIgnoreCase)
                      || r.Value.Contains(query, StringComparison.OrdinalIgnoreCase)
                      || (r.NormalRange != null && r.NormalRange.Contains(query, StringComparison.OrdinalIgnoreCase))));
    }

    public Event() { }

    public Event(DateOnly date, int petId)
    {
        Date = date;
        PetId = petId;
    }
}

public enum EventType { Visit, LabTest, Procedure }

public static class EventTypeExtensions
{
    public static string GetLabel(this EventType type) => type switch
    {
        EventType.LabTest => "Lab Test",
        _ => type.ToString()
    };
}
