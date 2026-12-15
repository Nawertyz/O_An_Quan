using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using NAudio.Wave;

namespace AI
{
    /// <summary>
    /// Quản lý âm thanh dùng NAudio (không cần COM/WMPLib):
    ///   - Nhạc nền: phát một mạch, KHÔNG reset khi đổi form,
    ///     tự quay lại từ đầu khi file đã phát hết.
    ///   - Sound effect: phát chồng lên trên thread riêng, không ảnh hưởng nhạc nền.
    /// </summary>
    internal static class SoundManager
    {
        // ── Nhạc nền ──────────────────────────────────────────────────────────
        private static readonly object _bgLock = new object();
        private static WaveOutEvent   _bgOut;
        private static AudioFileReader _bgReader;
        private static bool _bgRunning;

        public static void EnsureBackgroundMusic()
        {
            if (AppState.IsMuted)
            {
                StopBackgroundMusic();
                return;
            }

            lock (_bgLock)
            {
                // Đang phát bình thường → không động vào
                if (_bgRunning && _bgOut != null
                    && _bgOut.PlaybackState == PlaybackState.Playing)
                {
                    return;
                }

                // Đã bị dừng (ví dụ mute rồi unmute) → phát lại từ vị trí hiện tại
                if (_bgRunning && _bgOut != null
                    && _bgOut.PlaybackState == PlaybackState.Stopped
                    && _bgReader != null)
                {
                    // File đã hết hoặc bị stop → restart từ đầu
                    _bgReader.Position = 0;
                    _bgOut.Play();
                    return;
                }

                StartBgPlayer();
            }
        }

        private static void StartBgPlayer()
        {
            // Gọi bên trong lock(_bgLock)
            try
            {
                string path = ResolvePath(Path.Combine("Sounds", "main.wav"));
                if (!File.Exists(path)) return;

                // Dọn player cũ
                SafeDisposeBg();

                _bgReader = new AudioFileReader(path);
                _bgOut    = new WaveOutEvent();
                _bgOut.Init(_bgReader);
                _bgOut.Volume = 0.7f;

                // Khi file phát hết → quay về đầu và phát lại
                _bgOut.PlaybackStopped += OnBgStopped;

                _bgOut.Play();
                _bgRunning = true;
            }
            catch (Exception error)
            {
                Trace.TraceWarning("Background music failed: {0}", error.GetType().Name);
                SafeDisposeBg();
            }
        }

        private static void OnBgStopped(object sender, StoppedEventArgs e)
        {
            lock (_bgLock)
            {
                // Bỏ qua sự kiện đến muộn từ thiết bị phát đã được thay thế.
                if (!ReferenceEquals(sender, _bgOut) || !_bgRunning || AppState.IsMuted) return;
                if (e.Exception != null)
                {
                    _bgRunning = false;
                    Trace.TraceWarning("Playback failed: {0}", e.Exception.GetType().Name);
                    return;
                }
                if (_bgReader == null || _bgOut == null) return;

                try
                {
                    // Quay đầu rồi phát lại → "chỉ restart khi hết file"
                    _bgReader.Position = 0;
                    _bgOut.Play();
                }
                catch (Exception error)
                {
                    _bgRunning = false;
                    Trace.TraceWarning("Audio loop failed: {0}", error.GetType().Name);
                }
            }
        }

        public static void StopBackgroundMusic()
        {
            lock (_bgLock)
            {
                _bgRunning = false;
                TryAudioCleanup(() => _bgOut?.Stop());
            }
        }

        public static void RestartBackgroundMusic()
        {
            lock (_bgLock)
            {
                SafeDisposeBg();
                _bgRunning = false;
            }
            EnsureBackgroundMusic();
        }

        // Một thiết bị gặp lỗi vẫn phải cho phép giải phóng các tài nguyên còn lại.
        private static void TryAudioCleanup(Action release)
        {
            try
            {
                release();
            }
            catch (Exception error)
            {
                Trace.TraceWarning("Audio cleanup failed: {0}", error.GetType().Name);
            }
        }

        private static void SafeDisposeBg()
        {
            _bgRunning = false;
            if (_bgOut != null) _bgOut.PlaybackStopped -= OnBgStopped;
            TryAudioCleanup(() => _bgOut?.Stop());
            TryAudioCleanup(() => _bgOut?.Dispose());
            TryAudioCleanup(() => _bgReader?.Dispose());
            _bgOut    = null;
            _bgReader = null;
        }

        // ── Sound effect ──────────────────────────────────────────────────────
        // Mỗi effect chạy trên thread riêng → không đụng nhạc nền
        private static void PlayEffectAsync(string relativePath)
        {
            if (AppState.IsMuted) return;

            string path = ResolvePath(relativePath);
            if (!File.Exists(path)) return;

            Thread t = new Thread(() =>
            {
                WaveOutEvent    wo = null;
                AudioFileReader rd = null;
                try
                {
                    rd = new AudioFileReader(path);
                    wo = new WaveOutEvent();
                    wo.Init(rd);
                    wo.Play();

                    // Chờ hết sound trên thread này
                    while (wo.PlaybackState == PlaybackState.Playing)
                        Thread.Sleep(50);
                }
                catch (Exception error)
                {
                    Trace.TraceWarning("Sound effect failed: {0}", error.GetType().Name);
                }
                finally
                {
                    TryAudioCleanup(() => wo?.Dispose());
                    TryAudioCleanup(() => rd?.Dispose());
                }
            });
            t.IsBackground = true;
            t.Start();
        }

        public static void PlayClick() => PlayEffectAsync(Path.Combine("Sounds", "click.wav"));
        public static void PlayEat()   => PlayEffectAsync(Path.Combine("Sounds", "an.wav"));
        public static void PlayWin()   => PlayEffectAsync(Path.Combine("Sounds", "win.wav"));

        // ── Helper ────────────────────────────────────────────────────────────
        private static string ResolvePath(string relativePath)
            => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
    }
}
