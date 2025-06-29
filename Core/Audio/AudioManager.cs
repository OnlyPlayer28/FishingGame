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
    public class SongInfo
    {
        public string path;
        public double secondsPlayed { get; set; }
        public string sceneName;
        public SongInfo(string path,double secondsPlayed,string sceneName)
        {
            this.path = path;
            this.secondsPlayed = secondsPlayed;
            this.sceneName = sceneName;
        }
        public override string ToString()
        {
            return $"{path}: {secondsPlayed} sec";
        }
    }
    public static class AudioManager
    {
        private static AudioEngine audioEngine;
        private static WaveBank waveBank;
        private static SoundBank soundBank;
        private static WaveBank musicBank;

#nullable enable
        public static StreamPackage? currentMusicStream;
        public static List<SongInfo> lastPlayedSongs;
        public static SongInfo lastSong;

#nullable disable

        public static float musicVolume = 1f;

        public static List<Cue> cuesPlaying;
        private const string defaultAudioPath = "Content/Audio";

        private static int musicStreamingCount;
        private const int musicStreamingLimit = 5;
        static AudioManager()
        {
            lastPlayedSongs = new List<SongInfo>();
            lastSong = new SongInfo("", 0, "-1");
            cuesPlaying = new List<Cue>();
            audioEngine = new AudioEngine("Content/Audio/fishingSounds.xgs");
            waveBank = new WaveBank(audioEngine,"Content/Audio/Wave Bank.xwb");
            soundBank = new SoundBank(audioEngine, "Content/Audio/Sound Bank.xsb");
            musicBank = new WaveBank(audioEngine, "Content/Audio/Music Bank.xwb", 0, 50);
            currentMusicStream = null;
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
        public static void PlaySong(string songName,string sceneName = "",bool looping = false)
        {
            
            try
            {
                if (lastPlayedSongs.Count != 0&& currentMusicStream != null && !currentMusicStream.Disposed)
                {
                    lastPlayedSongs.Where(p => p.path == lastSong.path).First().secondsPlayed = currentMusicStream.SecondsRead;
                }
                string newPath = defaultAudioPath + "/Songs/" + songName + ".ogg";


                if (lastPlayedSongs.Any(p => p.sceneName == sceneName))
                {
                    SongInfo song = lastPlayedSongs.Where(p => p.sceneName == sceneName).First();
                    lastSong.path = song.path;

                    if (currentMusicStream != null&&!currentMusicStream.Disposed)
                    {
                       // currentMusicStream?.Dispose();
                       StreamLoader.FreeStreamedSound(ref currentMusicStream);
                        currentMusicStream = null;
                    }
                        currentMusicStream = StreamLoader.GetStreamedSound(song.path, looping);
                        currentMusicStream.SetStreamPosition(song.secondsPlayed);
              
                }
                else
                {
                    if (currentMusicStream != null && !currentMusicStream.Disposed)
                    {
                        //
                        StreamLoader.FreeStreamedSound(ref currentMusicStream);
                        currentMusicStream = null;
                    }
                    currentMusicStream = StreamLoader.GetStreamedSound(newPath, looping);
                    lastSong.path = newPath;
                    lastPlayedSongs.Add(new SongInfo(newPath, 0, sceneName));
                }
                currentMusicStream.Play();
                if (lastPlayedSongs.Count == 3) { lastPlayedSongs.Remove(lastPlayedSongs.First()); }
            }catch(Exception e)
            {

            }
        }
    }
}
