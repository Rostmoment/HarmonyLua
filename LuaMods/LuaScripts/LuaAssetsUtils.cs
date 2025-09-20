using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace HarmonyLua.LuaMods.LuaScripts
{
    class LuaAssetsUtils
    {
        public static byte[] BytesFromFile(string path) => File.ReadAllBytes(path);
        public static string TextFromFile(string path) => File.ReadAllText(path);

        public static Texture2D TextureFromBytes(byte[] bytes)
        {
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(bytes);
            texture.filterMode = FilterMode.Point;
            texture.name = "LuaTexture";
            return texture;
        }
        public static Sprite SpriteFromTexture(Texture2D texture, double pixelsPerUnit)
        {
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), (float)pixelsPerUnit);
        }
        public static AudioClip AudioClipFromWavBytes(byte[] wavData)
        {
            int channels = BitConverter.ToInt16(wavData, 22);
            int frequency = BitConverter.ToInt32(wavData, 24);
            int bitsPerSample = BitConverter.ToInt16(wavData, 34);
            int dataOffset = 44;

            int numSamples = (wavData.Length - dataOffset) / (bitsPerSample / 8);
            float[] audioData = new float[numSamples];

            for (int i = 0; i < numSamples; i++)
            {
                if (bitsPerSample == 16)
                {
                    short sample = BitConverter.ToInt16(wavData, dataOffset + i * 2);
                    audioData[i] = sample / 32768f;
                }
                else if (bitsPerSample == 8)
                    audioData[i] = (wavData[dataOffset + i] - 128) / 128f;
                
            }

            AudioClip audioClip = AudioClip.Create(
                "LuaAudioClip",
                numSamples / channels,
                channels,
                frequency,
                false
            );
            audioClip.SetData(audioData, 0);
            return audioClip;
        }
    }
}
