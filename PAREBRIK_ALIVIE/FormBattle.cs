using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PAREBRIK_ALIVIE.Battle.Enemy;

namespace PAREBRIK_ALIVIE
{
    public partial class FormBattle : Form
    {
        #region Много картинок
        public static Image imageBrigandOnTheForestGrassLeft = Image.FromFile(@"ImageRecources\Battle\Enemy\BrigandLeft.png");
        public static Image imageRabbitOnTheForestGrassLeft = Image.FromFile(@"ImageRecources\Battle\Enemy\RabbitOnTheForestGrass2.png");
        public static Image imageDarkKnightLeft = Image.FromFile(@"ImageRecources\Battle\Enemy\DarkKnightLeft.png");

        public static Image imageDropRabbitMeatInCell = Image.FromFile(@"ImageRecources\Items\Food\RabbitMeatInCell.png");
        public static Image imageDropFennecSkinInCell = Image.FromFile(@"ImageRecources\Items\Other\FennecSkinInCell.png");

        public static Image imageBackgroundForest = Image.FromFile(@"ImageRecources\Battle\InterfaceOfBattle\BackgroundForest.png");
        public static Image imageBackgroundMountain = Image.FromFile(@"ImageRecources\Battle\InterfaceOfBattle\BackgroundMountain.png");

        #endregion
        public int[] listLocation = new int[2];
        public List<Button> listButtons = new List<Button>();
        public List<Label> listLabelsAttack = new List<Label>();
        public List<Label> listLabelsProtection = new List<Label>();
        public List<Label> listLabelsAction = new List<Label>();
        private MyPictureBox EnemyPictureBox { get; set; }
        private ClassEnemy ClassEnemy { get; set; }
        private ClassMainCharacterPictureBox ClassMainCharacterPictureBox { get; set; } = Program.formMap.ClassMainCharacterPictureBox;
        private ClassMainCharacter ClassMainCharacter { get; set; }
        #region Параметры
        public bool ProtectedHero { get; set; } = false;
        public bool DodgedHero { get; set; } = false;
        public bool PreparedHero { get; set; } = false;
        //Враг
        public bool ProtectedEnemy { get; set; } = false;
        public bool DodgedEnemy { get; set; } = false;
        public bool PreparedEnemy { get; set; } = false;
        #endregion
        #region Временные ограничения на действия

