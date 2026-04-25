namespace EFCore_assignment_2.Entities;

internal class RegisterationInfo
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public Event Event { get; set; } = default!;
    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = default!;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public DateTime EditedAt { get; set; }
    public string Note { get; set; } = default!;

}
