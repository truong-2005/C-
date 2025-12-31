#nullable enable
using NAudio.Wave;

namespace Example13.Data
{
    public sealed class SoundService
    {
        private IWavePlayer? loopPlayer;
        private AudioFileReader? loopReader;

        private readonly string basePath = "sounds/";

        // ================= CORE =================

        private void PlayLoopInternal(string file)
        {
            StopAll();

            loopReader = new AudioFileReader(basePath + file)
            {
                Volume = 0.8f
            };

            loopPlayer = new WaveOutEvent();
            loopPlayer.Init(loopReader);
            loopPlayer.Play();
        }

        private void PlayOnceInternal(string file, float volume = 1.0f)
        {
            var reader = new AudioFileReader(basePath + file)
            {
                Volume = volume
            };

            var player = new WaveOutEvent();
            player.Init(reader);
            player.Play();

            player.PlaybackStopped += (s, e) =>
            {
                player.Dispose();
                reader.Dispose();
            };
        }

        public void StopAll()
        {
            loopPlayer?.Stop();
            loopPlayer?.Dispose();
            loopReader?.Dispose();

            loopPlayer = null;
            loopReader = null;
        }

        // ================= MENU =================

        public void PlayMenu()
        {
            PlayLoopInternal("exaid_menu.wav");
        }

        public void StopMenu()
        {
            StopAll();
        }

        // ================= BGM =================

        public void PlayBgm()
        {
            PlayLoopInternal("exaid_bgm.wav");
        }

        public void StopBgm()
        {
            StopAll();
        }

        // ================= BATTLE =================

        public void PlayBattle()
        {
            PlayLoopInternal("exaid_battle.wav");
        }

        public void StopBattle()
        {
            StopAll();
        }

        // ================= GAME EVENT =================

        public void PlayScore()
        {
            PlayOnceInternal("exaid_score.wav", 0.9f);
        }

        public void PlayFail()
        {
            PlayOnceInternal("exaid_fail.wav");
        }

        public void PlayGameOver()
        {
            PlayOnceInternal("exaid_gameover.wav");
        }

        public void PlayLevelUp()
        {
            PlayOnceInternal("exaid_levelup.wav");
        }

        // ================= MUTEKI =================

        public void PlayMuteki()
        {
            PlayLoopInternal("exaid_muteki_bgm.wav");
        }

        public void PlayMutekiClear()
        {
            PlayOnceInternal("exaid_muteki_clear.wav");
        }
    }
}
