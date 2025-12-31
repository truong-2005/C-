using System.Windows.Forms;
using System.Drawing;

namespace Quanlynhatro;

partial class FormBill
{
    ComboBox cboRoom;
    TextBox txtElectric, txtWater;
    Button btnCalc;
    Label lblResult;

    private void InitializeComponent()
    {
        cboRoom = new ComboBox();
        txtElectric = new TextBox();
        txtWater = new TextBox();
        btnCalc = new Button();
        lblResult = new Label();

        cboRoom.Location = new Point(20, 20);
        txtElectric.Location = new Point(20, 60);
        txtWater.Location = new Point(140, 60);

        btnCalc.Text = "Tính tiền";
        btnCalc.Location = new Point(260, 58);
        btnCalc.Click += btnCalc_Click;

        lblResult.Location = new Point(20, 110);
        lblResult.Size = new Size(300, 50);

        Controls.AddRange(new Control[]
        {
            cboRoom, txtElectric, txtWater,
            btnCalc, lblResult
        });

        Text = "Tính tiền phòng";
        ClientSize = new Size(380, 200);
    }
}
