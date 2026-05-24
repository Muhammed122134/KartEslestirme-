using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Media;

namespace Oyun
{
    public partial class Form2 : Form
    {
       

        private List<PictureBox> kartlar = new List<PictureBox>();
        private Image backImage;
        private List<Image> tumResimler = new List<Image>();

        // Oyun Değişkenleri
        private PictureBox ilkTiklananKart = null;
        private PictureBox ikinciTiklananKart = null;
        private int kalanSure = 90; // Seviye 2 için 90 saniye
        private int eslesenCiftSayisi = 0; // Hedef 10

        // İpucu Değişkenleri
        private bool isIpucuAktif = false;
        private int ipucuKullanildiSayisi = 0;


        public Form2()
        {
            InitializeComponent();
            this.Load += Form2_Load;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            object backRes = Properties.Resources.ResourceManager.GetObject("frm2back");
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
            MuzigiYukleVeBaslat();
        }

        private void OyunuBaslat()
        {
            // PictureBox'ları Listeye Ekle
            kartlar.Clear();
            for (int i = 1; i <= 20; i++)
            {
                string pbName = "pictureBox" + i;
                Control[] foundControls = this.Controls.Find(pbName, true);
                if (foundControls.Length > 0 && foundControls[0] is PictureBox)
                {
                    PictureBox pb = (PictureBox)foundControls[0];
                    pb.Click -= Kart_Click;
                    pb.Click += Kart_Click;
                    
                    // Mouse hover efektleri
                    pb.MouseEnter -= Kart_MouseEnter;
                    pb.MouseLeave -= Kart_MouseLeave;
                    pb.MouseEnter += Kart_MouseEnter;
                    pb.MouseLeave += Kart_MouseLeave;

                    kartlar.Add(pb);
                }
            }

            tumResimler.Clear();
            
            for (int i = 1; i <= 10; i++)
            {
                Image img = null;
                object resource = Properties.Resources.ResourceManager.GetObject("frm2img" + i);
                
                if (resource is Image)
                {
                    img = (Image)resource;
                }
                else
                {
                    // Eğer resim yoksa geçici görsel oluştur
                    Bitmap bmp = new Bitmap(150, 100);
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.LightSkyBlue); // Farklı renk
                        g.DrawString("F2-" + i, new Font("Arial", 24, FontStyle.Bold), Brushes.White, new PointF(30, 30));
                        g.DrawRectangle(Pens.White, 0, 0, 149, 99);
                    }
                    img = bmp;
                }
                
                tumResimler.Add(img);
                tumResimler.Add(img);
            }

            //  Karıştır ve Dağıt
            KaristirVeKartlariDoldur();

            // Kartları Başlangıç Durumuna Getir
            foreach (PictureBox kart in kartlar)
            {
                kart.Image = backImage;
                kart.Enabled = true;
                kart.Visible = true;
            }

            //  Değişkenleri Sıfırla
            kalanSure = 90;
            labelZaman.Text = $"Süre: {kalanSure}";
            timerSure.Start();
            eslesenCiftSayisi = 0;
            ilkTiklananKart = null;
            ikinciTiklananKart = null;
            isIpucuAktif = false;
            ipucuKullanildiSayisi = 0;
        }

        private void KaristirVeKartlariDoldur()
        {
            Random rnd = new Random();
            tumResimler = tumResimler.OrderBy(a => rnd.Next()).ToList();

            for (int i = 0; i < 20; i++)
            {
                kartlar[i].Tag = tumResimler[i]; 
                kartlar[i].Image = backImage;    
            }
        }

        private void Kart_Click(object sender, EventArgs e)
        {
            PictureBox tiklananKart = sender as PictureBox;

            if (timerKontrol.Enabled || isIpucuAktif || tiklananKart == null || tiklananKart.Image != backImage)
            {
                return;
            }

            tiklananKart.Image = (Image)tiklananKart.Tag; // Resmi göster

            if (ilkTiklananKart == null)
            {
                ilkTiklananKart = tiklananKart;
            }
            else
            {
                if (tiklananKart == ilkTiklananKart) return;

                ikinciTiklananKart = tiklananKart;
                KartlariDevreDisiBirak(false); // Diğer tıklamaları engelle
                timerKontrol.Start();
            }
        }

        private void KartlariDevreDisiBirak(bool durum)
        {
            foreach (PictureBox kart in kartlar)
            {
                if (kart.Visible)
                {
                    kart.Enabled = durum;
                }
            }
        }

        private void timerKontrol_Tick(object sender, EventArgs e)
        {
            timerKontrol.Stop();

            if (ilkTiklananKart.Tag == ikinciTiklananKart.Tag) // Aynı resim nesnesi mi?
            {
                eslesenCiftSayisi++;
                ilkTiklananKart.Visible = false;
                ikinciTiklananKart.Visible = false;

                if (eslesenCiftSayisi == 10)
                {
                    timerSure.Stop();
                    MessageBox.Show($"Tebrikler! 2. Seviyeyi {90 - kalanSure} saniyede tamamladınız!", "Oyun Bitti!");
                    
                }
            }
            else
            {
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
                MusicManager.Stop();
                KartlariDevreDisiBirak(false);
                MessageBox.Show("Süre doldu! Maalesef kaybettiniz.", "Oyun Bitti!");
            }
        }

        private void btnIpucu_Click(object sender, EventArgs e)
        {
            if (ipucuKullanildiSayisi >= 1)
            {
                MessageBox.Show("İpucu hakkınız bitti!", "Uyarı");
                return;
            }

            if (isIpucuAktif || timerKontrol.Enabled) return;

            ipucuKullanildiSayisi++;
            isIpucuAktif = true;
            KartlariDevreDisiBirak(false);

            // Açık olmayan kartları geçici olarak göster
            foreach (PictureBox kart in kartlar.Where(k => k.Visible && k.Image == backImage))
            {
                kart.Image = (Image)kart.Tag;
            }

            timerIpucu.Interval = 3000;
            timerIpucu.Start();
        }

        private void timerIpucu_Tick(object sender, EventArgs e)
        {
            timerIpucu.Stop();
            
            foreach (PictureBox kart in kartlar.Where(k => k.Visible))
            {
                kart.Image = backImage;
            }

            KartlariDevreDisiBirak(true);
            isIpucuAktif = false;
            ilkTiklananKart = null; 
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            MusicManager.Stop();
            this.Close();
        }

        private void MuzigiYukleVeBaslat()
        {
            try
            {
             
                using (System.IO.Stream resource = Properties.Resources.ResourceManager.GetStream("müzik"))
                {
                    MusicManager.Initialize(resource);
                }
            }
            catch (Exception ex)
            {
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

        private void Kart_MouseEnter(object sender, EventArgs e)
        {
            PictureBox kart = sender as PictureBox;
            if (kart != null && kart.Enabled)
            {
                kart.Size = new Size(kart.Width + 10, kart.Height + 10);
                kart.Location = new Point(kart.Location.X - 5, kart.Location.Y - 5);
                kart.BringToFront();
            }
        }

        private void Kart_MouseLeave(object sender, EventArgs e)
        {
            PictureBox kart = sender as PictureBox;
            if (kart != null && kart.Enabled)
            {
                kart.Size = new Size(150, 100);
                kart.Location = new Point(kart.Location.X + 5, kart.Location.Y + 5);
            }
        }
    }
}
