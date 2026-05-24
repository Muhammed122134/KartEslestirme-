using System;
using System.IO;
using System.Windows.Media;

namespace Oyun
{
    public static class MusicManager
    {
        private static MediaPlayer _player = new MediaPlayer();
        private static bool _isPlaying = false;
        private static bool _isInitialized = false;

        public static void Initialize(System.IO.Stream musicStream)
        {
            if (_isInitialized) return; // Zaten başlatıldıysa tekrar yükleme

            try
            {
                string tempFile = Path.Combine(Path.GetTempPath(), "oyun_muzik_shared.wav");
                
                // Dosyayı oluşturmaya çalış (kilitli değilse)
                try 
                {
                    if (musicStream != null)
                    {
                        using (FileStream file = new FileStream(tempFile, FileMode.Create, FileAccess.Write))
                        {
                            musicStream.CopyTo(file);
                        }
                    }
                }
                catch { } // Dosya kullanımda olabilir, sorun değil

                if (File.Exists(tempFile))
                {
                    _player.Open(new Uri(tempFile));
                    _player.MediaEnded += (s, e) => {
                        _player.Position = TimeSpan.Zero;
                        _player.Play();
                    };
                    
                    // Varsayılan olarak başlat
                    Play();
                    _isInitialized = true;
                }
            }
            catch 
            {
                // Hata yönetimi
            }
        }

        public static void Play()
        {
            _player.Play();
            _isPlaying = true;
        }

        public static void Pause()
        {
            _player.Pause();
            _isPlaying = false;
        }

        public static void Stop()
        {
            _player.Stop();
            _isPlaying = false;
        }

        public static bool IsPlaying
        {
            get { return _isPlaying; }
        }
    }
}
