using Quanlynhatro.Models;
using Quanlynhatro.Services;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Quanlynhatro;

public partial class FormTenant : Form
{
    JsonService<Tenant> tenantService = new("Data/tenants.json");
    JsonService<Room> roomService = new("Data/rooms.json");

    List<Tenant> tenants = new();
    List<Room> rooms = new();
    Tenant? selectedTenant = null;

    public FormTenant()
    {
        InitializeComponent();
        InitGrid();
        LoadData();
    }

    private void InitGrid()
    {
        dgvTenants.AutoGenerateColumns = false;
        dgvTenants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTenants.MultiSelect = false;
        dgvTenants.Columns.Clear();

        dgvTenants.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Họ tên",
            DataPropertyName = "FullName",
            Width = 200
        });

        dgvTenants.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "SĐT",
            DataPropertyName = "Phone",
            Width = 120
        });

        dgvTenants.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "RoomId",
            DataPropertyName = "RoomId",
            Width = 150
        });

        dgvTenants.CellClick += dgvTenants_CellClick;
    }

    private void LoadData()
    {
        tenants = tenantService.Load();
        rooms = roomService.Load();

        dgvTenants.DataSource = null;
        dgvTenants.DataSource = tenants;

        cboRoom.DataSource = rooms;
        cboRoom.DisplayMember = "RoomName";
        cboRoom.ValueMember = "Id";
    }

    private void dgvTenants_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        selectedTenant = dgvTenants.Rows[e.RowIndex].DataBoundItem as Tenant;

        if (selectedTenant != null)
        {
            txtName.Text = selectedTenant.FullName;
            txtPhone.Text = selectedTenant.Phone;
            cboRoom.SelectedValue = selectedTenant.RoomId;
        }
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        Tenant t = new()
        {
            FullName = txtName.Text,
            Phone = txtPhone.Text,
            RoomId = cboRoom.SelectedValue?.ToString() ?? ""
        };

        tenants.Add(t);
        SaveReload();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (selectedTenant == null) return;

        selectedTenant.FullName = txtName.Text;
        selectedTenant.Phone = txtPhone.Text;
        selectedTenant.RoomId = cboRoom.SelectedValue?.ToString() ?? "";

        SaveReload();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedTenant == null) return;

        if (MessageBox.Show("Xóa khách thuê này?", "Xác nhận",
            MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            tenants.Remove(selectedTenant);
            SaveReload();
        }
    }

    private void SaveReload()
    {
        tenantService.Save(tenants);
        LoadData();
        ClearInput();
    }

    private void ClearInput()
    {
        txtName.Clear();
        txtPhone.Clear();
        selectedTenant = null;
    }
}
