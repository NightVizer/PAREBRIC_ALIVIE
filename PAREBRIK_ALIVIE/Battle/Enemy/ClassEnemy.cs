using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Battle.Enemy
{
    public class ClassEnemy
    {
        public double Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public string Description { get; set; }= "";
        public int Level { get; set; } = 0;
        public int Health { get; set; } = 0;
        public int MaxHealth { get; set; } = 0;
        public int Defense { get; set; } = 0;
        public int Attack { get; set; } = 0;
        public int Money { get; set; } = 0;
        public int CritChance { get; set; } = 0;
        public double CritDamageMultiplier { get; set; } = 0.0;
        public ClassEnemy(double Id, string Name, string Description, int Level, int Health, int MaxHealth, int Defense, int Attack, int Money, int CritChance, double CritDamageMultiplier)
        { 
            this.Id = Id;
            this.Name = Name;
            this.Description = Description;
            this.Level = Level;
            this.Health = Health;
            this.MaxHealth = MaxHealth;
            this.Defense = Defense;
            this.Attack = Attack;
            this.Money = Money;
            this.CritChance = CritChance;
            this.CritDamageMultiplier = CritDamageMultiplier;


        }
        public string RecoverHealth(int amountOfHealthRecovered)
        {
            int oldHealth = Health;
            Health += amountOfHealthRecovered;
            if (Health > MaxHealth) { Health = MaxHealth; }
            return (Health - oldHealth).ToString();
        }
        public int TakeDamage(int amountOfDamage, bool ProtectedEnemy, bool DodgedEnemy, ref string resultText)
        {
            if (Dodge(DodgedEnemy, ref resultText)) { return 0; }

            int oldHealth = Health;

            int damageReceived = amountOfDamage - Defense;
            if (damageReceived < 0) { damageReceived = 0; }
            
            damageReceived = CalculateWithProtected(damageReceived, ProtectedEnemy, ref resultText);
            Health = oldHealth - damageReceived;
            if (Health < 0) { Health = 0; }
            return damageReceived;
        }
        public int TakeDamage(int amountOfDamage)
        {
            int damageReceived = amountOfDamage - Defense;
            if (damageReceived < 0) { damageReceived = 0; }
            Health -= damageReceived;
            if (Health < 0) { Health = 0; }
            return damageReceived;
        }
        public bool Dodge(bool DodgedEnemy, ref string resultText)
        {
            if (DodgedEnemy)
            {
                Random random = new Random();
                int probabilyty = random.Next(1, 100 + 1);
                if (probabilyty < 30 + 1)
                {
                    resultText += $"\nВраг уклонился от вашего удара.";
                    return true;
                }
                else
                {
                    resultText += $"\nВраг не уклонился от вашего удара.";
                }
            }
            return false;
        }
        public int CalculateWithProtected(int amountOfDamage, bool ProtectedEnemy, ref string resultText)
        {
            if (ProtectedEnemy)
            {
                amountOfDamage = Convert.ToInt32(Math.Truncate((double)amountOfDamage / 100 * 30));
                resultText += $"\nВраг защитился от вашего удара.\n Враг получил урон: {amountOfDamage}";
                return amountOfDamage;
            }
            else
            {
                resultText += $"\nВраг получил урон: {amountOfDamage}";
                return amountOfDamage;
            }
        }
        public void Information(ref string resultText)
        {
            resultText +=$"\nИнформация о враге:\n Перед вами {Name}\n Описание: {Description}\n Здоровье: {Health}/{MaxHealth}\n Защита: {Defense}\n Урон: {Attack}\n";
            return;
        }
        #region Атака
        public int CalculateTheDamage(string typeOfAttack, double multiplierOfAttack, ref string resultText)
        {
            if (typeOfAttack == null) { return 0; }
            else if (typeOfAttack == "Лёгкий удар")
            {
                return Crit(Attack, ref resultText);
            }
            else if (typeOfAttack == "Тяжёлый удар")
            {
                return Crit(Convert.ToInt32(Math.Truncate(Attack * multiplierOfAttack)), ref resultText);
            }
            else if (typeOfAttack == "Особый удар")
            {
                return Crit(Convert.ToInt32(Math.Truncate(Attack * multiplierOfAttack)), ref resultText);
            }

            return 0;
        }
        public int Crit(int damage, ref string resultText)
        {
            Random random = new Random();
            int probabilyty = random.Next(1, 100 + 1);
            if (probabilyty <= CritChance)
            {
                resultText = $"\nКритический удар!";
                return Convert.ToInt32(Math.Truncate(damage * CritDamageMultiplier));
            }
            else
            {
                //resultText = $"Вам нанесли {damage} урона.";
                return damage;
            }
        }
        #endregion
    }
}
