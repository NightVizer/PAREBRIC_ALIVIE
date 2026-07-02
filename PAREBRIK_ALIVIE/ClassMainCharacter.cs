using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PAREBRIK_ALIVIE.Items;

namespace PAREBRIK_ALIVIE
{
    public class ClassMainCharacter
    {
        public double Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public int Attack { get; set; } = 0;
        public int Defense { get; set; } = 0;
        public int Health { get; set; } = 0;
        public int MaxHealth { get; set; } = 100;
        public int Money { get; set; } = 0;
        public string Derection { get; set; } = "S";
        public int Fortune { get; set; } = 0;
        public int CritChance { get; set; } = 0;
        public double CritDamageMultiplier { get; set; } = 0.0;
        public object ArmorPictureBox { get; set; }
        public object WeaponPictureBox { get; set; }
        public object AccessoriesPictureBox { get; set; }
        public ClassMainCharacter(double Id, string Name, int Health, int MaxHealth, int Money,
            int Fortune, int CritChance, double CritDamageMultiplier, object Armor, object Weapon, int Attack, int Defense)
        {
            this.Id = Id;
            this.Name = Name;
            this.Health = Health;
            this.MaxHealth = MaxHealth;
            this.Money = Money;
            this.Fortune = Fortune;
            this.CritChance = CritChance;
            this.CritDamageMultiplier = CritDamageMultiplier;
            this.ArmorPictureBox = Armor;
            this.WeaponPictureBox = Weapon;
            this.Attack = Attack;
            this.Defense = Defense;
        }
        public int RecoverHealth(int amountOfHealthRecovered)
        {
            int oldHealth = Health;
            Health += amountOfHealthRecovered;
            if (Health > MaxHealth) { Health = MaxHealth; }
            return Health - oldHealth;
        }
        public int RecoverHealth(int amountOfHealthRecovered, ref string resultText)
        {
            int oldHealth = Health;
            Health += amountOfHealthRecovered;
            if (Health > MaxHealth) { Health = MaxHealth; }
            resultText += "\n Вы восстановили " + (Health - oldHealth) + " здоровья.";
            return Health - oldHealth;
        }
        public int TakeDamage(int amountOfDamage, bool ProtectedHero, bool DodgedHero, ref string resultText)
        {
            if (Dodge(DodgedHero, ref resultText)) { return 0; }

            int oldHealth = Health;
            dynamic _Armor;
            try
            {
                _Armor = ((dynamic)ArmorPictureBox).myObject;
            }
            catch { _Armor = null; }

            if (_Armor == null)
            {
                int damageReceived = amountOfDamage - Defense;
                if (damageReceived < 0) { damageReceived = 0; }

                damageReceived = CalculateWithProtected(damageReceived, ProtectedHero, ref resultText);
                Health -= damageReceived;
                if (Health < 0) { Health = 0; }
                return damageReceived;

            }
            else
            {
                int damageReceived = amountOfDamage - Defense - _Armor.defense;
                if (damageReceived < 0) { damageReceived = 0; }

                damageReceived = CalculateWithProtected(damageReceived, ProtectedHero, ref resultText);
                Health -= damageReceived;
                if (Health < 0) { Health = 0; }
                return damageReceived;
            }
        }
        public bool Dodge(bool DodgedHero, ref string resultText)
        {
            if (DodgedHero)
            {
                Random random = new Random();
                int probabilyty = random.Next(1, 100 + 1);
                if (probabilyty < 30 + 1)
                {
                    resultText += $"\nВы уклонились от удара противника.";
                    return true;
                }
                else
                {
                    //resultText += $"\nВы не уклонились от удара противника.";
                }
            }
            return false;
        }
        public int CalculateWithProtected(int amountOfDamage, bool ProtectedHero, ref string resultText)
        {
            if (ProtectedHero)
            {
                amountOfDamage = Convert.ToInt32(Math.Truncate((double)amountOfDamage / 100 * 50));
                resultText += $"\nВы защитились от удара противника.\n Получено урона: {amountOfDamage}";
                TryDestroyAndBreakThing(ArmorPictureBox, ref resultText);
                return amountOfDamage;
            }
            else
            {
                resultText += $"\nПолучено урона: {amountOfDamage}";
                TryDestroyAndBreakThing(ArmorPictureBox, ref resultText);
                return amountOfDamage;
            }
        }
        public void AddMoney(int amountOfMoney)
        {
            Money += amountOfMoney;
            Random random = new Random();
            if (random.Next(1, 10 + 1) == 1)
            {
                Money += Convert.ToInt32(((double)amountOfMoney / 100) * (Fortune * 10));
            }
        }
        public bool TryToRemoveMoney(int amountOfMoney)
        {
            if (Money > amountOfMoney)
            {
                Money -= amountOfMoney;
                return true;
            }
            return false;
        }
        public void AddArmor(object armor)
        {
            ArmorPictureBox = armor;
        }
        public void RemoveArmor()
        {
            ArmorPictureBox = null;
        }
        public void AddWeapon(object weapon)
        {
            WeaponPictureBox = weapon;
        }
        public void RemoveWeapon()
        {
            WeaponPictureBox = null;
        }
        public void AddAccesories(object accesories)
        {
            AccessoriesPictureBox = accesories;
            AddSpecialAtribute();
        }
        public void RemoveAccesories()
        {
            AccessoriesPictureBox = null;
            RemoveSpecialAtribute();
        }
        public void AddSpecialAtribute()
        {
            dynamic _Accesories = ((dynamic)AccessoriesPictureBox).myObject;
            try
            {
                Fortune = _Accesories.fortune;
            }
            catch
            {

            }

            try
            {
                //для других аксесов
            }
            catch { }
        }//для аксесов
        public void RemoveSpecialAtribute()
        {
            Fortune = 1;
            //другие особенности
        }
        public bool TryToLeaveTheBattle(ref string resultText)
        {
            Random random = new Random();
            int probabilyty = random.Next(1, 100 + 1);
            if (probabilyty < 50 + 1)
            {
                resultText += $"\nВы сбежали из боя боя.";
                return true;
            }
            else
            {
                resultText += $"\nВы не смогли сбежать из боя.";
                return false;
            }
        }
        #region Атака
        public int CalculateTheDamage(string typeOfAttack, double multiplierOfAttack, ref string resultText)
        {
            if (typeOfAttack == null) { return 0; }
            else if (typeOfAttack == "Лёгкий удар")
            {
                if (WeaponPictureBox == null) { return Crit(Attack, ref resultText); }
                ClassWeapon _Weapon = ((dynamic)WeaponPictureBox).myObject as ClassWeapon;
                return Crit(Convert.ToInt32(Attack + (_Weapon.GetRandomAttack())), ref resultText);
            }
            else if (typeOfAttack == "Тяжёлый удар")
            {
                if (WeaponPictureBox == null) { return Crit(Convert.ToInt32(Math.Truncate(Attack * multiplierOfAttack)), ref resultText); }
                ClassWeapon _Weapon = ((dynamic)WeaponPictureBox).myObject as ClassWeapon;
                return Crit(Convert.ToInt32(Math.Truncate(Attack + (_Weapon.GetRandomAttack()) * multiplierOfAttack)), ref resultText);
            }
            else if (typeOfAttack == "Особый удар")
            {
                if (WeaponPictureBox == null) { return Crit(Convert.ToInt32(Math.Truncate(Attack * multiplierOfAttack)), ref resultText); }
                ClassWeapon _Weapon = ((dynamic)WeaponPictureBox).myObject as ClassWeapon;
                return Crit(Convert.ToInt32(Math.Truncate(Attack + (_Weapon.GetRandomAttack()) * multiplierOfAttack)), ref resultText);
            }

            return 0;
        }
        public int CalculateTheDamage(string typeOfAttack, double multiplierOfAttack)
        {
            if (typeOfAttack == null) { return 0; }
            else if (typeOfAttack == "Лёгкий удар")
            {
                if (WeaponPictureBox == null) { return Crit(Attack); }
                ClassWeapon _Weapon = ((dynamic)WeaponPictureBox).myObject as ClassWeapon;
                return Crit(Convert.ToInt32(Attack + (_Weapon.GetRandomAttack())));
            }
            else if (typeOfAttack == "Тяжёлый удар")
            {
                if (WeaponPictureBox == null) { return Crit(Convert.ToInt32(Math.Truncate(Attack * multiplierOfAttack))); }
                ClassWeapon _Weapon = ((dynamic)WeaponPictureBox).myObject as ClassWeapon;
                return Crit(Convert.ToInt32(Math.Truncate(Attack + (_Weapon.GetRandomAttack()) * multiplierOfAttack)));
            }
            else if (typeOfAttack == "Особый удар")
            {
                if (WeaponPictureBox == null) { return Crit(Convert.ToInt32(Math.Truncate(Attack * multiplierOfAttack))); }
                ClassWeapon _Weapon = ((dynamic)WeaponPictureBox).myObject as ClassWeapon;
                return Crit(Convert.ToInt32(Math.Truncate(Attack + (_Weapon.GetRandomAttack()) * multiplierOfAttack)));
            }

            return 0;
        }
        public int Crit(int damage, ref string resultText)
        {
            Random random = new Random();
            int probabilyty = random.Next(1, 100 + 1);
            if (probabilyty <= CritChance)
            {
                damage = Convert.ToInt32(Math.Truncate(damage * CritDamageMultiplier));
                resultText += $"\nКритический удар!";
                TryDestroyAndBreakThing(WeaponPictureBox, ref resultText);
                return damage;
            }
            else
            {
                //resultText += $"";
                TryDestroyAndBreakThing(WeaponPictureBox, ref resultText);
                return damage;
            }
        }
        public int Crit(int damage)
        {
            Random random = new Random();
            int probabilyty = random.Next(1, 100 + 1);
            if (probabilyty <= CritChance)
            {
                damage = Convert.ToInt32(Math.Truncate(damage * CritDamageMultiplier));
                TryDestroyAndBreakThing(WeaponPictureBox);
                return damage;
            }
            else
            {
                TryDestroyAndBreakThing(WeaponPictureBox);
                return damage;
            }
        }
        #endregion
        public void TryDestroyAndBreakThing(object myObjectMyPictureBox, ref string resultText)
        {
            if (myObjectMyPictureBox != null) 
            {
                try
                {
                    ClassWeapon _Weapon = ((MyPictureBox)myObjectMyPictureBox).myObject as ClassWeapon;

                    if (_Weapon.TryBreakThing(ref resultText))
                    {
                        RemoveWeapon();
                        FormMap.formEquipment.RemoveEquipment("Оружие");
                    }
                }
                catch
                {

                }

                try
                {
                    ClassArmor _Armor = ((MyPictureBox)myObjectMyPictureBox).myObject as ClassArmor;

                    if (_Armor.TryBreakThing(ref resultText))
                    {
                        RemoveArmor();
                        FormMap.formEquipment.RemoveEquipment("Броня");
                    }
                }
                catch
                {

                }
            }
        }
        public void TryDestroyAndBreakThing(object myObjectMyPictureBox)
        {
            if (myObjectMyPictureBox != null)
            {
                string resultText = "";
                try
                { 
                    ClassWeapon _Weapon = ((MyPictureBox)myObjectMyPictureBox).myObject as ClassWeapon;

                    if (_Weapon.TryBreakThing(ref resultText))
                    {
                        RemoveWeapon();
                        FormMap.formEquipment.RemoveEquipment("Оружие");
                    }
                }
                catch
                {

                }

                try
                {
                    ClassArmor _Armor = ((MyPictureBox)myObjectMyPictureBox).myObject as ClassArmor;

                    if (_Armor.TryBreakThing(ref resultText))
                    {
                        RemoveArmor();
                        FormMap.formEquipment.RemoveEquipment("Броня");
                    }
                }
                catch
                {

                }
            }
        }
    }
}
