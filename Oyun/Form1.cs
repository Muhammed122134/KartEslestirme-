using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Media; 

namespace Oyun
{
    public partial class Form1 : Form
    {
   
        private List<PictureBox> kartlar = new List<PictureBox>();

       
        private Image backImage;
        private List<Image> tumResimler = new List<Image>();

        // Oyun Değişkenleri
        private PictureBox ilkTiklananKart = null;
        private PictureBox ikinciTiklananKart = null;
        private int kalanSure = 60; 
        private int eslesenCiftSayisi = 0; 

        // İPUCU DEĞİŞKENLERİ
        private bool isIpucuAktif = false;
        private int ipucuKullanildiSayisi = 0; // İpucu hakkını takip eden değişken (Max 1)


        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            object backRes = Properties.Resources.ResourceManager.GetObject("frm1back");
            if (backRes is Image)
            {
                backImage = (Image)backRes;
            }
            else
            {
               
                Bitmap bmp = new Bitmap(150, 100);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Gray);
                    g.DrawString("BACK", new Font("Arial", 12), Brushes.White, 10, 40);
                }
                backImage = bmp;
            }
            OyunuBaslat();
        }

       

 
        private void OyunuBaslat()
        {
            // 1. PictureBox'ları Listeye Ekle
            kartlar.Clear();
            for (int i = 1; i <= 16; i++)
            {
                string pbName = "pictureBox" + i;
                Control[] foundControls = this.Controls.Find(pbName, true);
                if (foundControls.Length > 0 && foundControls[0] is PictureBox)
                {
                    PictureBox pb = (PictureBox)foundControls[0];
                    pb.Click -= Kart_Click;
                    pb.Click += Kart_Click;
                    
                    pb.MouseEnter -= Kart_MouseEnter;
                    pb.MouseLeave -= Kart_MouseLeave;
                    pb.MouseEnter += Kart_MouseEnter;
                    pb.MouseLeave += Kart_MouseLeave;

                    kartlar.Add(pb);
                }
            }

            // 2. Resimleri Listeye Ekle
            tumResimler.Clear();
            for (int i = 1; i <= 8; i++)
            {
                object resource = Properties.Resources.ResourceManager.GetObject("frm1img" + i);
                if (resource is Image)
                {
                    Image img = (Image)resource;
                    tumResimler.Add(img);
                    tumResimler.Add(img);
                }
                else
                {
                    // Resim yoksa geçici bir resim oluştur
                    Bitmap bmp = new Bitmap(150, 100);
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.CornflowerBlue);
                        g.DrawString("F1-" + i, new Font("Arial", 24, FontStyle.Bold), Brushes.White, new PointF(30, 30));
                        g.DrawRectangle(Pens.White, 0, 0, 149, 99);
                    }
                    tumResimler.Add(bmp);
                    tumResimler.Add(bmp);
                }
            }
    

            // 3. Kartları Karıştır ve Ata
            KaristirVeKartlariDoldur();

            // 4. Görselleri Back Resmi Olarak Ayarla ve Tıklamayı Aç
            foreach (PictureBox kart in kartlar)
            {
                kart.Image = backImage;
                kart.Enabled = true;
                kart.Visible = true;
            }

            // 5. Zamanlayıcıları ve Değişkenleri Sıfırla
            kalanSure = 60;
            labelZaman.Text = $"Süre: {kalanSure}";
            timerSure.Start();
            eslesenCiftSayisi = 0;
            ilkTiklananKart = null;
            ikinciTiklananKart = null;
            isIpucuAktif = false;
            ipucuKullanildiSayisi = 0; // İpucu sayacını sıfırla

            // Müzik ve Kontrol Butonlarını Bağla
            MuzigiYukleVeBaslat();

            // İpucu Butonu Olayını Bağla
            Control[] ipucuControls = this.Controls.Find("btnIpucu", true);
            if (ipucuControls.Length > 0 && (ipucuControls[0] is Button || ipucuControls[0] is PictureBox))
            {
                ipucuControls[0].Click -= new EventHandler(btnIpucu_Click);
                ipucuControls[0].Click += new EventHandler(btnIpucu_Click);
            }
        }

        private void KaristirVeKartlariDoldur()
        {
            Random rnd = new Random();
            tumResimler = tumResimler.OrderBy(a => rnd.Next()).ToList();

            for (int i = 0; i < 16; i++)
            {
                kartlar[i].Tag = tumResimler[i];
                kartlar[i].Image = backImage;
            }
        }

        private void Kart_Click(object sender, EventArgs e)
        {
            PictureBox tiklananKart = sender as PictureBox;

            // İpucu aktifse veya kart zaten açıksa tıklamayı yok say.
            if (timerKontrol.Enabled || isIpucuAktif || tiklananKart == null || tiklananKart.Image != backImage)
            {
                return;
            }

            tiklananKart.Image = (Image)tiklananKart.Tag;

            if (ilkTiklananKart == null)
            {
                ilkTiklananKart = tiklananKart;
            }
            else
            {
                if (tiklananKart == ilkTiklananKart)
                {
                    return;
                }

                ikinciTiklananKart = tiklananKart;
                KartlariDevreDisiBirak(false);
                timerKontrol.Start();
            }
        }

        private void KartlariDevreDisiBirak(bool durum)
        {
            foreach (PictureBox kart in kartlar)
            {
                if (kart.Visible == true)
                {
                    kart.Enabled = durum;
                }
            }
        }

        
        private void timerKontrol_Tick(object sender, EventArgs e)
        {
            timerKontrol.Stop();

            if (ilkTiklananKart.Tag == ikinciTiklananKart.Tag)
            {
                eslesenCiftSayisi++;
                ilkTiklananKart.Visible = false;
                ikinciTiklananKart.Visible = false;

                if (eslesenCiftSayisi == 8)
                {
                    timerSure.Stop();
                    // Müzik çalmaya devam etsin, sadece oyun bittiğinde durdurulsun istenirse buraya eklenebilir
                    MessageBox.Show($"Tebrikler! Oyunu {60 - kalanSure} saniyede tamamladınız!", "Oyun Bitti!");
                    
                    // Sonraki seviye butonunu göster
                    btnSonrakiSeviye.Visible = true;
                }
            }
            else
            {
                // Eşleşmezse kartlar geri kapanır
                ilkTiklananKart.Image = backImage;
                ikinciTiklananKart.Image = backImage;
            }

            ilkTiklananKart = null;
            ikinciTiklananKart = null;
            KartlariDevreDisiBirak(true);
        }

        private void timerSure_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            labelZaman.Text = $"Süre: {kalanSure}";

            if (kalanSure <= 0)
            {
                timerSure.Stop();
                MusicManager.Stop(); // Süre bitince müzik dursun
                KartlariDevreDisiBirak(false);
                MessageBox.Show("Süre doldu! Maalesef kaybettiniz.", "Oyun Bitti!");
            }
        }

        private void timerIpucu_Tick(object sender, EventArgs e)
        {
            timerIpucu.Stop();

            // Tüm eşleşmeyen kartları geri kapat (ters çevir).
            foreach (PictureBox kart in kartlar.Where(k => k.Visible == true))
            {
                kart.Image = backImage;
            }

            // Kartları tekrar etkinleştir.
            KartlariDevreDisiBirak(true);
            isIpucuAktif = false;
        }

      

        private void Kart_MouseEnter(object sender, EventArgs e)
        {
            PictureBox kart = sender as PictureBox;
            if (kart != null && kart.Enabled)
            {
                int artis = 8;
                kart.Size = new Size(kart.Width + artis * 2, kart.Height + artis * 2);
                kart.Location = new Point(kart.Location.X - artis, kart.Location.Y - artis);
                kart.BringToFront();
            }
        }

        private void Kart_MouseLeave(object sender, EventArgs e)
        {
            PictureBox kart = sender as PictureBox;
            if (kart != null && kart.Enabled)
            {
                int artis = 8;
                int eskiGenislik = kart.Width - artis * 2;
                int eskiYukseklik = kart.Height - artis * 2;
                kart.Size = new Size(eskiGenislik, eskiYukseklik);
                kart.Location = new Point(kart.Location.X + artis, kart.Location.Y + artis);
            }
        }

     
        // MÜZİK VE KONTROLLER (Aynı Kalır)
        

        private void MuzigiYukleVeBaslat()
        {
            try
            {
                // Müzik dosyasını stream olarak al ve MusicManager'a gönder
                using (System.IO.Stream resource = Properties.Resources.ResourceManager.GetStream("müzik"))
                {
                    MusicManager.Initialize(resource);
                }
            }
            catch (Exception ex)
            {
                // Müzik hatası kritik değil
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (!MusicManager.IsPlaying)
            {
                MusicManager.Play();
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (MusicManager.IsPlaying)
            {
                MusicManager.Pause();
            }
        }

        //  İPUCU BUTON METODU (1 Kullanım Sınırı ve Kart Kapatma Dahil)
        private void btnIpucu_Click(object sender, EventArgs e)
        {
            // Kontrol 1: İpucu hakkı kalmış mı?
            if (ipucuKullanildiSayisi >= 1)
            {
                MessageBox.Show("Üzgünüm, ipucu hakkınızı bir kez kullandınız. Yeni oyunda tekrar kullanabilirsiniz.", "İpucu Hakkı Bitti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kontrol 2: İpucu zaten aktifse veya eşleştirme kontrolü bekleniyorsa izin verme.
            if (isIpucuAktif || timerKontrol.Enabled)
            {
                return;
            }

            // Eğer tek bir kart açık kalmışsa, ipucu vermeden önce onu kapat.
            if (ilkTiklananKart != null && ikinciTiklananKart == null)
            {
                ilkTiklananKart.Image = backImage;
                ilkTiklananKart = null;
            }

            // İpucu kullanıldı sayısını artır ve ipucu işlemini başlat.
            ipucuKullanildiSayisi++;
            IpucuBaslat();
        }

        private void IpucuBaslat()
        {
            isIpucuAktif = true;

            
            KartlariDevreDisiBirak(false);

            // Eşleşmeyen ve hala görünür olan tüm kartları aç.
            foreach (PictureBox kart in kartlar.Where(k => k.Visible == true))
            {
                kart.Image = (Image)kart.Tag;
            }

            // 3 saniyelik zamanlayıcıyı başlat.
            timerIpucu.Interval = 3000; 
            timerIpucu.Start();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            MusicManager.Stop();
            this.Close();
        }

        private void btnSonrakiSeviye_Click(object sender, EventArgs e)
        {
           
            
            Form2 yeniSeviye = new Form2();
            this.Hide(); 
            yeniSeviye.ShowDialog();
            this.Close(); 
        }
    }
}