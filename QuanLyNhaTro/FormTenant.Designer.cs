using System.Windows.Forms;
using System.Drawing;

namespace Quanlynhatro;

partial class FormTenant
{
    private TextBox txtName;
    private TextBox txtPhone;
    private ComboBox cboRoom;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private DataGridView dgvTenants;

    private void InitializeComponent()
    {
        txtName = new TextBox();
        txtPhone = new TextBox();
        cboRoom = new ComboBox();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        dgvTenants = new DataGridView();

        txtName.Location = new Point(20, 20);
        txtName.Size = new Size(200, 27);
        txtName.PlaceholderText = "Họ tên";

        txtPhone.Location = new Point(230, 20);
        txtPhone.Size = new Size(120, 27);
        txtPhone.PlaceholderText = "SĐT";

        cboRoom.Location = new Point(360, 20);
        cboRoom.Size = new Size(150, 27);

        btnAdd.Text = "Thêm";
        btnAdd.Location = new Point(520, 18);
        btnAdd.Click += btnAdd_Click;

        btnEdit.Text = "Sửa";
        btnEdit.Location = new Point(600, 18);
        btnEdit.Click += btnEdit_Click;

        btnDelete.Text = "Xóa";
        btnDelete.Location = new Point(680, 18);
        btnDelete.Click += btnDelete_Click;

        dgvTenants.Location = new Point(20, 70);
        dgvTenants.Size = new Size(760, 380);
        dgvTenants.ReadOnly = true;
        dgvTenants.AllowUserToAddRows = false;

        Controls.AddRange(new Control[]
        {
            txtName, txtPhone, cboRoom,
            btnAdd, btnEdit, btnDelete,
            dgvTenants
        });

        Text = "Quản lý khách thuê";
        ClientSize = new Size(820, 480);
    }
}
