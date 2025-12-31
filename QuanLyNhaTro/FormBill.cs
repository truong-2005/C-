using Quanlynhatro.Models;
using Quanlynhatro.Services;
using System.Windows.Forms;

namespace Quanlynhatro;

public partial class FormBill : Form
{
    JsonService<Room> roomService = new("Data/rooms.json");

    public FormBill()
    {
        InitializeComponent();
        LoadRooms();
    }

    private void LoadRooms()
    {
        cboRoom.DataSource = roomService.Load()
            .Where(r => r.IsOccupied).ToList();

        cboRoom.DisplayMember = "RoomName";
        cboRoom.ValueMember = "Id";
    }

    private void btnCalc_Click(object sender, EventArgs e)
    {
        Room room = cboRoom.SelectedItem as Room;
        int electric = int.Parse(txtElectric.Text);
        int water = int.Parse(txtWater.Text);

        decimal total = room.Price + electric * 3500 + water * 15000;

        lblResult.Text =
            $"Tổng tiền: {total:N0} đ";
    }
}
