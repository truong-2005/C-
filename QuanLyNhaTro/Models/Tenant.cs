namespace Quanlynhatro.Models;

public class Tenant
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string RoomId { get; set; } = "";
}
