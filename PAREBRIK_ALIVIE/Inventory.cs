using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PAREBRIK_ALIVIE.Biome;
using PAREBRIK_ALIVIE.Interfaces;
using PAREBRIK_ALIVIE.Items;

namespace PAREBRIK_ALIVIE
{
    public partial class FormInventory : Form
    {
        #region Много картинок
        public static Image imageInventoryCell = Image.FromFile(@"ImageRecources\Inventory\Cell.png");
        //Еда
        public static Image imageAppleInCell = Image.FromFile(@"ImageRecources\Items\Food\AppleInCell.png");
        public static Image imageLimonInCell = Image.FromFile(@"ImageRecources\Items\Food\LimonInCell.png");
        public static Image imageRabbitMeatInCell = Image.FromFile(@"ImageRecources\Items\Food\RabbitMeatInCell.png");
        //Аксесы
        public static Image imageRingOfFortuneInCellForInventory = Image.FromFile(@"ImageRecources\Items\Accessories\RingOfFortune\RingOfFortuneInCellForInventory.png");
        //Оружие
        public static Image imageStandartSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\StandartSword\StandartSwordInCellForInventory.png");
        public static Image imageSwampSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\SwampSword\SwampSwordInCellForInventory.png");
        public static Image imageCopperSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\CopperSword\CopperSwordInCellForInventory.png");
        public static Image imageIronSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\IronSword\IronSwordInCellForInventory.png");
        public static Image imageSteelSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\SteelSword\SteelSwordInCellForInventory.png");
        public static Image imageTitanSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\TitanSword\TitanSwordInCellForInventory.png");
        public static Image imageIrridiumSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\IrridiumSword\IrridiumSwordInCellForInventory.png");
        public static Image imageTimoriumSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\TimoriumSword\TimoriumSwordInCellForInventory.png");
        public static Image imageAdritiumSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\AdritiumSword\AdritiumSwordInCellForInventory.png");
        //Броня
        public static Image imageStandartArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\StandartArmor\StandartArmorInCellForInventory.png");
        public static Image imageFabricaeArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\FabricaeArmor\FabricaeArmorInCellForInventory.png");
        public static Image imageAerisArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\AerisArmor\AerisArmorInCellForInventory.png");
        public static Image imageLinothoraxArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\LinothoraxArmor\LinothoraxArmorInCellForInventory.png");
        public static Image imageIronArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\IronArmor\IronArmorInCellForInventory.png");
        public static Image imageSteelArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\SteelArmor\SteelArmorInCellForInventory.png");
        public static Image imageKevlarArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\KevlarArmor\KevlarArmorInCellForInventory.png");
        //Другое
        public static Image imageFennecSkinInCell = Image.FromFile(@"ImageRecources\Items\Other\FennecSkinInCell.png");
        #endregion
        public static ObservableCollection<MyPictureBox> listInventoryWithRepeats = new ObservableCollection<MyPictureBox>();
        public static ObservableCollection<MyPictureBox> listInventoryNoRepeats = new ObservableCollection<MyPictureBox>();
        public static List<Button> listButtons = new List<Button>();

        private ClassMainCharacterPictureBox ClassMainCharacterPictureBox;
        private ClassMainCharacter ClassMainCharacter;

        public object WhoCallThisForm = null;

        public FormInventory()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.UpdateStyles();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            #region Разные свойства и картинки кнопкам, события
            listButtons.Add(button1); listButtons.Add(button2); listButtons.Add(button3); listButtons.Add(button4);
            listButtons.Add(button5); listButtons.Add(button6); listButtons.Add(button7); listButtons.Add(button8);

            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button5.BackgroundImageLayout = ImageLayout.Stretch;
            button6.BackgroundImageLayout = ImageLayout.Stretch;
            button7.BackgroundImageLayout = ImageLayout.Stretch;
            button8.BackgroundImageLayout = ImageLayout.Stretch;

            button1.ForeColor = Color.White;
            button2.ForeColor = Color.White;
            button3.ForeColor = Color.White;
            button4.ForeColor = Color.White;
            button5.ForeColor = Color.White;
            button6.ForeColor = Color.White;
            button7.ForeColor = Color.White;
            button8.ForeColor = Color.White;

