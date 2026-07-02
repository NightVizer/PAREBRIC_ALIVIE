using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;

namespace PAREBRIK_ALIVIE
{
    using System.Media;

    public class MusicPlayer
    {
        private SoundPlayer soundPlayer;

        public MusicPlayer(string filePath)
        {
            soundPlayer = new SoundPlayer(filePath);
        }

        public void PlayLoop()
        {
            soundPlayer.PlayLooping();
        }
        public void Stop()
        {
            soundPlayer.Stop();
        }
    }
}
