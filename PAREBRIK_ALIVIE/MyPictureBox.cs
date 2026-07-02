using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PAREBRIK_ALIVIE.Biome;

namespace PAREBRIK_ALIVIE
{
    public class MyPictureBox : PictureBox
    {
        public double idOfPictureBox = 0;
        public bool interactionable; //можно ли взаимодействовать с клеткой через пробел
        public bool penetratable; // может ли персонаж зайти на эту клетку
        public bool questSpawnable; // может ли заспавнится квест
        public bool heroHideable; // скрываем ли персонажа, к примеру за листвой
        public bool damageable; // можно ли нанести этому обьекту урон
        public object myObject; // наш обьект, индекс, и характеристике для инвентаря и прочего, отличного от главной карты
        public MyPictureBox(int x, int y, bool interactionable, bool penetratable, bool questSpawnable, 
            bool heroHideable, bool damageable, object myObject, Image image, double idOfPictureBox)
        {
            Name = "pictureBox";
            Size = new Size(100, 100);
            Location = new Point(x, y);
            SizeMode = PictureBoxSizeMode.StretchImage;
            BackColor = Color.Transparent;
            Image = image;

            this.interactionable = interactionable;
            this.penetratable = penetratable;
            this.questSpawnable = questSpawnable;
            this.heroHideable = heroHideable;
            this.damageable = damageable;
            this.myObject = myObject;
            this.idOfPictureBox = idOfPictureBox;
        }
        public MyPictureBox(bool interactionable, bool penetratable, bool questSpawnable,
    bool heroHideable, object myObject)
        {
            this.interactionable = interactionable;
            this.penetratable = penetratable;
            this.questSpawnable = questSpawnable;
            this.heroHideable = heroHideable;
            this.myObject = myObject;
        }
    }
}
