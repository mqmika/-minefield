#nullable disable // C#'ın aşırı katı null kontrolünü kapatarak tüm hataları temizler

using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace GorselMayin
{
    public partial class Form1 : Form
    {
        // MP3 dosyalarını çalabilmek için Windows multimedya kütüphanesi
        [DllImport("winmm.dll")]
        private static extern long mciSendString(string lpstrCommand, StringBuilder lpstrReturnString, int uReturnLength, IntPtr hwndCallback);

        private const int Satir = 9;
        private const int Sutun = 9;
        private const int ToplamMayin = 10;

        private Button[,] butonlar = new Button[Satir, Sutun];
        private bool[,] mayinlar = new bool[Satir, Sutun];
        private int acilanKareSayisi = 0;
        
        private int skor = 0;
        private Label skorEtiketi;
        private PictureBox winResmi;

        public Form1()
        {
            this.Text = "Mayın Tarlası";
            
            // Tam ekran pencereli mod
            this.FormBorderStyle = FormBorderStyle.None; 
            this.WindowState = FormWindowState.Maximized; 
            this.BackColor = Color.FromArgb(20, 20, 20);

            ArayuzElemanlariniHazirla();
            EkranaButonlariDiz();
            MayinlariYerlestir();
        }

        private void ArayuzElemanlariniHazirla()
        {
            int ekranGenislik = Screen.PrimaryScreen.Bounds.Width;

            // Skor Tablosu
            skorEtiketi = new Label();
            skorEtiketi.Text = "SKOR: 0";
            skorEtiketi.Font = new Font("Segoe UI", 26, FontStyle.Bold); 
            skorEtiketi.ForeColor = Color.White;
            skorEtiketi.Top = 50;
            skorEtiketi.Width = 400;
            skorEtiketi.Left = (ekranGenislik - skorEtiketi.Width) / 2;
            skorEtiketi.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(skorEtiketi);

            // Win Görseli (Skor yazısının hemen sağında)
            winResmi = new PictureBox();
            winResmi.Width = 50;  
            winResmi.Height = 50;
            winResmi.Top = 50;
            winResmi.Left = skorEtiketi.Right - 50; 
            winResmi.SizeMode = PictureBoxSizeMode.StretchImage;
            winResmi.Visible = false; 

            string resimYolu = Path.Combine(Application.StartupPath, "assets", "win.png");
            if (File.Exists(resimYolu))
            {
                winResmi.Image = Image.FromFile(resimYolu);
            }
            this.Controls.Add(winResmi);

            // Oyundan Çıkış Butonu (Sağ Üstte)
            Button cikisButonu = new Button();
            cikisButonu.Text = "X";
            cikisButonu.Font = new Font("Arial", 14, FontStyle.Bold);
            cikisButonu.ForeColor = Color.White;
            cikisButonu.BackColor = Color.DarkRed;
            cikisButonu.FlatStyle = FlatStyle.Flat;
            cikisButonu.Width = 45;
            cikisButonu.Height = 45;
            cikisButonu.Left = ekranGenislik - 60;
            cikisButonu.Top = 15;
            cikisButonu.Click += (s, e) => Application.Exit();
            this.Controls.Add(cikisButonu);
        }

        private void EkranaButonlariDiz()
        {
            int ekranGenislik = Screen.PrimaryScreen.Bounds.Width;
            int ekranYukseklik = Screen.PrimaryScreen.Bounds.Height;

            int butonBoyutu = 80; 
            int baslangicX = (ekranGenislik - (Sutun * butonBoyutu)) / 2;
            int baslangicY = (ekranYukseklik - (Satir * butonBoyutu)) / 2 + 50; 

            for (int i = 0; i < Satir; i++)
            {
                for (int j = 0; j < Sutun; j++)
                {
                    Button yeniButon = new Button();
                    yeniButon.Width = butonBoyutu;
                    yeniButon.Height = butonBoyutu;
                    yeniButon.Left = baslangicX + (j * butonBoyutu);
                    yeniButon.Top = baslangicY + (i * butonBoyutu);
                    
                    yeniButon.BackColor = Color.FromArgb(45, 45, 45);
                    yeniButon.ForeColor = Color.White;
                    yeniButon.FlatStyle = FlatStyle.Flat;
                    yeniButon.FlatAppearance.BorderColor = Color.FromArgb(65, 65, 65);
                    yeniButon.FlatAppearance.BorderSize = 2;
                    yeniButon.Font = new Font("Segoe UI", 24, FontStyle.Bold);

                    yeniButon.Tag = new Point(i, j);
                    yeniButon.Click += ButonaTiklandiginda;

                    this.Controls.Add(yeniButon);
                    butonlar[i, j] = yeniButon;
                }
            }
        }

        private void MayinlariYerlestir()
        {
            Random rastgele = new Random();
            int yerlestirilenMayin = 0;

            while (yerlestirilenMayin < ToplamMayin)
            {
                int rSatir = rastgele.Next(0, Satir);
                int rSutun = rastgele.Next(0, Sutun);

                if (!mayinlar[rSatir, rSutun])
                {
                    mayinlar[rSatir, rSutun] = true;
                    yerlestirilenMayin++;
                }
            }
        }

        private void ButonaTiklandiginda(object sender, EventArgs e)
        {
            Button tiklanan = (Button)sender;
            Point koordinat = (Point)tiklanan.Tag;
            int x = koordinat.X;
            int y = koordinat.Y;

            if (mayinlar[x, y])
            {
                OyunBitti(false);
                return;
            }

            Mp3Cal();
            winResmi.Visible = true;

            KareyiAc(x, y);

            if (acilanKareSayisi == (Satir * Sutun) - ToplamMayin)
            {
                OyunBitti(true);
            }
        }

        private void KareyiAc(int x, int y)
        {
            if (x < 0 || x >= Satir || y < 0 || y >= Sutun || !butonlar[x, y].Enabled)
                return;

            butonlar[x, y].Enabled = false;
            butonlar[x, y].BackColor = Color.FromArgb(30, 35, 45);
            acilanKareSayisi++;

            skor += 10;
            skorEtiketi.Text = "SKOR: " + skor;

            int etraftakiMayinlar = EtraftakiMayinlariSay(x, y);

            if (etraftakiMayinlar > 0)
            {
                butonlar[x, y].Text = etraftakiMayinlar.ToString();
                
                if (etraftakiMayinlar == 1) butonlar[x, y].ForeColor = Color.Cyan;
                else if (etraftakiMayinlar == 2) butonlar[x, y].ForeColor = Color.Lime;
                else if (etraftakiMayinlar == 3) butonlar[x, y].ForeColor = Color.Yellow;
                else butonlar[x, y].ForeColor = Color.OrangeRed;
            }
            else
            {
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        KareyiAc(x + i, y + j);
                    }
                }
            }
        }

        private int EtraftakiMayinlariSay(int x, int y)
        {
            int sayac = 0;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    int yeniX = x + i;
                    int yeniY = y + j;

                    if (yeniX >= 0 && yeniX < Satir && yeniY >= 0 && yeniY < Sutun)
                    {
                        if (mayinlar[yeniX, yeniY]) sayac++;
                    }
                }
            }
            return sayac;
        }

        private void Mp3Cal()
        {
            try
            {
                string sesYolu = Path.Combine(Application.StartupPath, "assets", "win.mp3");
                if (File.Exists(sesYolu))
                {
                    mciSendString("close ses", null, 0, IntPtr.Zero);
                    mciSendString($"open \"{sesYolu}\" type mpegvideo alias ses", null, 0, IntPtr.Zero);
                    mciSendString("play ses", null, 0, IntPtr.Zero);
                }
            }
            catch { }
        }

        private void OyunBitti(bool kazandi_mi)
        {
            winResmi.Visible = false;
            mciSendString("close ses", null, 0, IntPtr.Zero);

            for (int i = 0; i < Satir; i++)
            {
                for (int j = 0; j < Sutun; j++)
                {
                    if (mayinlar[i, j])
                    {
                        butonlar[i, j].Text = "💣";
                        butonlar[i, j].BackColor = Color.Red;
                        butonlar[i, j].ForeColor = Color.Black;
                    }
                    butonlar[i, j].Enabled = false;
                }
            }

            if (kazandi_mi)
            {
                MessageBox.Show($"Tebrikler! Toplam {skor} puanla oyunu KAZANDIN! 🎉", "Oyun Bitti");
            }
            else
            {
                MessageBox.Show($"GÜM! Mayına bastın. Toplam Skorun: {skor} 💥", "Oyun Bitti");
            }
            
            Application.Restart();
        }
    }
}