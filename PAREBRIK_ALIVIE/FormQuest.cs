using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PAREBRIK_ALIVIE.Items;

namespace PAREBRIK_ALIVIE
{
    public partial class FormQuest : Form
    {
        public bool realVisible = false;
        public int progressOfCompliting = 1;
        public double Id = 0;
        public string textOfQuest = "";
        public int reward = 0;
        public int countOfNeedItems = 0;
        public double idOfNeedItems = 0;
        public static bool acceptOrCancel;
        public static int y;
        public static int x;
        public FormQuest(double Id)
        {
            InitializeComponent();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Id = Id;
            labelTextOfQuest.Text = GenerateQuestTextConditions();
            textOfQuest = labelTextOfQuest.Text;

            this.BackgroundImage = Image.FromFile(@"ImageRecources\Quest\BackgroundWithInhabitant.png");
        }
        public void QuestFormShow()
        {
            realVisible = true;
            this.ShowDialog();
        }
        public void QuestFormHide()
        {
            realVisible = false;
            this.Hide();
        }
        public string GenerateQuestTextConditions()
        {
            Random random = new Random();
            int i = random.Next(1, 4 + 1);
            if (i == 1)
            {
                countOfNeedItems = random.Next(5, 20);
                idOfNeedItems = 10.011;
                reward = GetReward();
                labelReward.Text += reward.ToString();
                return $"Слушай, надо принести {countOfNeedItems} яблок.\nЕсли что, они встречаются в лесу.";
            }
            else if (i == 2)
            {
                countOfNeedItems = random.Next(5, 20);
                idOfNeedItems = 10.051;
                reward = GetReward();
                labelReward.Text += reward.ToString();
                return $"Слушай, надо принести {countOfNeedItems} шкур Фенека.\nОни живут в пустыне.";
            }
            else if (i == 3)
            {
                countOfNeedItems = random.Next(5, 20);
                idOfNeedItems = 10.012;
                reward = GetReward();
                labelReward.Text += reward.ToString();
                return $"Слушай, надо принести {countOfNeedItems} лимонов.\nТы можешь их найти на поле.";
            }
            else if (i == 4)
            {
                countOfNeedItems = random.Next(5, 20);
                idOfNeedItems = 10.013;
                reward = GetReward();
                labelReward.Text += reward.ToString();
                return $"Слушай, надо принести {countOfNeedItems} штук мяса кроликов.\nЕсли что, они живут в лесах, главное не заблудись!.";
            }

            return "Error GenerateQuestText";
        }
        public int GetReward()
        {
            if (idOfNeedItems == 10.011)
            {
                if ( countOfNeedItems <= 10)
                {
                    return GetResultReward(15,2);
                }
                else
                {
                    return GetResultReward(20, 2);
                }
            }
            else if(idOfNeedItems == 10.012)
            {
                if (countOfNeedItems <= 10)
                {
                    return GetResultReward(15, 1);
                }
                else
                {
                    return GetResultReward(20, 1);
                }
            }
            else if(idOfNeedItems == 10.013)
            {
                if (countOfNeedItems <= 10)
                {
                    return GetResultReward(15, 5);
                }
                else
                {
                    return GetResultReward(20, 5);
                }
            }
            else if (idOfNeedItems == 10.051)
            {
                if (countOfNeedItems <= 10)
                {
                    return GetResultReward(15, 20);
                }
                else
                {
                    return GetResultReward(20, 20);
                }
            }

            return 0;
        }
        public int GetResultReward(int bet, int sellPrice)
        {
            return countOfNeedItems * sellPrice + Convert.ToInt32(Math.Truncate(Convert.ToDouble(countOfNeedItems * sellPrice) / 100 * bet));
        }
        private void FormQuest_Load(object sender, EventArgs e)
        {
            if (progressOfCompliting == 1)
            {
                labelCancel.Text = "[отказаться]";
                labelAccept.Text = "[принять]";
                labelTextOfQuest.Text = textOfQuest;
            }
            if (progressOfCompliting == 2)
            {
                var grouped = FormInventory.listInventoryWithRepeats
.GroupBy(x => ((dynamic)x.myObject).Id)
.Select(group => new
{
Element = group.Key, // Значение
Count = group.Count() // Количество повторений
});

                foreach (var group in grouped)
                {
                    if (group.Element == idOfNeedItems)
                    {
                        if (countOfNeedItems < group.Count)
                        {
                            labelAccept.Text = "[отдать]";
                            labelTextOfQuest.Text = "Отлично! у тебя всё есть! Давай сюда!";
                            return;
                        }
                        else
                        {
                            labelTextOfQuest.Text = "Ты ещё не выполнил все условия";
                            labelAccept.Text = "";
                            labelCancel.Text = "[назад]";
                            return;
                        }
                    }
                }
                if (grouped.Count() == 0)
                {
                    labelTextOfQuest.Text = "Ты ещё не выполнил все условия";
                    labelAccept.Text = "";
                    labelCancel.Text = "[назад]";
                    return;
                }

            }
        }
        public void labelCancel_Click(object sender, EventArgs e)
        {
            if (progressOfCompliting == 1)
            {
                acceptOrCancel = false;
                Program.formMap.Show();
                QuestFormHide();
                return;
            }
            if (progressOfCompliting == 2)
            {
                acceptOrCancel = false;
                Program.formMap.Show();
                QuestFormHide();
                return;
            }
            if (progressOfCompliting == 3)
            {
                acceptOrCancel = false;
                Program.formMap.Show();
                QuestFormHide();
                return;
            }

            Program.formMap.Show();
            QuestFormHide();
        }

        private void labelAccept_Click(object sender, EventArgs e)
        {
            if (progressOfCompliting == 1)
            {
                acceptOrCancel = true;
                progressOfCompliting = 2;

                if (Id == 5.611) { Id = 5.612; }
                if (Id == 5.61) { Id = 5.62; }

                FormMap.formQuestsList.QuestsText.Add(textOfQuest);
                FormMap.formQuestsList.QuestReward.Add(reward);

                Program.formMap.Show();
                QuestFormHide();
                return;
            }
            if (progressOfCompliting == 2)
            {
                acceptOrCancel = true;

                var grouped = FormInventory.listInventoryWithRepeats
 .GroupBy(x => ((dynamic)x.myObject).Id)
 .Select(group => new
 {
     Element = group.Key, // Значение
     Count = group.Count() // Количество повторений
 });

                foreach (var group in grouped)
                {
                    if (group.Element == idOfNeedItems)
                    {
                        while (true)
                        {
                            if (countOfNeedItems <= group.Count)
                            {
                                FormMap.formInventory.RemoveItemFromList(group.Element);
                                countOfNeedItems--;
                            }
                            if (countOfNeedItems == 0)
                            {
                                ((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money += reward;
                                if (Id == 5.612) { Id = 5.601; }
                                if (Id == 5.62) { Id = 5.601; }
                                progressOfCompliting = 3;
                                FormMap.formQuestsList.DeleteQuest(textOfQuest);
                                Program.formMap.Show();
                                QuestFormHide();
                                return;
                            }
                        }
                    }
                }

                Program.formMap.Show();
                QuestFormHide();
                return;
            }

            Program.formMap.Show();
            QuestFormHide();
        }
    }
}
