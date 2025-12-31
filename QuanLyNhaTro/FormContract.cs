using Quanlynhatro.Models;
using Quanlynhatro.Services;
using System.Windows.Forms;

namespace Quanlynhatro;

public partial class FormContract : Form
{
    JsonService<Contract> contractService = new("Data/contracts.json");
    JsonService<Room> roomService = new("Data/rooms.json");
    JsonService<Tenant> tenantService = new("Data/tenants.json");

    List<Room> rooms = new();

    public FormContract()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        rooms = roomService.Load();

        cboRoom.DataSource = rooms;
        cboRoom.DisplayMember = "RoomName";
        cboRoom.ValueMember = "Id";

        cboTenant.DataSource = tenantService.Load();
        cboTenant.DisplayMember = "FullName";
        cboTenant.ValueMember = "Id";
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        string roomId = cboRoom.SelectedValue.ToString()!;
        Room room = rooms.First(r => r.Id == roomId);

        if (room.IsOccupied)
        {
            MessageBox.Show("Phòng đã có người thuê");
            return;
        }

        var contracts = contractService.Load();
        contracts.Add(new Contract
        {
            RoomId = roomId,
            TenantId = cboTenant.SelectedValue.ToString()!,
            StartDate = dtpStart.Value
        });

        room.IsOccupied = true;

        contractService.Save(contracts);
        roomService.Save(rooms);

        MessageBox.Show("Lập hợp đồng thành công");
    }
}
