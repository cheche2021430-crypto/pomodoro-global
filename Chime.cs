using System;
using System.IO;
using System.Media;
using System.Text;

namespace PomodoroGlobal
{
    public static class Chime
    {
        private static SoundPlayer player;
        private static MemoryStream stream;

        public static void Play()
        {
            try
            {
                if (player == null)
                {
                    stream = Build();
                    player = new SoundPlayer(stream);
                    player.Load();
                }
                player.Play();
            }
            catch
            {
                try
                {
                    SystemSounds.Asterisk.Play();
                }
                catch
                {
                }
            }
        }

        private static MemoryStream Build()
        {
            int sampleRate = 44100;
            double duration = 0.72;
            int sampleCount = (int)(sampleRate * duration);
            int dataSize = sampleCount * 2;

            MemoryStream memory = new MemoryStream();
            BinaryWriter writer = new BinaryWriter(memory);

            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + dataSize);
            writer.Write(Encoding.ASCII.GetBytes("WAVE"));
            writer.Write(Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(sampleRate);
            writer.Write(sampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(dataSize);

            for (int i = 0; i < sampleCount; i++)
            {
                double t = (double)i / (double)sampleRate;
                double frequency;
                double local;
                if (t < 0.28)
                {
                    frequency = 880.0;
                    local = t;
                }
                else
                {
                    frequency = 1174.66;
                    local = t - 0.28;
                }

                double envelope;
                if (local < 0.02)
                {
                    envelope = local / 0.02;
                }
                else
                {
                    envelope = Math.Exp(-(local - 0.02) * 4.5);
                }
                if (t >= 0.28 && t < 0.30)
                {
                    envelope = envelope * ((t - 0.28) / 0.02);
                }

                double value = Math.Sin(2.0 * Math.PI * frequency * t) * 0.28 * envelope;
                value += Math.Sin(2.0 * Math.PI * frequency * 2.0 * t) * 0.06 * envelope;
                if (value > 1.0)
                {
                    value = 1.0;
                }
                if (value < -1.0)
                {
                    value = -1.0;
                }
                writer.Write((short)(value * short.MaxValue));
            }

            writer.Flush();
            memory.Position = 0;
            return memory;
        }
    }
}
