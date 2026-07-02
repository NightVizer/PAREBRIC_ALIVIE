using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PAREBRIK_ALIVIE
{
    public partial class FormAcceptBuy : Form
    {
        public static bool accept = false;
        public static Button button;
        public FormAcceptBuy()
        {
            InitializeComponent();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FormAcceptBuy_Load(object sender, EventArgs e)
        {

        }
        public static void ChangeActiveButton(Button button_vr)
        {
            button = button_vr;
        }

        private void buttonAccept_Click(object sender, EventArgs e)
        {
            accept = true;
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            accept = false;
            this.Hide();
        }
    }
}
