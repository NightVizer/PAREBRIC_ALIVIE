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
    public partial class FormTest : Form
    {
        public FormTest()
        {
            InitializeComponent();
        }
        public void FormTestViewBiome(int x, int y, int numberOfElements, double[,] matrixMapNumbers)
        {
            for (int j = x; j < x + numberOfElements; j++)
            {

                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.HeaderText = $"{j}";
                column.Name = "Column1";
                column.Width = 50;
            }

            for (int i = y; i < y + numberOfElements; i++)
            {
                List<string> row = new List<string>();
                for (int j = x; j < x + numberOfElements; j++)
                {
                    row.Add(Convert.ToString(matrixMapNumbers[i, j]));
                }
            }
        }
        public void ShowImage(Image image)
        {
            pictureBox1.Image = image;
        }
    }
}
