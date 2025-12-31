using System.Windows.Forms;
using System.Drawing;

namespace Quanlynhatro;

partial class FormContract
{
    ComboBox cboTenant, cboRoom;
    DateTimePicker dtpStart;
    Button btnAdd;

    private void InitializeComponent()
    {
        cboTenant = new ComboBox();
        cboRoom = new ComboBox();
        dtpStart = new DateTimePicker();
        btnAdd = new Button();

        cboTenant.Location = new Point(20, 20);
        cboRoom.Location = new Point(230, 20);
        dtpStart.Location = new Point(440, 20);

        btnAdd.Text = "Lập hợp đồng";
        btnAdd.Location = new Point(650, 18);
        btnAdd.Click += btnAdd_Click;

        Controls.AddRange(new Control[]
        {
            cboTenant, cboRoom, dtpStart, btnAdd
        });

        Text = "Hợp đồng thuê";
        ClientSize = new Size(820, 100);
    }
}
