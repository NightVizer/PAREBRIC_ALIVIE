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
    public partial class FormQuestsList : Form
    {
        public int numberOfQuest = 0;
        public List<string> QuestsText = new List<string>();
        public List<int> QuestReward = new List<int>();

        public FormQuestsList()
        {
            InitializeComponent();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FormQuestsList_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                numberOfQuest = 0;
                labelQuestText.Text = QuestsText[numberOfQuest];
                labelReward.Text = "Награда: " + QuestReward[numberOfQuest].ToString();

                try
                {
                    QuestsText[numberOfQuest + 1] = QuestsText[numberOfQuest + 1];
                    labelContinue.Visible = true;
                }
                catch
                {
                    labelContinue.Visible = false;
                }
                try
                {
                    QuestsText[numberOfQuest - 1] = QuestsText[numberOfQuest - 1];
                    labelBack.Visible = true;
                }
                catch
                {
                    labelBack.Visible = false;
                }
                this.Activate();
                this.Focus();
            }
        }

        private void labelBack_Click(object sender, EventArgs e)
        {
            numberOfQuest--;
            labelQuestText.Text = QuestsText[numberOfQuest];
            labelReward.Text = "Награда: " + QuestReward[numberOfQuest].ToString();
            labelContinue.Visible = true;
            try
            {
                QuestsText[numberOfQuest - 1] = QuestsText[numberOfQuest - 1];
                labelBack.Visible = true;
            }
            catch
            {
                labelBack.Visible = false;
            }
            this.Activate();
            this.Focus();
        }

        private void labelContinue_Click(object sender, EventArgs e)
        {
            numberOfQuest++;
            labelQuestText.Text = QuestsText[numberOfQuest];
            labelReward.Text = "Награда: " + QuestReward[numberOfQuest].ToString();
            labelBack.Visible = true;
            try
            {
                QuestsText[numberOfQuest + 1] = QuestsText[numberOfQuest + 1];
                labelContinue.Visible = true;
            }
            catch
            {
                labelContinue.Visible = false;
            }
            this.Activate();
            this.Focus();
        }

        private void FormQuestsList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Program.formMap.Location = new Point(Program.formMap.Location.X + 450, Program.formMap.Location.Y);
                this.Hide();
            }
            if (e.KeyCode == Keys.Tab)
            {
                Program.formMap.Location = new Point (Program.formMap.Location.X + 450, Program.formMap.Location.Y);
                this.Hide();
            }
        }
        public void DeleteQuest(string TextOfQuest)
        {
            for (int i = 0; i < QuestsText.Count; i++)
            {
                if (QuestsText[i] == TextOfQuest)
                {
                    QuestsText.RemoveAt(i);
                    QuestReward.RemoveAt(i);
                }
            }
        }

        private void FormQuestsList_Load(object sender, EventArgs e)
        {
            Program.formMap.Location = new Point(Program.formMap.Location.X - 450, Program.formMap.Location.Y);

            this.StartPosition = FormStartPosition.CenterScreen;
            this.Location = new Point(this.Location.X + 450 , this.Location.Y);

            numberOfQuest = 0;
            labelQuestText.Text = QuestsText[numberOfQuest];

            try
            {
                QuestsText[numberOfQuest + 1] = QuestsText[numberOfQuest + 1];
                labelContinue.Visible = true;
            }
            catch
            {

            }
            try
            {
                QuestsText[numberOfQuest - 1] = QuestsText[numberOfQuest - 1];
                labelBack.Visible = true;
            }
            catch
            {

            }
            this.Activate();
            this.Focus();
        }
    }
}
