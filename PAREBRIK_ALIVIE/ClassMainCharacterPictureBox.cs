using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE
{
    public class ClassMainCharacterPictureBox : PictureBox
    {
        public ClassMainCharacter myObject { get; set; }
        public ClassMainCharacterPictureBox(ClassMainCharacter mainCharacter)
        {
            Name = "PictureBox";
            Size = new Size(100, 100);
            Location = new Point(0, 0);
            SizeMode = PictureBoxSizeMode.StretchImage;
            Image = Image.FromFile(@"ImageRecources\Knight\KnightFront.png");
            BringToFront();
            BackColor = Color.Transparent;

            myObject = mainCharacter;
        }
    }
}
