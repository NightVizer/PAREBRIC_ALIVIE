using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
    public partial class FormForge : Form
    {
        #region Много картинок
        public static Image imageCell = Image.FromFile(@"ImageRecources\Village\Forge\ForgeInterface\CellForForge.png");
        //Аксесуры
        public static Image AccessoriesInCell = Image.FromFile(@"ImageRecources\Items\Accessories\RingInCell.png");
        public static Image imageRingOfFrotuneInCell = Image.FromFile(@"ImageRecources\Items\Accessories\RingOfFortune\RingOfFrotuneInCellForForge.png");
        //Броня
        public static Image ArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\ArmorInCell.png");
        public static Image imageFabricaeArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\FabricaeArmor\FabricaeArmorInCellForForge.png");
        public static Image imageAerisArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\AerisArmor\AerisArmorInCellForForge.png");
        public static Image imageLinothoraxArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\LinothoraxArmor\LinothoraxArmorInCellForForge.png");
        public static Image imageIronArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\IronArmor\IronArmorInCellForForge.png");
        public static Image imageSteelArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\SteelArmor\SteelArmorInCellForForge.png");
        public static Image imageKevlarArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\KevlarArmor\KevlarArmorInCellForForge.png");
        //Оружие
        public static Image SwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\SwordInCell.png");
        public static Image imageSwampSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\SwampSword\SwampSwordInCellForForge.png");
        public static Image imageCopperSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\CopperSword\CopperSwordInCellForForge.png");
        public static Image imageIronSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\IronSword\IronSwordInCellForForge.png");
        public static Image imageSteelSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\SteelSword\SteelSwordInCellForForge.png");
        public static Image imageTitanSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\TitanSword\TitanSwordInCellForForge.png");
        public static Image imageIrridiumSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\IrridiumSword\IrridiumSwordInCellForForge.png");
        public static Image imageTimoriumSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\TimoriumSword\TimoriumSwordInCellForForge.png");
        public static Image imageAdritiumSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\AdritiumSword\AdritiumSwordInCellForForge.png");
        #endregion
        public static List<Button> listButtonsTypes = new List<Button>();
        public static List<Button> listButtonsSell = new List<Button>();
        public static FormAcceptBuy formAcceptBuy = new FormAcceptBuy();
        public static List<MyPictureBox> listWeapon = new List<MyPictureBox>();
        public static List<MyPictureBox> listAccessories = new List<MyPictureBox>();
        public static List<MyPictureBox> listArmor = new List<MyPictureBox>();
        public FormForge()
        {
            InitializeComponent();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            #region Описание кнопок и события
            buttonWeapon.BackgroundImageLayout = ImageLayout.Stretch;

            buttonWeapon.BackColor = Color.Transparent;

            buttonWeapon.BackgroundImage = SwordInCell;
            buttonArmor.BackgroundImage = ArmorInCell;
            buttonAccessories.BackgroundImage = AccessoriesInCell;

            buttonWeapon.MouseClick += button_MouseClickView;
            buttonArmor.MouseClick += button_MouseClickView;
            buttonAccessories.MouseClick += button_MouseClickView;

            buttonWeapon.MouseClick += buttonWeapon_MouseClick;
            buttonArmor.MouseClick += buttonArmor_MouseClick;
            buttonAccessories.MouseClick += buttonAccessories_MouseClick;

            listButtonsTypes.Add(buttonWeapon);
            listButtonsTypes.Add(buttonArmor);
            listButtonsTypes.Add(buttonAccessories);

            listButtonsSell.Add(buttonSell1);
            listButtonsSell.Add(buttonSell2);
            listButtonsSell.Add(buttonSell3);
            listButtonsSell.Add(buttonSell4);
            listButtonsSell.Add(buttonSell5);
            listButtonsSell.Add(buttonSell6);
            listButtonsSell.Add(buttonSell7);
            listButtonsSell.Add(buttonSell8);

            buttonSell1.MouseClick += buttonSell_MouseClickBue;
            buttonSell2.MouseClick += buttonSell_MouseClickBue;
            buttonSell3.MouseClick += buttonSell_MouseClickBue;
            buttonSell4.MouseClick += buttonSell_MouseClickBue;
            buttonSell5.MouseClick += buttonSell_MouseClickBue;
            buttonSell6.MouseClick += buttonSell_MouseClickBue;
            buttonSell7.MouseClick += buttonSell_MouseClickBue;
            buttonSell8.MouseClick += buttonSell_MouseClickBue;

            buttonSell1.MouseHover += button_MouseHover;
            buttonSell2.MouseHover += button_MouseHover;
            buttonSell3.MouseHover += button_MouseHover;
            buttonSell4.MouseHover += button_MouseHover;
            buttonSell5.MouseHover += button_MouseHover;
            buttonSell6.MouseHover += button_MouseHover;
            buttonSell7.MouseHover += button_MouseHover;
            buttonSell8.MouseHover += button_MouseHover;

            buttonSell1.MouseLeave += buttonSell_MouseLeave;
            buttonSell2.MouseLeave += buttonSell_MouseLeave;
            buttonSell3.MouseLeave += buttonSell_MouseLeave;
            buttonSell4.MouseLeave += buttonSell_MouseLeave;
            buttonSell5.MouseLeave += buttonSell_MouseLeave;
            buttonSell6.MouseLeave += buttonSell_MouseLeave;
            buttonSell7.MouseLeave += buttonSell_MouseLeave;
            buttonSell8.MouseLeave += buttonSell_MouseLeave;
            #endregion

            formAcceptBuy.VisibleChanged += FormAcceptBuy_VisibleChanged;

            #region Создание обьектов, мечей, аксессуаров, брони
            int numberOfPicture = 0;
            //Аксессуры
            for ( int i = 0; i<0+1; i++)
            {
                if ( i == 0 ) { numberOfPicture = 10041; }
                else { numberOfPicture += 1; }
                double numberOfPicturesDouble = Convert.ToDouble(numberOfPicture) / 1000;
                bool interactionable = false;
                bool penetratable = false;
                bool questSpawnable = false;
                bool heroHideable = false;
                Features(numberOfPicturesDouble, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable);
                MyPictureBox myPictureBox = new MyPictureBox(interactionable, penetratable,
                    questSpawnable, heroHideable, CreateObject(numberOfPicturesDouble));
                listAccessories.Add(myPictureBox);
            }
            //Оружие
            for (int i = 0; i < 7+1; i++)
            {
                if (i == 0) { numberOfPicture = 10021; }
                else { numberOfPicture += 1; }
                double numberOfPicturesDouble = Convert.ToDouble(numberOfPicture) / 1000;
                bool interactionable = false;
                bool penetratable = false;
                bool questSpawnable = false;
                bool heroHideable = false;
                Features(numberOfPicturesDouble, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable);
                MyPictureBox myPictureBox = new MyPictureBox(interactionable, penetratable,
                    questSpawnable, heroHideable, CreateObject(numberOfPicturesDouble));
                listWeapon.Add(myPictureBox);
            }
            //Броня
            for (int i = 0; i < 5 + 1; i++)
            {
                if (i == 0) { numberOfPicture = 10031; }
                else { numberOfPicture += 1; }
                double numberOfPicturesDouble = Convert.ToDouble(numberOfPicture) / 1000;
                bool interactionable = false;
                bool penetratable = false;
                bool questSpawnable = false;
                bool heroHideable = false;
                Features(numberOfPicturesDouble, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable);
                MyPictureBox myPictureBox = new MyPictureBox(interactionable, penetratable,
                    questSpawnable, heroHideable, CreateObject(numberOfPicturesDouble));
                listArmor.Add(myPictureBox);
            }
            #endregion
        }
        #region Создание обьектов и данные для MyPictureBox
        public void Features(double numberOfPicture, ref bool interactionable, ref bool penetratable, ref bool questSpawnable,
    ref bool heroHideable)
        {

            if (true)
            {
                interactionable = false;
                penetratable = false;
                questSpawnable = false;
                heroHideable = false;
            }

        }
        public object CreateObject(double numberOfPicture)
        {
            #region Мечи
            if (Math.Truncate(numberOfPicture * 100) / 100 == 10.02)
            {
                if (numberOfPicture == 10.021)
                {
                    ClassWeapon classWeapon = new ClassWeapon(numberOfPicture, 1, 1, 10, 3
                        , "Болотный меч. Состоит из бурого железняка, отлагающегося в болотах. Он легкий и не обладает особой прочностью и силой."
                        , false);
                    return classWeapon;
                }
                else if (numberOfPicture == 10.022)
                {
                    ClassWeapon classWeapon = new ClassWeapon(numberOfPicture, 2, 2, 40, 10
                        , "Медный меч. Состоит из бронзового сплава. Не очень прочный и не очень сильный."
                        , false);
                    return classWeapon;
                }
                else if (numberOfPicture == 10.023)
                {
                    ClassWeapon classWeapon = new ClassWeapon(numberOfPicture, 2, 4, 100, 30
                        , "Железный меч. Достаточно прочный, ведь целиком состоит из железа, но особой силой не обладает."
                        , false);
                    return classWeapon;
                }
                else if (numberOfPicture == 10.024)
                {
                    ClassWeapon classWeapon = new ClassWeapon(numberOfPicture, 4, 5, 250, 80
                        , "Стальной меч. Прочный и сильный. Сделан из стали. Хорошо подходит для охоты и боёв."
                        , false);
                    return classWeapon;
                }
                else if (numberOfPicture == 10.025)
                {
                    ClassWeapon classWeapon = new ClassWeapon(numberOfPicture, 5, 7, 500, 150
                        , "Титановый меч. Очень прочный меч, так как состоит из титанового сплава. Очень эффективен при долгосрочном использовании."
                        , false);
                    return classWeapon;
                }
                else if (numberOfPicture == 10.026)
                {
                    ClassWeapon classWeapon = new ClassWeapon(numberOfPicture, 8, 10, 1000, 400
                        , "Ирридиевый меч. Невероятно прочный и сильный меч. Долго служит и помогает в боях любого уровня. Однако, дорогой..."
                        , false);
                    return classWeapon;
                }
                else if (numberOfPicture == 10.027)
                {
                    ClassWeapon classWeapon = new ClassWeapon(numberOfPicture, 10, 15, 2000, 700
                        , "Тимориевый меч. Один из самых прочных мечей. Состоит из Тимория, металла, пропитанного эссенцией ужаса. Посеет страх в любого врага."
                        , false);
                    return classWeapon;
                }
                else if (numberOfPicture == 10.028)
                {
                    ClassWeapon classWeapon = new ClassWeapon(numberOfPicture, 15, 20, 5000, 1500
                        , "Адритиевый меч. Самый сильный, прочный, дорогой меч из всех. Адритий - металл, который невероятно сложно добыть. Ничто не сравнится с его сокрушительной силой."
                        , false);
                    return classWeapon;
                }
            }
            #endregion
            #region Броня
            else if (Math.Truncate(numberOfPicture * 100) / 100 == 10.03)
            {
                if (numberOfPicture == 10.031)
                {
                    ClassArmor classArmor = new ClassArmor(numberOfPicture, 2, 3, 35, 10,
                        "Тканевая броня. Не обладает особой прочностью, но может защитить от несерьезных повреждений."
                        , false);
                    return classArmor;
                }
                else if (numberOfPicture == 10.032)
                {
                    ClassArmor classArmor = new ClassArmor(numberOfPicture, 4, 5, 70, 25,
                        "Латунная броня. Не очень прочная. Быстро изнашивается, но из преимуществ - низкая цена."
                        , false);
                    return classArmor;
                }
                else if (numberOfPicture == 10.033)
                {
                    ClassArmor classArmor = new ClassArmor(numberOfPicture, 6, 4, 125, 40,
                        "Линоторакс. Хорошо защищает от легких и средних повреждений, однако быстро изнашивается."
                        , false);
                    return classArmor;
                }
                else if (numberOfPicture == 10.034)
                {
                    ClassArmor classArmor = new ClassArmor(numberOfPicture, 8, 8, 260, 80,
                        "Железная броня. Прочная броня, хорошо защищает от средних повреждений."
                        , false);
                    return classArmor;
                }
                else if (numberOfPicture == 10.035)
                {
                    ClassArmor classArmor = new ClassArmor(numberOfPicture, 12, 10, 600, 200,
                        "Стальная броня. Очень прочная броня, которая точно защитит от любых внешних воздействий."
                        , false);
                    return classArmor;
                }
                else if (numberOfPicture == 10.036)
                {
                    ClassArmor classArmor = new ClassArmor(numberOfPicture, 18, 15, 1500, 500,
                        "Кевларовая броня. Невероятно прочна. С ней любой враг ни по чем!"
                        , false);
                    return classArmor;
                }
            }
            #endregion
            #region Аксессуры
            else if (Math.Truncate(numberOfPicture * 100) / 100 == 10.04)
            {
                if (numberOfPicture == 10.041)
                {
                    ClassAccessories classAccessories = new ClassAccessories(numberOfPicture, 2, 500, 200,
                        "Кольцо удачи. Позволяет сильно увеличить количество добываемых предметов."
                        , false);
                    return classAccessories;
                }
            }
            #endregion
            return null;
        }
        public Image GetImage(double numberOfPicture)
        {
            //Мечи
            if (numberOfPicture == 10.021) {return imageSwampSwordInCell;}
            else if (numberOfPicture == 10.022) {return imageCopperSwordInCell;}
            else if(numberOfPicture == 10.023) {return imageIronSwordInCell;}
            else if (numberOfPicture == 10.024) {return imageSteelSwordInCell;}
            else if (numberOfPicture == 10.025) {return imageTitanSwordInCell;}
            else if (numberOfPicture == 10.026) {return imageIrridiumSwordInCell;}
            else if (numberOfPicture == 10.027) {return imageTimoriumSwordInCell;}
            else if (numberOfPicture == 10.028) {return imageAdritiumSwordInCell;}
            //Броня
            else if (numberOfPicture == 10.031) { return imageFabricaeArmorInCell; }
            else if (numberOfPicture == 10.032) { return imageAerisArmorInCell; }
            else if (numberOfPicture == 10.033) { return imageLinothoraxArmorInCell; }
            else if (numberOfPicture == 10.034) { return imageIronArmorInCell; }
            else if (numberOfPicture == 10.035) { return imageSteelArmorInCell; }
            else if (numberOfPicture == 10.036) { return imageKevlarArmorInCell; }
            //Аксесуры
            else if (numberOfPicture == 10.041) { return imageRingOfFrotuneInCell; }


            return Image.FromFile(@"ImageRecources\Error.png");
        }
        #endregion
        private void button_MouseClickView(object sender, EventArgs e)
        {
            Button button = sender as Button;
            for (int i = 0; i < listButtonsTypes.Count; i++)
            {
                listButtonsTypes[i].Hide();
            }
            for (int i = 0; i < listButtonsSell.Count; i++)
            {
                AddPicturesToTheSellButtons(button);
                listButtonsSell[i].Show();
            }
            labelExit.Text = "[Назад]";
        }
        public void AddPicturesToTheSellButtons(Button button)
        {
            int numberOfPicture = 0;
            if (button.BackgroundImage == AccessoriesInCell)
            {
                for (int i = 0; i < listAccessories.Count; i++)
                {
                    if (i == 0) { numberOfPicture = 10041; }
                    else { numberOfPicture += 1; }
                    double numberOfPicturesDouble = Convert.ToDouble(numberOfPicture) / 1000;
                    listButtonsSell[i].BackgroundImage = GetImage(numberOfPicturesDouble);
                }
                return;
            }
            if (button.BackgroundImage == SwordInCell)
            {
                for (int i = 0; i < listWeapon.Count; i++)
                {
                    if (i == 0) { numberOfPicture = 10021; }
                    else { numberOfPicture += 1; }
                    double numberOfPicturesDouble = Convert.ToDouble(numberOfPicture) / 1000;
                    listButtonsSell[Convert.ToInt32(i)].BackgroundImage = GetImage(numberOfPicturesDouble);
                }
                return;
            }
            if (button.BackgroundImage == ArmorInCell)
            {
                for (int i = 0; i < listArmor.Count; i++)
                {
                    if (i == 0) { numberOfPicture = 10031; }
                    else { numberOfPicture += 1; }
                    double numberOfPicturesDouble = Convert.ToDouble(numberOfPicture) / 1000;
                    listButtonsSell[Convert.ToInt32(i)].BackgroundImage = GetImage(numberOfPicturesDouble);
                }
                return;
            }
        }

        private void buttonWeapon_MouseClick(object sender, EventArgs e)
        {
        }
        private void buttonArmor_MouseClick(object sender, EventArgs e)
        {
        }
        private void buttonAccessories_MouseClick(object sender, EventArgs e)
        {
        }
        private void buttonSell_MouseClickBue(object sender, EventArgs e)
        {
            Button button = sender as Button;

            FormAcceptBuy.ChangeActiveButton(button);
            formAcceptBuy.ShowDialog();
        }
        private void FormAcceptBuy_VisibleChanged(object sender, EventArgs e)
        {
            FormAcceptBuy formAcceptBuy = sender as FormAcceptBuy;

            
            if (FormAcceptBuy.accept && !formAcceptBuy.Visible) 
            {
                #region Аксессуары
                if (FormAcceptBuy.button.BackgroundImage == imageRingOfFrotuneInCell)
                {
                    ViewTipAndAddToInventory(10.041);
                }
                #endregion
                #region Мечи
                else if (FormAcceptBuy.button.BackgroundImage == imageSwampSwordInCell)
                {
                    ViewTipAndAddToInventory(10.021);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageCopperSwordInCell)
                {
                    ViewTipAndAddToInventory(10.022);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageIronSwordInCell)
                {
                    ViewTipAndAddToInventory(10.023);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageSteelSwordInCell)
                {
                    ViewTipAndAddToInventory(10.024);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageTitanSwordInCell)
                {
                    ViewTipAndAddToInventory(10.025);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageIrridiumSwordInCell)
                {
                    ViewTipAndAddToInventory(10.026);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageTimoriumSwordInCell)
                {
                    ViewTipAndAddToInventory(10.027);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageAdritiumSwordInCell)
                {
                    ViewTipAndAddToInventory(10.028);
                }
                #endregion
                #region Броня
                else if (FormAcceptBuy.button.BackgroundImage == imageFabricaeArmorInCell)
                {
                    ViewTipAndAddToInventory(10.031);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageAerisArmorInCell)
                {
                    ViewTipAndAddToInventory(10.032);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageLinothoraxArmorInCell)
                {
                    ViewTipAndAddToInventory(10.033);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageIronArmorInCell)
                {
                    ViewTipAndAddToInventory(10.034);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageSteelArmorInCell)
                {
                    ViewTipAndAddToInventory(10.035);
                }
                else if (FormAcceptBuy.button.BackgroundImage == imageKevlarArmorInCell)
                {
                    ViewTipAndAddToInventory(10.036);
                }
                #endregion
            }//покупка
            labelMoney.Text = Convert.ToString(((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money);

        }
        public void ViewTipAndAddToInventory(double Id)
        {
            for (int i = 0; i < listAccessories.Count; i++)
            {
                dynamic myObject = listAccessories[i].myObject;
                if (myObject.Id == Id)
                {
                    double numberOfPicturesDouble = myObject.Id;
                    bool interactionable = false;
                    bool penetratable = false;
                    bool questSpawnable = false;
                    bool heroHideable = false;
                    Features(numberOfPicturesDouble, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable);
                    MyPictureBox myPictureBox = new MyPictureBox(interactionable, penetratable,
                        questSpawnable, heroHideable, CreateObject(numberOfPicturesDouble));

                    if (((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money> myObject.buyPrice)
                    {
                        if (FormMap.formInventory.AddItemToList(myPictureBox))
                        {
                            ((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money -= myObject.buyPrice;
                        }
                    }
                    return;
                }
            }
            for (int i = 0; i < listWeapon.Count; i++)
            {
                dynamic myObject = listWeapon[i].myObject;
                if (myObject.Id == Id)
                {
                    double numberOfPicturesDouble = myObject.Id;
                    bool interactionable = false;
                    bool penetratable = false;
                    bool questSpawnable = false;
                    bool heroHideable = false;
                    Features(numberOfPicturesDouble, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable);
                    MyPictureBox myPictureBox = new MyPictureBox(interactionable, penetratable,
                        questSpawnable, heroHideable, CreateObject(numberOfPicturesDouble));

                    if (((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money > myObject.buyPrice)
                    {
                        if (FormMap.formInventory.AddItemToList(myPictureBox))
                        {
                            ((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money -= myObject.buyPrice;
                        }
                    }
                    return;
                }
            }
            for (int i = 0; i < listArmor.Count; i++)
            {
                dynamic myObject = listArmor[i].myObject;
                if (myObject.Id == Id)
                {
                    if (((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money > myObject.buyPrice)
                    {
                        double numberOfPicturesDouble = myObject.Id;
                        bool interactionable = false;
                        bool penetratable = false;
                        bool questSpawnable = false;
                        bool heroHideable = false;
                        Features(numberOfPicturesDouble, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable);
                        MyPictureBox myPictureBox = new MyPictureBox(interactionable, penetratable,
                            questSpawnable, heroHideable, CreateObject(numberOfPicturesDouble));

                        if (FormMap.formInventory.AddItemToList(myPictureBox))
                        {
                            ((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money -= myObject.buyPrice;
                        }
                    }
                    return;
                }
            }
        }
        public string ViewTipAndReturnDescription(double Id)
        {
            for (int i = 0; i < listAccessories.Count; i++)
            {
                dynamic myObject = listAccessories[i].myObject;
                if (myObject.Id == Id)
                {
                    return myObject.Description;
                }
            }
            for (int i = 0; i < listWeapon.Count; i++)
            {
                dynamic myObject = listWeapon[i].myObject;
                if (myObject.Id == Id)
                {
                    return myObject.Description;
                }
            }
            for (int i = 0; i < listArmor.Count; i++)
            {
                dynamic myObject = listArmor[i].myObject;
                if (myObject.Id == Id)
                {
                    return myObject.Description;
                }
            }
            return "Error ViewTipAndReturnDescription";
        }
        private void button_MouseHover(object sender, EventArgs e)
        {
            Button button = sender as Button;

            //аксесcуары
            if (button.BackgroundImage == imageRingOfFrotuneInCell) { labelTip.Text = ViewTipAndReturnDescription(10.041); }
            //мечи
            else if (button.BackgroundImage == imageSwampSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.021); }
            else if (button.BackgroundImage == imageCopperSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.022); }
            else if (button.BackgroundImage == imageIronSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.023); }
            else if (button.BackgroundImage == imageSteelSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.024); }
            else if (button.BackgroundImage == imageTitanSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.025); }
            else if (button.BackgroundImage == imageIrridiumSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.026); }
            else if (button.BackgroundImage == imageTimoriumSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.027); }
            else if (button.BackgroundImage == imageAdritiumSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.028); }
            //броня
            else if (button.BackgroundImage == imageFabricaeArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.031); }
            else if (button.BackgroundImage == imageAerisArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.032); }
            else if (button.BackgroundImage == imageLinothoraxArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.033); }
            else if (button.BackgroundImage == imageIronArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.034); }
            else if (button.BackgroundImage == imageSteelArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.035); }
            else if (button.BackgroundImage == imageKevlarArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.036); }

            panelTip.Show();
            labelTip.Show();
        }
        private void buttonSell_MouseLeave(object sender, EventArgs e)
        {
            panelTip.Hide();
            labelTip.Hide();
            labelTip.Text = "";
        }
        private void labelExit_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Label label = sender as System.Windows.Forms.Label;
            if (label.Text == "[Назад]")
            {
                for (int i = 0; i < listButtonsTypes.Count; i++)
                {
                    listButtonsTypes[i].Show();
                }
                for (int i = 0; i < listButtonsSell.Count; i++)
                {
                    listButtonsSell[i].BackgroundImage = imageCell;
                    listButtonsSell[i].Hide();
                }
                labelExit.Text = "[Выход]";
            }
            else
            {
                Program.formMap.Show();
                this.Hide();
            }

        }

        private void FormForge_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Escape)
            //{
            //    Program.form1.Show();
            //    this.Hide();
            //}
        }

        private void FormForge_Shown(object sender, EventArgs e)
        {
            labelMoney.Text = Convert.ToString(((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money);
        }

        private void FormForge_VisibleChanged(object sender, EventArgs e)
        {
            labelMoney.Text = Convert.ToString(((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).Money);
        }
    }
}