        public int DurationHeavyAttackForMainCharacter { get; set; } = 0;
        public int DurationSpecialAttackForMainCharacter { get; set; } = 0;
        public int DurationPreparationForMainCharacter { get; set; } = 0;
        //Враг
        public int DurationHeavyAttackForEnemy { get; set; } = 0;
        public int DurationSpecialAttackForEnemy { get; set; } = 0;
        public int DurationPreparationForEnemy { get; set; } = 0;
        #endregion
        public FormBattle(MyPictureBox EnemyPictureBox, int y, int x)
        {
            InitializeComponent();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.UpdateStyles();

            #region Разные свойства, события
            listButtons.Add(buttonAttack); listButtons.Add(buttonProtection); listButtons.Add(buttonAction);

            listLabelsAction.Add(labelAction1); listLabelsAction.Add(labelAction2); listLabelsAction.Add(labelAction3);
            listLabelsAction.Add(labelAction4); listLabelsAction.Add(labelAction5);

            listLabelsAttack.Add(labelAttack5); listLabelsAttack.Add(labelAttack4); listLabelsAttack.Add(labelAttack3);
            listLabelsAttack.Add(labelAttack2); listLabelsAttack.Add(labelAttack1);

            listLabelsProtection.Add(labelProtection5); listLabelsProtection.Add(labelProtection4); listLabelsProtection.Add(labelProtection3);
            listLabelsProtection.Add(labelProtection2); listLabelsProtection.Add(labelProtection1);

            buttonAttack.Click += buttonAttack_Click;
            buttonProtection.Click += buttonProtection_Click;
            buttonAction.Click += buttonAction_Click;
            #endregion



            this.EnemyPictureBox = EnemyPictureBox;
            ClassEnemy = this.EnemyPictureBox.myObject as ClassEnemy;
            pictureBoxEnemy.BackgroundImage = GetImageOfEnemyAndChangeBackground(((dynamic)EnemyPictureBox.myObject).Id);

            ClassMainCharacter = ClassMainCharacterPictureBox.myObject as ClassMainCharacter;

            listLocation[0] = y;
            listLocation[1] = x;
        }
        public static void Drop(double Id)
        {
            if (Id == 12.21) 
            {
                Random random = new Random();
                if (random.Next(1, 2 + 1) == 1)
                {
                    bool interactionable = false;
                    bool penetratable = false;
                    bool questSpawnable = false;
                    bool heroHideable = false;
                    FormMap.formForge.Features(10.027, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable);
                    MyPictureBox myPictureBox = new MyPictureBox(interactionable, penetratable,
                        questSpawnable, heroHideable, FormMap.formForge.CreateObject(10.027));
                    FormMap.formInventory.AddItemToList(myPictureBox);
                }

            }
            else if (Id == 12.32) 
            {
                FormMap.formInventory.AddItemToList(Program.formMap.CreateMyPictureBox(10.013, 0, 0, 0, 0, imageDropRabbitMeatInCell));
            }
            else if (Id == 12.31) { return; }
            else if (Id == 12.41)
            {
                FormMap.formInventory.AddItemToList(Program.formMap.CreateMyPictureBox(10.051, 0, 0, 0, 0, imageDropFennecSkinInCell));
            }

        }
        public Image GetImageOfEnemyAndChangeBackground(double Id)
        {
            if (Id == 12.21) 
            {
                this.BackgroundImage = imageBackgroundMountain;
                return imageDarkKnightLeft; 
            }
            else if(Id == 12.31) 
            {
                this.BackgroundImage = imageBackgroundForest;
                return imageBrigandOnTheForestGrassLeft;
            }

            return null;
        }
        private void FormBattle_Load(object sender, EventArgs e)
        {
            UpdateLabels();

            //imageDropRabbitMeatInCell = Image.FromFile(@"ImageRecources\Items\Other\RabbitMeatInCell.png");
            //imageDropFennecSkinInCell = Image.FromFile(@"ImageRecources\Items\Other\FennecSkinInCell.png");
            //imageBackgroundForest = Image.FromFile(@"ImageRecources\Battle\InterfaceOfBattle\BackgroundForest.png");
            //imageBackgroundMountain = Image.FromFile(@"ImageRecources\Battle\InterfaceOfBattle\BackgroundMountain.png");

        }
        #region Кнопки атака, защита, действие
        private void buttonAttack_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            HideAttackProtectionAndActionBattons();

            panelActivity.Show();
            labelBack.Show();
            for (int i = 0; i < listLabelsAttack.Count; i++)
            {
                listLabelsAttack[i].Show();
            }
        }
        private void buttonProtection_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            HideAttackProtectionAndActionBattons();