            button1.BackgroundImage = imageInventoryCell;
            button2.BackgroundImage = imageInventoryCell;
            button3.BackgroundImage = imageInventoryCell;
            button4.BackgroundImage = imageInventoryCell;
            button5.BackgroundImage = imageInventoryCell;
            button6.BackgroundImage = imageInventoryCell;
            button7.BackgroundImage = imageInventoryCell;
            button8.BackgroundImage = imageInventoryCell;

            button1.BackColor = Color.Transparent;
            button2.BackColor = Color.Transparent;
            button3.BackColor = Color.Transparent;
            button4.BackColor = Color.Transparent;
            button5.BackColor = Color.Transparent;
            button6.BackColor = Color.Transparent;
            button7.BackColor = Color.Transparent;
            button8.BackColor = Color.Transparent;

            button1.MouseHover += button_MouseHover;
            button2.MouseHover += button_MouseHover;
            button3.MouseHover += button_MouseHover;
            button4.MouseHover += button_MouseHover;
            button5.MouseHover += button_MouseHover;
            button6.MouseHover += button_MouseHover;
            button7.MouseHover += button_MouseHover;
            button8.MouseHover += button_MouseHover;

            button1.MouseLeave += button_MouseLeave;
            button2.MouseLeave += button_MouseLeave;
            button3.MouseLeave += button_MouseLeave;
            button4.MouseLeave += button_MouseLeave;
            button5.MouseLeave += button_MouseLeave;
            button6.MouseLeave += button_MouseLeave;
            button7.MouseLeave += button_MouseLeave;
            button8.MouseLeave += button_MouseLeave;
            #endregion

            panelTip.BackgroundImage = Image.FromFile(@"ImageRecources\Inventory\Clue.png");
            panelTip.BackgroundImageLayout = ImageLayout.Stretch;
            panelTip.BorderStyle = BorderStyle.None;
            panelTip.TabStop = false;
            panelTip.BackColor = Color.Transparent;

            labelTip.BackColor = Color.Transparent;
            labelTip.Font = new Font("Alagard-12px-unicode", 8);

            labelMoney.BackColor = Color.Transparent;
            labelMoney.Font = new Font("Alagard-12px-unicode", 18);

            pictureBox1.Image = Image.FromFile(@"ImageRecources\Inventory\Coin.png");
            pictureBox1.BackColor = Color.Transparent;


            listInventoryWithRepeats.CollectionChanged += List_Changed;
            listInventoryNoRepeats.CollectionChanged += List_Changed;

