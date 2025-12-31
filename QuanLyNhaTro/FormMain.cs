using Quanlynhatro.Models;
using Quanlynhatro.Services;
using System.Windows.Forms;

namespace Quanlynhatro;

public partial class FormMain : Form
{
    JsonService<Room> roomService = new("Data/rooms.json");

    List<Room> rooms = new();      // danh sách gốc
    List<Room> roomsView = new();  // danh sách hiển thị (sau tìm kiếm)

    Room? selectedRoom = null;

    public FormMain()
    {
        InitializeComponent();
        InitGrid();
        LoadData();
        txtRoomId.Text = GenerateRoomId();
    }

    // ================= GRID =================
    private void InitGrid()
    {
        dgvRooms.AutoGenerateColumns = false;
        dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRooms.MultiSelect = false;
        dgvRooms.Columns.Clear();

        dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Id",
            DataPropertyName = "Id",
            Width = 120
        });
        dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "RoomName",
            DataPropertyName = "RoomName",
            Width = 200
        });
        dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Price",
            DataPropertyName = "Price",
            Width = 120
        });
        dgvRooms.Columns.Add(new DataGridViewCheckBoxColumn
        {
            HeaderText = "IsOccupied",
            DataPropertyName = "IsOccupied",
            Width = 100
        });

        dgvRooms.CellClick += dgvRooms_CellClick;
    }

    // ================= LOAD DATA =================
    private void LoadData()
    {
        rooms = roomService.Load();

        // Seed dữ liệu mẫu nếu chưa có
        if (rooms.Count == 0)
        {
            rooms = new List<Room>
            {
                new Room { Id = "R001", RoomName = "Phòng 101", Price = 1500000, IsOccupied = false },
                new Room { Id = "R002", RoomName = "Phòng 102", Price = 1800000, IsOccupied = true },
                new Room { Id = "R003", RoomName = "Phòng 201", Price = 2000000, IsOccupied = false }
            };
            roomService.Save(rooms);
        }

        roomsView = rooms.ToList();
        dgvRooms.DataSource = null;
        dgvRooms.DataSource = roomsView;

        UpdateStatistics();
    }

    // ================= SINH ID =================
    private string GenerateRoomId()
    {
        if (rooms.Count == 0) return "R001";

        int max = rooms
            .Where(r => r.Id.StartsWith("R"))
            .Select(r => int.Parse(r.Id.Substring(1)))
            .Max();

        return $"R{(max + 1):D3}";
    }

    // ================= CHỌN DÒNG =================
    private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        selectedRoom = dgvRooms.Rows[e.RowIndex].DataBoundItem as Room;
        if (selectedRoom != null)
        {
            txtRoomId.Text = selectedRoom.Id;
            txtRoomName.Text = selectedRoom.RoomName;
            txtPrice.Text = selectedRoom.Price.ToString();
        }
    }

    // ================= THÊM =================
    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateInput()) return;

        Room room = new Room
        {
            Id = GenerateRoomId(),
            RoomName = txtRoomName.Text.Trim(),
            Price = decimal.Parse(txtPrice.Text),
            IsOccupied = false
        };

        rooms.Add(room);
        SaveReload();
    }

    // ================= SỬA =================
    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (selectedRoom == null) return;
        if (!ValidateInput()) return;

        selectedRoom.RoomName = txtRoomName.Text.Trim();
        selectedRoom.Price = decimal.Parse(txtPrice.Text);
        SaveReload();
    }

    // ================= XÓA =================
    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedRoom == null) return;

        if (MessageBox.Show("Xóa phòng này?", "Xác nhận",
            MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            rooms.Remove(selectedRoom);
            SaveReload();
        }
    }

    // ================= TÌM KIẾM =================
    private void btnSearch_Click(object sender, EventArgs e)
    {
        string keyword = txtSearch.Text.Trim().ToLower();

        if (string.IsNullOrEmpty(keyword))
        {
            roomsView = rooms.ToList();
        }
        else
        {
            roomsView = rooms.Where(r =>
                r.Id.ToLower().Contains(keyword) ||
                r.RoomName.ToLower().Contains(keyword)
            ).ToList();
        }

        dgvRooms.DataSource = null;
        dgvRooms.DataSource = roomsView;

        UpdateStatisticsAfterSearch();
    }

    // ================= VALIDATE =================
    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txtRoomName.Text) ||
            !decimal.TryParse(txtPrice.Text, out _))
        {
            MessageBox.Show("Vui lòng nhập đúng dữ liệu!");
            return false;
        }
        return true;
    }

    // ================= SAVE + RESET =================
    private void SaveReload()
    {
        roomService.Save(rooms);
        LoadData();
        ClearInput();
    }

    private void ClearInput()
    {
        txtRoomId.Text = GenerateRoomId();
        txtRoomName.Clear();
        txtPrice.Clear();
        selectedRoom = null;
    }

    // ================= THỐNG KÊ =================
    private void UpdateStatistics()
    {
        int total = rooms.Count;
        int occupied = rooms.Count(r => r.IsOccupied);
        int empty = total - occupied;

        lblStats.Text = $"Tổng: {total} | Đã thuê: {occupied} | Trống: {empty}";
    }

    private void UpdateStatisticsAfterSearch()
    {
        int total = roomsView.Count;
        int occupied = roomsView.Count(r => r.IsOccupied);
        int empty = total - occupied;

        lblStats.Text = $"Kết quả: {total} | Đã thuê: {occupied} | Trống: {empty}";
    }
}
