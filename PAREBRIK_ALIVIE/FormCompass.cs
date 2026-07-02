using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PAREBRIK_ALIVIE
{
    public partial class FormCompass : Form
    {
        public FormCompass()
        {
            InitializeComponent();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        public void CalculateDirection( int targetY, int targetX, double thresholdRatio)
        {
            int distanceY = targetY - Program.formMap.location[0];
            int distanceX = targetX - Program.formMap.location[1];

            string directionText;

            if (Math.Abs(distanceY) <= 16 && Math.Abs(distanceX) <= 16)
            {
                labelDirection.Text = "Вы уже находитесь в городе!";
                return;
            }
            else
            {
                double absX = Math.Abs((double)distanceX); // Используем double для деления
                double absY = Math.Abs((double)distanceY);

                // Проверяем доминирование с учетом порога
                // (Добавляем маленькое значение epsilon, чтобы избежать деления на ноль, если Y=0)
                double epsilon = 1e-9;
                if (absX > (absY + epsilon) * thresholdRatio) // Значительно больше по X
                {
                    directionText = (distanceX > 0) ? "Город в восточном направлении" : "Город в западном направлении";
                }
                else if (absY > (absX + epsilon) * thresholdRatio) // Значительно больше по Y
                {
                    directionText = (distanceY < 0) ? "Город в северном направлении" : "Город в южном направлении";
                }
                else // Ни одно направление не доминирует значительно -> диагональ или почти равны
                {
                    // Используем оригинальную логику для 8 направлений (без учета "на месте")
                    int signY = Math.Sign(distanceY);
                    int signX = Math.Sign(distanceX);

                    if (signX == 0 && signY < 0) directionText = "Город в северном направлении";
                    else if (signX == 0 && signY > 0) directionText = "Город в южном направлении";
                    else if (signX < 0 && signY == 0) directionText = "Город в западном направлении";
                    else if (signX > 0 && signY == 0) directionText = "Город в восточном направлении";
                    else if (signX > 0 && signY < 0) directionText = "Город в северо-восточном направлении";
                    else if (signX < 0 && signY < 0) directionText = "Город в северо-западном направлении";
                    else if (signX > 0 && signY > 0) directionText = "Город в юго-восточном направлении";
                    else // (signX < 0 && signY > 0)
                        directionText = "Город в юго-западном направлении";
                }
            }

            if (labelDirection != null)
            {
                labelDirection.Text = directionText;
            }
            else
            {
                Console.WriteLine("Ошибка: Label для отображения направления не найден.");
            }
        }
        private void FormCompass_Load(object sender, EventArgs e)
        {
            Program.formMap.Location = new Point(Program.formMap.Location.X - 450, Program.formMap.Location.Y);

            this.StartPosition = FormStartPosition.CenterScreen;
            this.Location = new Point(this.Location.X + 450, this.Location.Y);

            CalculateDirection(500,500,2);
        }

        private void FormCompass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Program.formMap.Location = new Point(Program.formMap.Location.X + 450, Program.formMap.Location.Y);
                this.Hide();
            }
            if (e.KeyCode == Keys.C)
            {
                Program.formMap.Location = new Point(Program.formMap.Location.X + 450, Program.formMap.Location.Y);
                this.Hide();
            }
        }
    }
}
