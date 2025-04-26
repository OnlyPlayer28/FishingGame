using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using MonoSound;
using MonoSound.Streaming;

namespace Core.Audio
{
    public static class AudioManager
    {
        private static AudioEngine audioEngine;
        private static WaveBank waveBank;
        private static SoundBank soundBank;
        private static WaveBank musicBank;

#nullable enable
        public static StreamPackage? currentMusicStream;
        public static string oldMusicPath;
        public static double musicSecondsPlayed;
      
#nullable disable

        public static float musicVolume = 1f;

        public static List<Cue> cuesPlaying;
        private const string defaultAudioPath = "Content/Audio";

        private static int musicStreamingCount;
        private const int musicStreamingLimit = 5;
        static AudioManager()
        {
            cuesPlaying = new List<Cue>();
            audioEngine = new AudioEngine("Content/Audio/fishingSounds.xgs");
            waveBank = new WaveBank(audioEngine,"Content/Audio/Wave Bank.xwb");
            soundBank = new SoundBank(audioEngine, "Content/Audio/Sound Bank.xsb");
            musicBank = new WaveBank(audioEngine, "Content/Audio/Music Bank.xwb", 0, 50);
        }


        public static void Update(GameTime gameTime)
        {
            audioEngine.Update();
        }
        public static void Dispose()
        {
            waveBank.Dispose();
            soundBank.Dispose();
            audioEngine.Dispose();
        }
        public static void PlayCue(string cueName)
        {
            foreach (var item in cuesPlaying.ToArray())
            {
                if (!item.IsPlaying)
                {
                    cuesPlaying.Remove(item);
                }
            }
            try
            {
                cuesPlaying.Add( soundBank.GetCue(cueName));
                cuesPlaying.Last().Play();
            }
            catch (Exception)
            {

                throw;
            }

        }
        public static void StopAllCues()
        {
            cuesPlaying.ForEach(p => p.Stop(AudioStopOptions.Immediate));
            cuesPlaying.Clear();
        }
        public static void StopCue(string cueName)
        {
            try
            {
                cuesPlaying.Where(p => p.Name == cueName).First().Stop(AudioStopOptions.Immediate);
            }
            catch(Exception)
            {

            }
        }

        private static void DisposeMusic()
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="songName"></param>
        /// <param name="looping"></param>
        /// <param name="volume"></param>
        public static void PlaySong(string songName,bool looping = false)
        {
            System.Diagnostics.Debug.WriteLine("song: " + songName);
            string path = defaultAudioPath + "/Songs/" + songName + ".ogg";
            bool resumePlaying = false;
            if(path == oldMusicPath)
            {
                musicSecondsPlayed = currentMusicStream?.SecondsRead??0;
                currentMusicStream?.SetStreamPosition(musicSecondsPlayed);
                resumePlaying = true;
            }
            
            oldMusicPath = path;
            StreamPackage newStream = StreamLoader.GetStreamedSound(path, looping);

            System.Diagnostics.Debug.WriteLine("is null music stream: " + (currentMusicStream is null).ToString());
            System.Diagnostics.Debug.WriteLine("is null new stream: " + (newStream is null).ToString());
            System.Diagnostics.Debug.WriteLine("--------------------------------");
            if (newStream is null) { return; }
                currentMusicStream?.Stop();
                currentMusicStream?.Dispose();
            currentMusicStream = newStream;

            try
            {
                
                if (!resumePlaying)
                {
                    currentMusicStream?.Play();
                }
                else
                {
                    currentMusicStream?.SetStreamPosition(musicSecondsPlayed);
                    currentMusicStream?.Play();
                }

            }catch(NullReferenceException e)
            {

            }
                
        }
    }
}
