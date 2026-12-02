using System;
using System.IO;
using System.Media;

namespace KeyClick
{
    internal class KeySound : IDisposable
    {
        private byte[] soundBytes;

        public void LoadFile(string path)
        {
            soundBytes = File.ReadAllBytes(path);
        }

        public void LoadStream(Stream stream)
        {
            using (MemoryStream copy = new MemoryStream())
            {
                stream.CopyTo(copy);
                soundBytes = copy.ToArray();
            }
        }

        public void Play()
        {
            byte[] bytes = soundBytes;
            if (bytes == null || bytes.Length == 0)
            {
                return;
            }

            MemoryStream stream = new MemoryStream(bytes);
            SoundPlayer player = new SoundPlayer(stream);
            player.Play();
        }

        public void Dispose()
        {
            soundBytes = null;
        }
    }
}