            panelActivity.Show();
            labelBack.Show();
            for (int i = 0; i < listLabelsProtection.Count; i++)
            {
                listLabelsProtection[i].Show();
            }
        }
        private void buttonAction_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            HideAttackProtectionAndActionBattons();

            panelActivity.Show();
            labelBack.Show();
            for (int i = 0; i < listLabelsAction.Count; i++)
            {
                listLabelsAction[i].Show();
            }
        }
        public void HideAttackProtectionAndActionBattons()
        {
            for (int i = 0; i < listButtons.Count; i++)
            {
                listButtons[i].Hide();
            }
        }
        private void labelBack_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listLabelsAttack.Count; i++) { listLabelsAttack[i].Hide(); }
            for (int i = 0; i < listLabelsProtection.Count; i++) { listLabelsProtection[i].Hide(); }
            for (int i = 0; i < listLabelsAction.Count; i++) { listLabelsAction[i].Hide(); }

            for (int i = 0; i < listButtons.Count(); i++) { listButtons[i].Show(); }
            labelBack.Hide();
            panelActivity.Hide();
        }
        #endregion
        #region Действия
        private void labelAttack1_Click(object sender, EventArgs e)
        {
            ResetToBase("Герой");
            string resultText = "";
            int damage = ClassMainCharacter.CalculateTheDamage("Лёгкий удар", 1, ref resultText);
            ClassEnemy.TakeDamage(damage, ProtectedEnemy, DodgedEnemy, ref resultText);
            EndStepOfPlayer(resultText);
        }
        private void labelAttack2_Click(object sender, EventArgs e)
        {
            ResetToBase("Герой");
            if (DurationHeavyAttackForMainCharacter == 0)
            {
                string resultText = "";
                int damage = ClassMainCharacter.CalculateTheDamage("Тяжёлый удар", 1.3, ref resultText);
                ClassEnemy.TakeDamage(damage, ProtectedEnemy, DodgedEnemy, ref resultText);
                DurationHeavyAttackForMainCharacter = 3 + 1;
                EndStepOfPlayer(resultText);
            }
            else
            {
                AddInformationToTextBox($"На перезарядке, осталось ходов: {DurationHeavyAttackForMainCharacter} ");
            }
        }
        private void labelAttack3_Click(object sender, EventArgs e)
        {
            if (DurationSpecialAttackForMainCharacter == 0 && PreparedHero)
            {
                string resultText = "";
                int damage = ClassMainCharacter.CalculateTheDamage("Особый удар", 1.8, ref resultText);
                ClassEnemy.TakeDamage(damage, ProtectedEnemy, DodgedEnemy, ref resultText);
                DurationSpecialAttackForMainCharacter = 8 + 1;
                ResetToBase("Герой", "Подготовка");
                PreparedHero = false;
                EndStepOfPlayer(resultText);
            }
            else
            {
                if (!PreparedHero) { AddInformationToTextBox("Вы не подготовились к такому удару."); }
                if (DurationSpecialAttackForMainCharacter != 0) { AddInformationToTextBox($"На перезарядке, осталось ходов: {DurationSpecialAttackForMainCharacter} "); }
            }
        }
        private void labelProtection1_Click(object sender, EventArgs e)
        {
            ResetToBase("Герой", "Защита");
            string resultText = "";
            ProtectedHero = true;
            resultText += "\nВы подготовились к блокированию.";
            EndStepOfPlayer(resultText);
        }
        private void labelProtection2_Click(object sender, EventArgs e)
        {
            ResetToBase("Герой", "Уклонение");
            string resultText = "";
            DodgedHero = true;
            resultText += "\nВы подготовились к уклонению.";
            EndStepOfPlayer(resultText);
        }
        private void labelAction1_Click(object sender, EventArgs e)
        {
            ResetToBase("Герой", "Подготовка");
            string resultText = "";
            PreparedHero = true;
            resultText += "\nВы подготовились к СВЕРХ УДАРУ!";
            EndStepOfPlayer(resultText);
        }
        private void labelAction2_Click(object sender, EventArgs e)
        {
            string resultText = "";
            ClassEnemy.Information(ref resultText);
            AddInformationToTextBox(resultText);
        }
        private void labelAction3_Click(object sender, EventArgs e)
        {
            this.Location = new Point(510-450, 66);
            FormMap.formInventory.ShowDialogForm(this);
        }
        private void labelAction4_Click(object sender, EventArgs e)
        {
            ResetToBase("Герой");
            string resultText = "";
            if (ClassMainCharacter.TryToLeaveTheBattle(ref resultText))
            {
                EndStepOfPlayer(resultText);
                ClassEnemy.RecoverHealth(9_999_999);
                this.Dispose();
                Program.formMap.Show();
                Program.formMap.Location = new Point(510, 66);
            }
            else
            {
                EndStepOfPlayer(resultText);
            }

        }
        #endregion

        public void EndStepOfPlayer(string text)
        {
            UpdateLabels();
            for (int i = 1; i < 3+1; i++)
            {
                if (DurationSpecialAttackForMainCharacter > 0) { DurationSpecialAttackForMainCharacter -= 1; }
                else if (DurationHeavyAttackForMainCharacter > 0) { DurationHeavyAttackForMainCharacter -= 1; }
                else if (DurationPreparationForMainCharacter > 0) { DurationPreparationForMainCharacter -= 1; }
            }
            AddInformationToTextBox(text);
            AddInformationToTextBox("---------------------------------");
            if (CheckZeroHealth())
            {
                return;
            }
            StepOfEnemy();
        }
        public void EndStepOfPlayer(string text, bool deletePrepared)
        {
            if (deletePrepared) { ResetToBase("Герой"); }
            for (int i = 1; i < 3 + 1; i++)
            {
                if (DurationSpecialAttackForMainCharacter > 0) { DurationSpecialAttackForMainCharacter -= 1; }
                else if (DurationHeavyAttackForMainCharacter > 0) { DurationHeavyAttackForMainCharacter -= 1; }
                else if (DurationPreparationForMainCharacter > 0) { DurationPreparationForMainCharacter -= 1; }
            }
            AddInformationToTextBox(text);
            AddInformationToTextBox("---------------------------------");
            StepOfEnemy();
        } // Специально для использования предметов
        #region Враг
        public void StepOfEnemy()
        {
            AddInformationToTextBox("Ход врага!");

            string resultText = "";

            Random random = new Random();
            if (DurationSpecialAttackForEnemy == 0 && PreparedEnemy)
            {
                SpecialAttackOfEnemy(ref resultText);
                ResetToBase("Враг");
                EndStepOfEnemy(resultText);
            }
            else if (random.Next(1, 2 + 1) == 1 && DurationSpecialAttackForEnemy == 0)
            {
                PreparedOfEnemy(ref resultText);
                ResetToBase("Враг", "Подготовка");
                EndStepOfEnemy(resultText);
            }
            else if (random.Next(1, 2 + 1) == 1 && DurationHeavyAttackForEnemy == 0)
            {
                HeavyAttackOfEnemy(ref resultText);
                ResetToBase("Враг");
                EndStepOfEnemy(resultText);
            }
            else if (random.Next(1, 8 + 1) == 1)
            {
                DodgedOfEnemy(ref resultText);
                ResetToBase("Враг", "Уклонение");
                EndStepOfEnemy(resultText);
            }
            else if (random.Next(1, 8 + 1) == 1)
            {
                ProtectionOfEnemy(ref resultText);
                ResetToBase("Враг", "Защита");
                EndStepOfEnemy(resultText);
            }
            else
            {
                LightAttackOfEnemy(ref resultText);
                ResetToBase("Враг");
                EndStepOfEnemy(resultText);
            }

        }
        public int LightAttackOfEnemy(ref string resultText)
        {
            return ClassMainCharacter.TakeDamage(ClassEnemy.CalculateTheDamage("Лёгкий удар", 1, ref resultText), ProtectedHero, DodgedHero, ref resultText);
        }
        public int HeavyAttackOfEnemy(ref string resultText)
        {
            DurationHeavyAttackForEnemy = 3 + 1;
            return ClassMainCharacter.TakeDamage(ClassEnemy.CalculateTheDamage("Тяжёлый удар", 1.3, ref resultText), ProtectedHero, DodgedHero, ref resultText);
        }
        public int SpecialAttackOfEnemy(ref string resultText)
        {
            DurationSpecialAttackForEnemy = 8 + 1;
            return ClassMainCharacter.TakeDamage(ClassEnemy.CalculateTheDamage("Особый удар", 1.8, ref resultText), ProtectedHero, DodgedHero, ref resultText);
        }
        public void ProtectionOfEnemy(ref string resultText)
        {
            ProtectedEnemy = true;
            resultText += "\nВраг подготовился к блокированию.";
        }
        public void DodgedOfEnemy(ref string resultText)
        {
            DodgedHero = true;
            resultText += "\nВраг подготовился к уклонению.";
        }
        public void PreparedOfEnemy(ref string resultText)
        {
            PreparedEnemy = true;
            resultText += "\nВраг подготовился к СВЕРХ УДАРУ.";
        }
        public void EndStepOfEnemy(string text)
        {
            UpdateLabels();
            for (int i = 1; i < 3 + 1; i++)
            {
                if (DurationSpecialAttackForEnemy > 0) { DurationSpecialAttackForEnemy -= 1; }
                else if (DurationHeavyAttackForEnemy > 0) { DurationHeavyAttackForEnemy -= 1; }
                else if (DurationPreparationForEnemy > 0) { DurationPreparationForEnemy -= 1; }
            }

            AddInformationToTextBox(text);
            AddInformationToTextBox("---------------------------------");
            CheckZeroHealth();
        }
        #endregion
        public void ResetToBase(string HowEndStep)
        {
            if (HowEndStep == "Враг")
            {
                ProtectedEnemy = false;
                DodgedEnemy = false;
                PreparedEnemy = false;
            }
            else if (HowEndStep == "Герой")
            {
                ProtectedHero = false;
                DodgedHero = false;
                PreparedHero = false;
            }
        }
        public void ResetToBase(string HowEndStep, string excluding)
        {
            if (HowEndStep == "Враг")
            {
                if (excluding == "Защита")
                {
                    DodgedEnemy = false;
                    PreparedEnemy = false;
                }
                else if (excluding == "Уклонение")
                {
                    ProtectedEnemy = false;
                    PreparedEnemy = false;
                }
                else if (excluding == "Подготовка")
                {
                    ProtectedEnemy = false;
                    DodgedEnemy = false;
                }
            }
            else if (HowEndStep == "Герой")
            {
                if (excluding == "Защита")
                {
                    DodgedHero = false;
                    PreparedHero = false;
                }
                else if (excluding == "Уклонение")
                {
                    ProtectedHero = false;
                    PreparedHero = false;
                }
                else if (excluding == "Подготовка")
                {
                    ProtectedHero = false;
                    DodgedHero = false;
                }
            }
        }
        public bool CheckZeroHealth()
        {
            if (ClassMainCharacter.Health == 0)
            {
                ClassMainCharacter.RecoverHealth(1);
                ClassEnemy.RecoverHealth(9_999_999);
                this.Dispose();
                Program.formMap.Show();
                Program.formMap.Location = new Point(510, 66);
                return true;
            }
            else if (ClassEnemy.Health == 0)
            {
                ClassMainCharacter.AddMoney(ClassEnemy.Money);
                Program.formMap.matrixMapNumbers[listLocation[0], listLocation[1]] = GetNewId(Program.formMap.matrixMapNumbers[listLocation[0], listLocation[1]]);
                Program.formMap.Controls.Remove(Program.formMap.matrixMap[listLocation[0], listLocation[1]]);
                Program.formMap.matrixMap[listLocation[0], listLocation[1]] = Program.formMap.CreateMyPictureBox(Program.formMap.matrixMapNumbers[listLocation[0], listLocation[1]],
                    listLocation[0], listLocation[1], Program.formMap.matrixMap[listLocation[0], listLocation[1]].Location.X, 
                    Program.formMap.matrixMap[listLocation[0], listLocation[1]].Location.Y);
                Program.formMap.Show();
                Program.formMap.Location = new Point(510, 66);
                Program.formMap.Controls.Add(Program.formMap.matrixMap[listLocation[0], listLocation[1]]);
                this.Dispose();

                return true;
            }
            return false;
        }
        public double GetNewId(double Id)
        {
            if (Id == 12.31) { return 3.3; }
            if (Id == 12.32) { return 3.3; }

            return 0;
        }
        public void UpdateLabels()
        {
            labelHealth.Text = Convert.ToString(ClassMainCharacter.Health) + '/' + Convert.ToString(ClassMainCharacter.MaxHealth);
        }
        public void AddInformationToTextBox(string text)
        {
            UpdateLabelWithLimit(labelText, text, 11);
        }
        public void UpdateLabelWithLimit(Label labelControl, string newTextEntry, int maxLines)
        {
            if (labelControl == null)
            {
                // Можно выбросить ArgumentNullException или просто ничего не делать.
                // Для примера, выходим из метода, если labelControl не существует.
                return;
            }

            // Обработка случая, если newTextEntry равен null (превращаем в пустую строку)
            string textToAdd = newTextEntry ?? "";

            // 1. Добавляем новую строку (newTextEntry) в labelControl.
            if (string.IsNullOrEmpty(labelControl.Text))
            {
                labelControl.Text = textToAdd;
            }
            else
            {
                // Добавляем новую запись с новой строки. Используем '\n' согласно вашему определению строки.
                labelControl.Text += "\n" + textToAdd;
            }

            // 2. Проверка на maxLines.
            // Если maxLines <= 0, то текст в метке должен быть пустым.
            if (maxLines <= 0)
            {
                labelControl.Text = "";
                return;
            }

            // Разбиваем текст на строки.
            // Метод Split('\n') корректно обрабатывает ваш случай:
            // "строка1\nстрока2" -> {"строка1", "строка2"} (2 строки)
            // "строка1\n\nстрока2" -> {"строка1", "", "строка2"} (3 строки, пустая строка учитывается)
            // "строка1\n" -> {"строка1", ""} (2 строки, последняя пустая строка учитывается)
            List<string> lines = labelControl.Text.Split('\n').ToList();

            // 3. Если количество строк больше maxLines, удаляем строки с начала.
            if (lines.Count > maxLines)
            {
                // Оставляем только последние 'maxLines' строк.
                // Например, если lines.Count = 5, а maxLines = 3,
                // то lines.Skip(5 - 3) пропустит первые 2 строки.
                var linesToKeep = lines.Skip(lines.Count - maxLines).ToList();
                labelControl.Text = string.Join("\n", linesToKeep);
            }
        }
    }
}

