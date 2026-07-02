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
    public partial class FormEquipment : Form
    {
        #region Много картинок
        public static Image imageCell = Image.FromFile(@"ImageRecources\Village\Forge\ForgeInterface\CellForForge.png");
        //Аксесуры
        public static Image imageEmptyAccessoriesInCell = Image.FromFile(@"ImageRecources\Equipment\EmptyRingInCell.png");
        public static Image imageAccessoriesInCell = Image.FromFile(@"ImageRecources\Items\Accessories\RingInCell.png");
        public static Image imageRingOfFrotuneInCell = Image.FromFile(@"ImageRecources\Items\Accessories\RingOfFortune\RingOfFrotuneInCellForForge.png");
        //Броня
        public static Image imageEmptyArmorInCell = Image.FromFile(@"ImageRecources\Equipment\EmptyArmorInCell.png");
        public static Image imageStandartArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\StandartArmor\StandartArmorInCellForForge.png");
        public static Image imageFabricaeArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\FabricaeArmor\FabricaeArmorInCellForForge.png");
        public static Image imageAerisArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\AerisArmor\AerisArmorInCellForForge.png");
        public static Image imageLinothoraxArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\LinothoraxArmor\LinothoraxArmorInCellForForge.png");
        public static Image imageIronArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\IronArmor\IronArmorInCellForForge.png");
        public static Image imageSteelArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\SteelArmor\SteelArmorInCellForForge.png");
        public static Image imageKevlarArmorInCell = Image.FromFile(@"ImageRecources\Items\Armor\KevlarArmor\KevlarArmorInCellForForge.png");
        //Оружие
        public static Image imageEmptySwordInCell = Image.FromFile(@"ImageRecources\Equipment\EmptySwordInCell.png");
        public static Image imageStandartSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\StandartSword\StandartSwordInCellForForge.png");
        public static Image imageSwampSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\SwampSword\SwampSwordInCellForForge.png");
        public static Image imageCopperSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\CopperSword\CopperSwordInCellForForge.png");
        public static Image imageIronSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\IronSword\IronSwordInCellForForge.png");
        public static Image imageSteelSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\SteelSword\SteelSwordInCellForForge.png");
        public static Image imageTitanSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\TitanSword\TitanSwordInCellForForge.png");
        public static Image imageIrridiumSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\IrridiumSword\IrridiumSwordInCellForForge.png");
        public static Image imageTimoriumSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\TimoriumSword\TimoriumSwordInCellForForge.png");
        public static Image imageAdritiumSwordInCell = Image.FromFile(@"ImageRecources\Items\Weapon\AdritiumSword\AdritiumSwordInCellForForge.png");
        #endregion
        public object ArmorPictureBox { get; set; }
        public object WeaponPictureBox { get; set; }
        public object AccessoriesPictureBox { get; set; }

        public FormEquipment()
        {
            InitializeComponent();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            buttonArmor.MouseHover += button_MouseHover;
            buttonWeapon.MouseHover += button_MouseHover;
            buttonAccessories.MouseHover += button_MouseHover;

            buttonArmor.MouseLeave += button_MouseLeave;
            buttonWeapon.MouseLeave += button_MouseLeave;
            buttonAccessories.MouseLeave += button_MouseLeave;
        }

        private void FormEquipment_Load(object sender, EventArgs e)
        {
            GetEquipmentFromMainCharacter();
            SetButtonsBackground();

            this.Activate();
            this.Focus();
        }
        public void GetEquipmentFromMainCharacter()
        {
            try
            {
                ArmorPictureBox = ((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).ArmorPictureBox;
            }
            catch { }

            try
            {
                WeaponPictureBox = ((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).WeaponPictureBox;
            }
            catch { }

            try
            {
                AccessoriesPictureBox = ((dynamic)Program.formMap.ClassMainCharacterPictureBox.myObject).AccessoriesPictureBox;
            }
            catch { }
        }
        public void SetButtonsBackground()
        {
            if (ArmorPictureBox != null)
            {
                dynamic _myObject = ((dynamic)ArmorPictureBox).myObject;
                buttonArmor.BackgroundImage = GetImage(_myObject.Id);
                buttonArmor.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                buttonArmor.BackgroundImage = GetImage(10.003);
            }
            if (WeaponPictureBox != null)
            {
                dynamic _myObject = ((dynamic)WeaponPictureBox).myObject;
                buttonWeapon.BackgroundImage = GetImage(_myObject.Id);
                buttonWeapon.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                buttonWeapon.BackgroundImage = GetImage(10.002);
            }
            if (AccessoriesPictureBox != null)
            {
                dynamic _myObject = ((dynamic)AccessoriesPictureBox).myObject;
                buttonAccessories.BackgroundImage = GetImage(_myObject.Id);
                buttonAccessories.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                buttonAccessories.BackgroundImage = GetImage(10.004);
            }
        }
        public Image GetImage(double numberOfPicture)
        {
            //Мечи
            if (numberOfPicture == 10.002) { return imageEmptySwordInCell; }
            if (numberOfPicture == 10.201) { return imageStandartSwordInCell; }
            if (numberOfPicture == 10.021) { return imageSwampSwordInCell; }
            else if (numberOfPicture == 10.022) { return imageCopperSwordInCell; }
            else if (numberOfPicture == 10.023) { return imageIronSwordInCell; }
            else if (numberOfPicture == 10.024) { return imageSteelSwordInCell; }
            else if (numberOfPicture == 10.025) { return imageTitanSwordInCell; }
            else if (numberOfPicture == 10.026) { return imageIrridiumSwordInCell; }
            else if (numberOfPicture == 10.027) { return imageTimoriumSwordInCell; }
            else if (numberOfPicture == 10.028) { return imageAdritiumSwordInCell; }
            //Броня
            if (numberOfPicture == 10.003) { return imageEmptyArmorInCell; }
            else if (numberOfPicture == 10.301) { return imageStandartArmorInCell; }
            else if (numberOfPicture == 10.031) { return imageFabricaeArmorInCell; }
            else if (numberOfPicture == 10.032) { return imageAerisArmorInCell; }
            else if (numberOfPicture == 10.033) { return imageLinothoraxArmorInCell; }
            else if (numberOfPicture == 10.034) { return imageIronArmorInCell; }
            else if (numberOfPicture == 10.035) { return imageSteelArmorInCell; }
            else if (numberOfPicture == 10.036) { return imageKevlarArmorInCell; }
            //Аксесуры
            if (numberOfPicture == 10.004) { return imageEmptyAccessoriesInCell; }
            else if (numberOfPicture == 10.041) { return imageRingOfFrotuneInCell; }


            return Image.FromFile(@"ImageRecources\Error.png");
        }
        private void button_MouseHover(object sender, EventArgs e)
        {
            Button button = sender as Button;

            //аксесcуары
            if (button.BackgroundImage == imageRingOfFrotuneInCell) { labelTip.Text = ViewTipAndReturnDescription(10.041); }
            //мечи
            else if (button.BackgroundImage == imageStandartSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.201); }
            else if (button.BackgroundImage == imageSwampSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.021); }
            else if (button.BackgroundImage == imageCopperSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.022); }
            else if (button.BackgroundImage == imageIronSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.023); }
            else if (button.BackgroundImage == imageSteelSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.024); }
            else if (button.BackgroundImage == imageTitanSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.025); }
            else if (button.BackgroundImage == imageIrridiumSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.026); }
            else if (button.BackgroundImage == imageTimoriumSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.027); }
            else if (button.BackgroundImage == imageAdritiumSwordInCell) { labelTip.Text = ViewTipAndReturnDescription(10.028); }
            //броня
            else if (button.BackgroundImage == imageStandartArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.301); }
            else if (button.BackgroundImage == imageFabricaeArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.031); }
            else if (button.BackgroundImage == imageAerisArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.032); }
            else if (button.BackgroundImage == imageLinothoraxArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.033); }
            else if (button.BackgroundImage == imageIronArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.034); }
            else if (button.BackgroundImage == imageSteelArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.035); }
            else if (button.BackgroundImage == imageKevlarArmorInCell) { labelTip.Text = ViewTipAndReturnDescription(10.036); }

            panelTip.Show();
            labelTip.Show();

            this.Activate();
            this.Focus();
        }
        private void button_MouseLeave(object sender, EventArgs e)
        {
            labelTip.Text = "";
            panelTip.Hide();
            labelTip.Hide();

            this.Activate();
            this.Focus();
        }
        public string ViewTipAndReturnDescription(double Id)
        {
            try
            {
                if (((dynamic)WeaponPictureBox).myObject.Id == Id)
                {
                    return ((dynamic)WeaponPictureBox).myObject.Description;
                }
            }
            catch { }

            try
            {
                if (((dynamic)ArmorPictureBox).myObject.Id == Id)
                {
                    return ((dynamic)ArmorPictureBox).myObject.Description;
                }
            }
            catch { }


            try
            {
                if (((dynamic)AccessoriesPictureBox).myObject.Id == Id)
                {
                    return ((dynamic)AccessoriesPictureBox).myObject.Description;
                }
            }
            catch { }

            return "";
        }
        private void buttonArmor_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (FormMap.formInventory.WithSpaceOrFull() && ArmorPictureBox != null)
            {
                FormMap.formInventory.AddItemToList((MyPictureBox)ArmorPictureBox);

                button.BackgroundImage = imageEmptyArmorInCell;
                ArmorPictureBox = null;
            }
            this.Activate();
            this.Focus();
        }
        private void buttonWeapon_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (FormMap.formInventory.WithSpaceOrFull() && WeaponPictureBox != null)
            {
                FormMap.formInventory.AddItemToList((MyPictureBox)WeaponPictureBox);

                button.BackgroundImage = imageEmptySwordInCell;
                WeaponPictureBox = null;
            }
            this.Activate();
            this.Focus();
        }
        private void buttonAccessories_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (FormMap.formInventory.WithSpaceOrFull() && AccessoriesPictureBox != null)
            {
                FormMap.formInventory.AddItemToList((MyPictureBox)AccessoriesPictureBox);

                button.BackgroundImage = imageEmptyAccessoriesInCell;
                AccessoriesPictureBox = null;
            }
            this.Activate();
            this.Focus();
        }
        private void FormEquipment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Q || e.KeyCode == Keys.Escape)
            {
                Program.formMap.Location = new Point(510, 66);
                FormMap.formInventory.Hide();
                this.Hide();
                Program.formMap.Show();
            }

            this.Activate();
            this.Focus();
        }
        #region Получаем обьект
        public bool AddEquipment(MyPictureBox equipmentPictureBox)
        {
            if (equipmentPictureBox.myObject is ClassArmor)
            {
                if (ArmorPictureBox != null) { return false; }
                ArmorPictureBox = equipmentPictureBox;
                SetButtonsBackground();
                Program.formMap.ClassMainCharacterPictureBox.myObject.AddArmor(ArmorPictureBox);
                return true;
            }
            else if (equipmentPictureBox.myObject is ClassWeapon)
            {
                if (WeaponPictureBox != null) { return false; }
                WeaponPictureBox = equipmentPictureBox;
                SetButtonsBackground();
                Program.formMap.ClassMainCharacterPictureBox.myObject.AddWeapon(WeaponPictureBox);
                return true;
            }
            else if (equipmentPictureBox.myObject is ClassAccessories)
            {
                if (AccessoriesPictureBox != null) { return false; }
                AccessoriesPictureBox = equipmentPictureBox;
                SetButtonsBackground();
                Program.formMap.ClassMainCharacterPictureBox.myObject.AddAccesories(AccessoriesPictureBox);
                return true;
            }

            return false;
        }
        #endregion

        private void labelExit_Click(object sender, EventArgs e)
        {
            FormMap.formInventory.Location = new Point(640, 324);
            FormMap.formInventory.Hide();
            this.Location = new Point(640, 324);
            this.Hide();
            Program.formMap.Location = new Point(510, 66);
            Program.formMap.Show();
        }
        public void RemoveEquipment(string text)
        {
            if (text == "Оружие")
            {
                WeaponPictureBox = null;
                SetButtonsBackground();
            }
            if (text == "Броня")
            {
                ArmorPictureBox = null;
                SetButtonsBackground();
            }
            if (text == "Аксессуар")
            {
                Program.formMap.ClassMainCharacterPictureBox.myObject.RemoveAccesories();
                AccessoriesPictureBox = null;
                SetButtonsBackground();
            }
        }
    }
}
