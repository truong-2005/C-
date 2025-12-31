namespace Quanlynhatro.Models;

public class Contract
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string RoomId { get; set; } = "";
    public string TenantId { get; set; } = "";
    public DateTime StartDate { get; set; }
}