            button1.MouseDown += Mouse_Down;
            button2.MouseDown += Mouse_Down;
            button3.MouseDown += Mouse_Down;
            button4.MouseDown += Mouse_Down;
            button5.MouseDown += Mouse_Down;
            button6.MouseDown += Mouse_Down;
            button7.MouseDown += Mouse_Down;
            button8.MouseDown += Mouse_Down;
        }
        #region Единоразовое генерация автосвойств
        public void GeneratePrivateFields()
        {
            ClassMainCharacterPictureBox = Program.formMap.ClassMainCharacterPictureBox;
            ClassMainCharacter = ClassMainCharacterPictureBox.myObject as ClassMainCharacter;
        }
        #endregion
        public void List_Changed(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {

            int i = 0;
            for (int j = 0; j < 7 + 1; j++)
            {
                listButtons[j].BackgroundImage = imageInventoryCell;
                listButtons[j].Text = "";
            }
            if (listInventoryWithRepeats != null)
            {
                var grouped = listInventoryWithRepeats
                    .GroupBy(x => ((dynamic)x.myObject).Id)
                    .ToList();

                foreach (var group in grouped)
                {
                    int totalCount = group.Count();
                    var firstElement = group.First(); // нужен для картинки

                    while (totalCount > 0 && i < listButtons.Count)
                    {
                        int stackSize = Math.Min(24, totalCount); // максимум 24 предмета на стак
                        listButtons[i].BackgroundImage = GetImageOfObject(firstElement);
                        if (stackSize > 1)
                        {
                            listButtons[i].Text = $"x{stackSize}";
                        }
                        i++;
                        totalCount -= stackSize;
                    }
                }
            }
            if (listInventoryNoRepeats != null)
            {
                for (int sch = 0; sch < listInventoryNoRepeats.Count; sch++, i++)
                {
                    listButtons[i].BackgroundImage = GetImageOfObject(listInventoryNoRepeats[sch]);

                }
            }
        }
        public bool WithSpaceOrFull()
        {
            int stackableSlots = 0;

            var grouped = listInventoryWithRepeats
                .GroupBy(x => ((dynamic)x.myObject).Id);

            foreach (var group in grouped)
            {
                int count = group.Count();
                int fullStacks = count / 24;
                int partialStack = count % 24 > 0 ? 1 : 0;
                stackableSlots += fullStacks + partialStack;
            }

            return stackableSlots + listInventoryNoRepeats.Count < 8;
        }
        public bool AddItemToList(MyPictureBox myPictureBox)
        {
            dynamic myObject = myPictureBox.myObject;

            if (myObject.Stackable)
            {
                Random random = new Random();
                var existingStack = listInventoryWithRepeats
                    .Where(x => ((dynamic)x.myObject).Id == myObject.Id)
                    .ToList();

                int countInStack = existingStack.Count % 24;

                if (countInStack > 0)
                {
                    if (((ClassMainCharacter)Program.formMap.ClassMainCharacterPictureBox.myObject).Fortune > 1
                        && random.Next(1, 6 + 1 - ((ClassMainCharacter)Program.formMap.ClassMainCharacterPictureBox.myObject).Fortune) == 1)
                    {
                        listInventoryWithRepeats.Add(myPictureBox);
                    }
                    listInventoryWithRepeats.Add(myPictureBox); // Просто добавляем к существующему стаку
                    return true;
                }
                else if (WithSpaceOrFull())
                {
                    if (((ClassMainCharacter)Program.formMap.ClassMainCharacterPictureBox.myObject).Fortune > 1
    && random.Next(1, 6 + 1 - ((ClassMainCharacter)Program.formMap.ClassMainCharacterPictureBox.myObject).Fortune) == 1)
                    {
                        listInventoryWithRepeats.Add(myPictureBox);
                    }
                    listInventoryWithRepeats.Add(myPictureBox); // Создаём новый стак, если есть место
                    return true;
                }
                else
                {
                    return false; // Нет места для нового стака
                }
            }
            else if (!myObject.Stackable && WithSpaceOrFull())
            {
                listInventoryNoRepeats.Add(myPictureBox);
                return true;
            }
            return false;
        }
        public void RemoveItemFromList(double id)
        {
            for (int i = 0; i < listInventoryWithRepeats.Count; i++)
            {
                dynamic myObject = listInventoryWithRepeats[i].myObject;
                if (myObject.Id == id)
                {
                    listInventoryWithRepeats.RemoveAt(i);
                    return;
                }
            }
            for (int i = 0; i < listInventoryNoRepeats.Count; i++)
            {
                dynamic myObject = listInventoryNoRepeats[i].myObject;
                if (myObject.Id == id)
                {
                    listInventoryNoRepeats.RemoveAt(i);
                    return;
                }
            }
        }
        public bool IsThereItem(dynamic myObject)
        {
            var listDistinct = listInventoryWithRepeats.GroupBy(x => ((dynamic)x.myObject).Id).Select(g => g.First()).ToList();
            for (int i = 0; i < listDistinct.Count; i++)
            {
                dynamic myObject_vr = listDistinct[i].myObject;
                if (myObject.Id == myObject_vr.Id)
                {
                    return true;
                }
            }
            return false;
        }
        private void FormInventory_Load(object sender, EventArgs e)
        {
            this.Location = new Point(640 + 450, 324);
            this.Activate();
            this.Focus();
        }
        private void FormInventory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.E || e.KeyCode == Keys.Escape)
            {
                if (WhoCallThisForm != null && WhoCallThisForm is FormBattle)
                {
                    FormBattle formSender = (FormBattle)WhoCallThisForm;
                    if (formSender.Visible == true)
                    {
                        formSender.Location = new Point(510, 66);
                        this.Location = new Point(640, 324);
                        this.Hide();
                    }
                }
                else
                {
                    if (FormMap.formEquipment.Visible == true)
                    {
                        FormMap.formEquipment.Location = new Point(640, 324);
                        FormMap.formEquipment.Hide();
                        Program.formMap.Show();
                    }
                    else if (FormMap.formTrader.Visible)
                    {
                        FormMap.formTrader.Location = new Point(640, 324);
                        FormMap.formTrader.Hide();
                        Program.formMap.Show();
                    }
                    else
                    {
                        Program.formMap.Location = new Point(510, 66);
                    }
                    this.Location = new Point(640, 324);
                    this.Hide();
                }
            }
        }
        public static Image GetImageOfObject(MyPictureBox myPictureBox)
        {
            dynamic myObject = myPictureBox.myObject;
            //еда
            if (myObject.Id == 10.011) { return imageAppleInCell; }
            else if (myObject.Id == 10.012) { return imageLimonInCell; }
            else if (myObject.Id == 10.013) { return imageRabbitMeatInCell; }
            //аксесы
            else if (myObject.Id == 10.041) { return imageRingOfFortuneInCellForInventory; }
            //мечи
            else if (myObject.Id == 10.201) { return imageStandartSwordInCell; }
            else if (myObject.Id == 10.021) { return imageSwampSwordInCell; }
            else if (myObject.Id == 10.022) { return imageCopperSwordInCell; }
            else if (myObject.Id == 10.023) { return imageIronSwordInCell; }
            else if (myObject.Id == 10.024) { return imageSteelSwordInCell; }
            else if (myObject.Id == 10.025) { return imageTitanSwordInCell; }
            else if (myObject.Id == 10.026) { return imageIrridiumSwordInCell; }
            else if (myObject.Id == 10.027) { return imageTimoriumSwordInCell; }
            else if (myObject.Id == 10.028) { return imageAdritiumSwordInCell; }
            //броня
            else if (myObject.Id == 10.301) { return imageStandartArmorInCell; }
            else if (myObject.Id == 10.031) { return imageFabricaeArmorInCell; }
            else if (myObject.Id == 10.032) { return imageAerisArmorInCell; }
            else if (myObject.Id == 10.033) { return imageLinothoraxArmorInCell; }
            else if (myObject.Id == 10.034) { return imageIronArmorInCell; }
            else if (myObject.Id == 10.035) { return imageSteelArmorInCell; }
            else if (myObject.Id == 10.036) { return imageKevlarArmorInCell; }
            //Другое
            else if (myObject.Id == 10.051) { return imageFennecSkinInCell; }

            return Image.FromFile(@"ImageRecources\Error.png");
        }
        private void button_MouseHover(object sender, EventArgs e)
        {
            Button button = sender as Button;

            //еда
            if (button.BackgroundImage == imageAppleInCell) { ViewTip(10.011); }
            else if (button.BackgroundImage == imageLimonInCell) { ViewTip(10.012); }
            else if (button.BackgroundImage == imageRabbitMeatInCell) { ViewTip(10.013); }
            //аксесы
            else if (button.BackgroundImage == imageRingOfFortuneInCellForInventory) { ViewTip(10.041); }
            //мечи
            else if (button.BackgroundImage == imageStandartSwordInCell) { ViewTip(10.201); }
            else if (button.BackgroundImage == imageSwampSwordInCell) { ViewTip(10.021); }
            else if (button.BackgroundImage == imageCopperSwordInCell) { ViewTip(10.022); }
            else if (button.BackgroundImage == imageIronSwordInCell) { ViewTip(10.023); }
            else if (button.BackgroundImage == imageSteelSwordInCell) { ViewTip(10.024); }
            else if (button.BackgroundImage == imageTitanSwordInCell) { ViewTip(10.025); }
            else if (button.BackgroundImage == imageIrridiumSwordInCell) { ViewTip(10.026); }
            else if (button.BackgroundImage == imageTimoriumSwordInCell) { ViewTip(10.027); }
            else if (button.BackgroundImage == imageAdritiumSwordInCell) { ViewTip(10.028); }
            //броня
            else if (button.BackgroundImage == imageStandartArmorInCell) { ViewTip(10.301); }
            else if (button.BackgroundImage == imageFabricaeArmorInCell) { ViewTip(10.031); }
            else if (button.BackgroundImage == imageAerisArmorInCell) { ViewTip(10.032); }
            else if (button.BackgroundImage == imageLinothoraxArmorInCell) { ViewTip(10.033); }
            else if (button.BackgroundImage == imageIronArmorInCell) { ViewTip(10.034); }
            else if (button.BackgroundImage == imageSteelArmorInCell) { ViewTip(10.035); }
            else if (button.BackgroundImage == imageKevlarArmorInCell) { ViewTip(10.036); }
            //Другое
            else if (button.BackgroundImage == imageFennecSkinInCell) { ViewTip(10.051); }

            this.Activate();
            this.Focus();
        }
        public void ViewTip(double Id)
        {
            for (int i = 0; i < listInventoryWithRepeats.Count; i++)
            {
                dynamic myObject = listInventoryWithRepeats[i].myObject;
                if (myObject.Id == Id)
                {
                    labelTip.Text = myObject.Description;
                    panelTip.Show();
                    labelTip.Show();
                    return;
                }
            }
            for (int i = 0; i < listInventoryNoRepeats.Count; i++)
            {
                dynamic myObject = listInventoryNoRepeats[i].myObject;
                {
                    if (myObject.Id == Id)
                    {
                        labelTip.Text = myObject.Description;
                        panelTip.Show();
                        labelTip.Show();
                        return;
                    }
                }
            }
        }
        private void button_MouseLeave(object sender, EventArgs e)
        {
            panelTip.Hide();
            labelTip.Hide();

            this.Activate();
            this.Focus();
        }
        private void FormInventory_Shown(object sender, EventArgs e)
        {
            labelMoney.Text = Convert.ToString(((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money);

            this.Activate();
            this.Focus();
        }
        private void FormInventory_VisibleChanged(object sender, EventArgs e)
        {
            UpdateLabels();

            this.Activate();
            this.Focus();
        }
        private void FormInventory_MouseUp(object sender, MouseEventArgs e)
        {
            this.Activate();
            this.Focus();
        }
        #region Перенос в Экипировку
        public void Mouse_Down(object sender, MouseEventArgs e)
        {
            this.Activate();
            this.Focus();

            Button button = (Button)sender;
            if (e.Button == MouseButtons.Left)
            {
                if (WhoCallThisForm != null && WhoCallThisForm is FormBattle)
                {
                    FormBattle formSender = (FormBattle)WhoCallThisForm;
                    if (formSender.Visible == true)
                    {
                        double Id = WhatIsItObject(button);
                        for (int i = 0; i < listInventoryNoRepeats.Count; i++)
                        {
                            if (((dynamic)listInventoryNoRepeats[i].myObject).Id == Id)
                            {
                                if (FormMap.formEquipment.AddEquipment(listInventoryNoRepeats[i]))
                                {
                                    listInventoryNoRepeats.Remove(listInventoryNoRepeats[i]);
                                    formSender.Location = new Point(510, 66);
                                    this.Hide();
                                    formSender.EndStepOfPlayer($"", true);
                                    return;
                                }
                                else
                                {
                                    return;
                                }
                            }
                        }
                        List<MyPictureBox> distinctInventoryListWithRepeats = listInventoryWithRepeats
                .GroupBy(pictureBox => ((dynamic)pictureBox.myObject).Id) // 1. Группируем по Id
                .Select(group => group.First())                             // 2. Берем первый элемент из каждой группы
                .ToList();
                        for (int i = 0; i < distinctInventoryListWithRepeats.Count; i++)
                        {
                            if (((dynamic)distinctInventoryListWithRepeats[i].myObject).Id == Id)
                            {
                                string resultText = "";
                                ClassMainCharacter.RecoverHealth(((dynamic)distinctInventoryListWithRepeats[i].myObject).restoringHealth, ref resultText);
                                listInventoryWithRepeats.Remove(distinctInventoryListWithRepeats[i]);
                                UpdateLabels();
                                formSender.Location = new Point(510, 66);
                                this.Hide();
                                formSender.EndStepOfPlayer(resultText);
                                return;
                            }
                        }
                    }
                }
                else if (WhoCallThisForm != null && WhoCallThisForm is FormTrader)
                {
                    FormTrader formSender = (FormTrader)WhoCallThisForm;
                    if (formSender.Visible == true)
                    {
                        double Id = WhatIsItObject(button);
                        for (int i = 0; i < listInventoryNoRepeats.Count; i++)
                        {
                            if (((dynamic)listInventoryNoRepeats[i].myObject).Id == Id)
                            {
                                ClassMainCharacter.AddMoney(((dynamic)listInventoryNoRepeats[i].myObject).sellPrice);
                                listInventoryNoRepeats.Remove(listInventoryNoRepeats[i]);
                                UpdateLabels();
                                return;
                            }
                        }
                        for (int i = 0; i < listInventoryWithRepeats.Count; i++)
                        {
                            if (((dynamic)listInventoryWithRepeats[i].myObject).Id == Id)
                            {
                                ClassMainCharacter.AddMoney(((dynamic)listInventoryWithRepeats[i].myObject).sellPrice);
                                listInventoryWithRepeats.Remove(listInventoryWithRepeats[i]);
                                i--;
                                UpdateLabels();
                            }
                        }
                    }
                }
                else
                {



                    double Id = WhatIsItObject(button);
                    for (int i = 0; i < listInventoryNoRepeats.Count; i++)
                    {
                        if (((dynamic)listInventoryNoRepeats[i].myObject).Id == Id)
                        {
                            if (FormMap.formEquipment.AddEquipment(listInventoryNoRepeats[i]))
                            {
                                listInventoryNoRepeats.Remove(listInventoryNoRepeats[i]);
                            }
                            else
                            {
                                return;
                            }
                        }
                    }
                    List<MyPictureBox> distinctInventoryListWithRepeats = listInventoryWithRepeats
            .GroupBy(pictureBox => ((dynamic)pictureBox.myObject).Id) // 1. Группируем по Id
            .Select(group => group.First())                             // 2. Берем первый элемент из каждой группы
            .ToList();
                    for (int i = 0; i < distinctInventoryListWithRepeats.Count; i++)
                    {
                        if (((dynamic)distinctInventoryListWithRepeats[i].myObject).Id == Id)
                        {
                            if (distinctInventoryListWithRepeats[i].myObject is ClassBiomeField)
                            {
                                if (((ClassBiomeField)distinctInventoryListWithRepeats[i].myObject).restoringHealth != 0)
                                {
                                    ClassMainCharacter.RecoverHealth(((dynamic)distinctInventoryListWithRepeats[i].myObject).restoringHealth);
                                    listInventoryWithRepeats.Remove(distinctInventoryListWithRepeats[i]);
                                }
                            }

                            UpdateLabels();
                            break;
                        }
                    }
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (WhoCallThisForm != null && WhoCallThisForm is FormTrader)
                {
                    FormTrader formSender = (FormTrader)WhoCallThisForm;
                    if (formSender.Visible == true)
                    {
                        double Id = WhatIsItObject(button);
                        for (int i = 0; i < listInventoryNoRepeats.Count; i++)
                        {
                            if (((dynamic)listInventoryNoRepeats[i].myObject).Id == Id)
                            {
                                ClassMainCharacter.AddMoney(((dynamic)listInventoryNoRepeats[i].myObject).sellPrice);
                                listInventoryNoRepeats.Remove(listInventoryNoRepeats[i]);
                                UpdateLabels();
                                return;
                            }
                        }
                        List<MyPictureBox> distinctInventoryListWithRepeats = listInventoryWithRepeats
                .GroupBy(pictureBox => ((dynamic)pictureBox.myObject).Id) // 1. Группируем по Id
                .Select(group => group.First())                             // 2. Берем первый элемент из каждой группы
                .ToList();
                        for (int i = 0; i < distinctInventoryListWithRepeats.Count; i++)
                        {
                            if (((dynamic)distinctInventoryListWithRepeats[i].myObject).Id == Id)
                            {
                                ClassMainCharacter.AddMoney(((dynamic)distinctInventoryListWithRepeats[i].myObject).sellPrice);
                                listInventoryWithRepeats.Remove(distinctInventoryListWithRepeats[i]);
                                UpdateLabels();
                                return;
                            }
                        }
                    }
                }
            }
        }
        public void UpdateLabels()
        {
            labelMoney.Text = Convert.ToString(((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money);
            labelHealth.Text = Convert.ToString(ClassMainCharacter.Health) + '/' + Convert.ToString(ClassMainCharacter.MaxHealth) + " HP";
            return;
        }
        public double WhatIsItObject(Button button)
        {
            //еда
            if (button.BackgroundImage == imageAppleInCell) { return 10.011; }
            else if (button.BackgroundImage == imageLimonInCell) { return 10.012; }
            else if (button.BackgroundImage == imageRabbitMeatInCell) { return 10.013; }
            //аксесы
            else if (button.BackgroundImage == imageRingOfFortuneInCellForInventory) { return 10.041; }
            //мечи
            else if (button.BackgroundImage == imageStandartSwordInCell) { return 10.201; }
            else if (button.BackgroundImage == imageSwampSwordInCell) { return 10.021; }
            else if (button.BackgroundImage == imageCopperSwordInCell) { return 10.022; }
            else if (button.BackgroundImage == imageIronSwordInCell) { return 10.023; }
            else if (button.BackgroundImage == imageSteelSwordInCell) { return 10.024; }
            else if (button.BackgroundImage == imageTitanSwordInCell) { return 10.025; }
            else if (button.BackgroundImage == imageIrridiumSwordInCell) { return 10.026; }
            else if (button.BackgroundImage == imageTimoriumSwordInCell) { return 10.027; }
            else if (button.BackgroundImage == imageAdritiumSwordInCell) { return 10.028; }
            //броня
            else if (button.BackgroundImage == imageStandartArmorInCell) { return 10.301; }
            else if (button.BackgroundImage == imageFabricaeArmorInCell) { return 10.031; }
            else if (button.BackgroundImage == imageAerisArmorInCell) { return 10.032; }
            else if (button.BackgroundImage == imageLinothoraxArmorInCell) { return 10.033; }
            else if (button.BackgroundImage == imageIronArmorInCell) { return 10.034; }
            else if (button.BackgroundImage == imageSteelArmorInCell) { return 10.035; }
            else if (button.BackgroundImage == imageKevlarArmorInCell) { return 10.036; }
            //другое
            else if (button.BackgroundImage == imageFennecSkinInCell) { return 10.051; }


            this.Activate();
            this.Focus();
            return 0;
        }
        #endregion
        public void ShowDialogForm(object sender)
        {
            WhoCallThisForm = sender;
            this.Location = new Point(640 + 450, 324);
            this.ShowDialog();
        }
        public void ShowForm(object sender)
        {
            WhoCallThisForm = sender;
            this.Location = new Point(640 + 450, 324);
            this.Show();
        }
        private void labelExit_Click(object sender, EventArgs e)
        {
            if (WhoCallThisForm != null && WhoCallThisForm is FormBattle)
            {
                FormBattle formSender = (FormBattle)WhoCallThisForm;
                if (formSender.Visible == true)
                {
                    formSender.Location = new Point(510, 66);
                    this.Location = new Point(640, 324);
                    this.Hide();
                }
                WhoCallThisForm = null;
            }
            else
            {
                if (FormMap.formEquipment.Visible)
                {
                    FormMap.formEquipment.Location = new Point(640, 324);
                    FormMap.formEquipment.Hide();
                }
                if (FormMap.formTrader.Visible)
                {
                    FormMap.formTrader.Location = new Point(640, 324);
                    FormMap.formTrader.Hide();
                }
                WhoCallThisForm = null;
                this.Location = new Point(640, 324);
                this.Hide();
                Program.formMap.Location = new Point(510, 66);
                Program.formMap.Show();
            }
        }
    }
}
