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
using MonoSound.API;
using MonoSound.Default;
using MonoSound.Audio;
using System.Runtime.CompilerServices;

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
        private static AudioCategory audioCategory;

#nullable enable
        public static StreamPackage? currentMusicStream;
        public static List<SongInfo> lastPlayedSongs;
        public static SongInfo lastSong;

#nullable disable
        public static float musicVolume { get;private set; } = 1;
        public const float backdropMusicVolume = .3f;
        public static float sfxVolume = 1f;
        public static bool isSoundEnabled { get; private set; } = true;
        public static bool isMusicEnabled {get; private set; } = true;  

        public static List<Cue> cuesPlaying;
        private const string defaultAudioPath = "Content/Audio";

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
            audioCategory = audioEngine.GetCategory("Default");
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
        public static bool IsPlayingCue(string cueName) => cuesPlaying.Any(p => p.Name == cueName && p.IsPlaying);
        public static bool ContainsCue(string cueName, out Cue cueFound) 
        { 
            cueFound = cuesPlaying.Where(p => p.Name == cueName).FirstOrDefault();
            if(cueFound != null) return true;
            else return false;
        }
        public static void SetSFXEnabled(bool enabled)
        {
            isSoundEnabled = enabled;
            if (!enabled)
            {
                StopAllCues();
            }
        }
        public static void SetMusicEnabled(bool enabled)
        {
            isMusicEnabled = enabled;
            CheckIfCanContinuePlayingCurrentMusic();
        }
        private static void CheckIfCanContinuePlayingCurrentMusic()
        {
            if (!isMusicEnabled)
            {
                try
                {
                    currentMusicStream?.Stop();
                }catch 
                {
                    System.Diagnostics.Debug.WriteLine("That strange exception was thrown again :(");
                }
            }

        }
        public static void PlayCue(string cueName)
        {
            if (!isSoundEnabled) { return; }
            if(cueName == "") { return; }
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
                System.Diagnostics.Debug.WriteLine("There was an issue playing cue {0}",cueName);
                throw;
            }
        }
        public static void SetMusicVolume(float volume)
        {
            musicVolume = volume;
            if (currentMusicStream != null)
            {
                currentMusicStream.Metrics.Volume = musicVolume;
            }
        }
        public static void SetSFXVolume(float volume)
        {
            sfxVolume = volume;
            audioCategory.SetVolume(sfxVolume);
        }
        public static void StopAllCues()
        {
            cuesPlaying.ForEach(p => p.Stop(AudioStopOptions.Immediate));
            cuesPlaying.Clear();
        }
        public static void StopCue(string cueName)
        {
            Cue cueFound;
            try
            {
                if(ContainsCue(cueName, out cueFound))
                {
                    cueFound.Stop(AudioStopOptions.Immediate);
                    cuesPlaying.Remove(cueFound);
                }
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
            if (!isMusicEnabled) { return; }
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
                    if (song.secondsPlayed >1)
                    {
                        currentMusicStream?.SetStreamPosition(song.secondsPlayed);
                    }
              
                }
                else
                {
                    if (currentMusicStream != null && !currentMusicStream.Disposed)
                    {
                        StreamLoader.FreeStreamedSound(ref currentMusicStream);
                        currentMusicStream = null;
                    }
                    currentMusicStream = StreamLoader.GetStreamedSound(newPath, looping);
                    lastSong.path = newPath;
                    lastPlayedSongs.Add(new SongInfo(newPath, 0, sceneName));
                }
                currentMusicStream.Metrics.Volume =  sceneName == "restaurantScene"? backdropMusicVolume*musicVolume:musicVolume;
                currentMusicStream.Play();
                if (lastPlayedSongs.Count == 3) { lastPlayedSongs.Remove(lastPlayedSongs.First()); }
            }catch(Exception)
            {

            }
        }
    }
}
