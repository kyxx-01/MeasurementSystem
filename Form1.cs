
using System.Drawing;
namespace MeasurementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void closebtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void userbx_Click(object sender, EventArgs e)
        {
            userbx.BackColor = Color.White;
            userpnl.BackColor = Color.White;
            pswrdpnl.BackColor = SystemColors.Control;
            pswrdbx.BackColor = SystemColors.Control;
        }

        private void pswrdbx_Click(object sender, EventArgs e)
        {
            pswrdbx.BackColor = Color.White;
            pswrdpnl.BackColor = Color.White;
            userpnl.BackColor = SystemColors.Control;
            userbx.BackColor = SystemColors.Control;
        }
    }
}
