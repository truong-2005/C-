using System.Windows.Forms;
using System.Drawing;

namespace Quanlynhatro;

partial class FormMain
{
    private Panel pnlHeader;
    private Panel pnlLeft;
    private Panel pnlRight;

    private Label lblTitle;
    private Label lblStats;

    private TextBox txtRoomId;
    private TextBox txtRoomName;
    private TextBox txtPrice;

    private TextBox txtSearch;
    private Button btnSearch;

    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;

    private DataGridView dgvRooms;

    private void InitializeComponent()
    {
        BackColor = Color.FromArgb(0, 160, 160);
        ClientSize = new Size(1000, 600);
        Text = "Quản lý phòng";
        StartPosition = FormStartPosition.CenterScreen;

        // ===== HEADER =====
        pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.FromArgb(0, 140, 140)
        };

        lblTitle = new Label
        {
            Text = "QUẢN LÝ PHÒNG",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(380, 12)
        };
        pnlHeader.Controls.Add(lblTitle);

        // ===== LEFT PANEL =====
        pnlLeft = new Panel
        {
            Dock = DockStyle.Left,
            Width = 300,
            BackColor = Color.FromArgb(0, 180, 180)
        };

        txtRoomId = new TextBox
        {
            Location = new Point(20, 30),
            Width = 240,
            ReadOnly = true,
            BackColor = Color.LightGray
        };

        txtRoomName = new TextBox
        {
            Location = new Point(20, 80),
            Width = 240,
            PlaceholderText = "Tên phòng"
        };

        txtPrice = new TextBox
        {
            Location = new Point(20, 130),
            Width = 240,
            PlaceholderText = "Giá phòng"
        };

        btnAdd = new Button
        {
            Text = "Thêm",
            Location = new Point(20, 190),
            Width = 70
        };
        btnAdd.Click += btnAdd_Click;

        btnEdit = new Button
        {
            Text = "Sửa",
            Location = new Point(110, 190),
            Width = 70
        };
        btnEdit.Click += btnEdit_Click;

        btnDelete = new Button
        {
            Text = "Xóa",
            Location = new Point(200, 190),
            Width = 70
        };
        btnDelete.Click += btnDelete_Click;

        pnlLeft.Controls.AddRange(new Control[]
        {
            txtRoomId, txtRoomName, txtPrice,
            btnAdd, btnEdit, btnDelete
        });

        // ===== RIGHT PANEL =====
        pnlRight = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(0, 160, 160)
        };

        txtSearch = new TextBox
        {
            Location = new Point(20, 20),
            Width = 200
        };

        btnSearch = new Button
        {
            Text = "Tìm",
            Location = new Point(230, 18),
            Width = 60
        };
        btnSearch.Click += btnSearch_Click;

        dgvRooms = new DataGridView
        {
            Location = new Point(20, 60),
            Size = new Size(640, 420),
            ReadOnly = true,
            AllowUserToAddRows = false
        };

        lblStats = new Label
        {
            Location = new Point(20, 500),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            AutoSize = true
        };

        pnlRight.Controls.AddRange(new Control[]
        {
            txtSearch, btnSearch,
            dgvRooms, lblStats
        });

        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);
        Controls.Add(pnlHeader);
    }
}
