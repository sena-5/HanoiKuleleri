using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HanoiKuleleri3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Label suruklenenDisk = null;
        private Point fareBaslangicKonumu;   
        private Point orijinalKonum;         
        private Panel baslangicKulesi;        

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 3; i <= 8; i++)
                cmbDiskSayisi.Items.Add(i);

            cmbDiskSayisi.SelectedIndex = 0;
        }
        private void cmbDiskSayisi_SelectedIndexChanged(object sender, EventArgs e)
        {
            int diskSayisi = Convert.ToInt32(cmbDiskSayisi.SelectedItem);
            DiskleriOlustur(diskSayisi);  
        }

        private void DirekleriEkle()
        {
            foreach (Panel kule in new[] { panelKule1, panelKule2, panelKule3 })
            {
                // Önceden eklenmiş direkler temizlenir
                var eskiDirekler = kule.Controls.OfType<Panel>()
                                    .Where(p => p.Tag != null && p.Tag.ToString() == "Direk").ToList();
                foreach (var direk in eskiDirekler)
                    kule.Controls.Remove(direk);

                // Yeni bir direk paneli 
                Panel direkPanel = new Panel();
                direkPanel.Width = 9;
                direkPanel.Height = 180;
                direkPanel.BackColor = Color.DarkGray;
                direkPanel.Tag = "Direk"; // Diğer panellerden ayırmak için etiket

                direkPanel.Left = (kule.Width - direkPanel.Width) / 2;
                direkPanel.Top = kule.Height - direkPanel.Height;

                kule.Controls.Add(direkPanel);
                direkPanel.SendToBack();
            }
        }

        private List<Label> diskler = new List<Label>(); 
        private int hamleSayisi = 0;                     
        private void DiskleriOlustur(int diskSayisi)
        {
            panelKule1.Controls.Clear();
            panelKule2.Controls.Clear();
            panelKule3.Controls.Clear();
            diskler.Clear();
            hamleSayisi = 0;

            int diskYukseklik = 20;
            int panelGenislik = panelKule1.Width;
            int maxDiskGenislik = panelGenislik - 20;

            for (int i = diskSayisi; i >= 1; i--)
            {
                Label lbl = new Label();
                lbl.Height = diskYukseklik;
                lbl.Width = maxDiskGenislik * i / diskSayisi;
                lbl.BackColor = Color.HotPink;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.Tag = i; // Diskin büyüklüğünü etiket olarak saklıyoruz
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Top = panelKule1.Height - diskYukseklik * (diskSayisi - i + 1);
                lbl.Left = (panelGenislik - lbl.Width) / 2;

                // Sürükle bırak işlemleri için olaylar tanımlanıyor
                lbl.MouseDown += Disk_MouseDown;
                lbl.MouseMove += Disk_MouseMove;
                lbl.MouseUp += Disk_MouseUp;

                diskler.Add(lbl);
                panelKule1.Controls.Add(lbl);
                lbl.BringToFront(); 
            }

            DirekleriEkle();
        }

        // Kullanıcı fareyle diske bastığında çalışır
        private void Disk_MouseDown(object sender, MouseEventArgs e)
        {
            Label disk = sender as Label;
            Panel parent = disk.Parent as Panel;

            // Sadece en üstteki disk sürüklenebilir
            var enUsttekiDisk = parent.Controls
                                     .OfType<Label>()
                                     .OrderBy(d => d.Top)
                                     .First();

            if (enUsttekiDisk != disk)
                return;

            // Disk seçiliyor ve sürüklemeye hazırlanılıyor
            suruklenenDisk = disk;
            fareBaslangicKonumu = e.Location;
            orijinalKonum = disk.Location;
            baslangicKulesi = parent;

            disk.BackColor = Color.BlueViolet; 
        }

        // Fare hareket ettikçe disk de hareket eder
        private void Disk_MouseMove(object sender, MouseEventArgs e)
        {
            if (suruklenenDisk != null && e.Button == MouseButtons.Left)
            {
                Point yeniKonum = suruklenenDisk.Location;
                yeniKonum.X += e.X - fareBaslangicKonumu.X;
                yeniKonum.Y += e.Y - fareBaslangicKonumu.Y;
                suruklenenDisk.Location = yeniKonum;
            }
        }

        // Fare bırakıldığında çalışır, disk bırakılır
        private void Disk_MouseUp(object sender, MouseEventArgs e)
        {
            if (suruklenenDisk == null) return;

            // Diskin bırakıldığı kuleyi tespit et
            Panel hedefKule = null;
            foreach (Panel kule in new[] { panelKule1, panelKule2, panelKule3 })
            {
                if (kule.Bounds.Contains(PointToClient(Cursor.Position)))
                {
                    hedefKule = kule;
                    break;
                }
            }

            if (hedefKule != null)
            {
                if (GecerliHamleMi(suruklenenDisk, hedefKule))
                {
                    suruklenenDisk.Parent.Controls.Remove(suruklenenDisk);
                    hedefKule.Controls.Add(suruklenenDisk);
                    suruklenenDisk.BringToFront(); 

                    int diskYukseklik = suruklenenDisk.Height;
                    int diskSayisi = hedefKule.Controls.OfType<Label>().Count();
                    int yeniTop = hedefKule.Height - (diskSayisi * diskYukseklik);
                    suruklenenDisk.Left = (hedefKule.Width - suruklenenDisk.Width) / 2;
                    suruklenenDisk.Top = yeniTop;

                    hamleSayisi++; 
                    lblHamleSayisi.Text = $"Hamle: {hamleSayisi}";

                    KontrolEtOyunBittiMi(); 
                }
                else
                {
                    MessageBox.Show("Bu işlemi yapamazsınız!", "Geçersiz Hamle", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    suruklenenDisk.Location = orijinalKonum;
                    baslangicKulesi.Controls.Add(suruklenenDisk);
                    suruklenenDisk.BringToFront(); 
                }
            }
            else
            {
                // Kuleye bırakılmadıysa diski geri gönder
                suruklenenDisk.Location = orijinalKonum;
                baslangicKulesi.Controls.Add(suruklenenDisk);
            }

            suruklenenDisk.BackColor = Color.HotPink; 
            suruklenenDisk = null; // Disk seçimi biter
        }

        // Hamle geçerli mi kontrol eder (kural: küçük disk büyük diskin üstüne konabilir)
        private bool GecerliHamleMi(Label disk, Panel hedefKule)
        {
            var labelDiskler = hedefKule.Controls.OfType<Label>().ToList();
            if (labelDiskler.Count == 0) return true;

            Label usttekiDisk = labelDiskler.OrderBy(d => d.Top).FirstOrDefault();
            if (usttekiDisk == null) return false;

            int mevcut = Convert.ToInt32(disk.Tag);
            int ustteki = Convert.ToInt32(usttekiDisk.Tag);

            return mevcut < ustteki;
        }
        // Oyun tamamlanınca tebrik mesajı gösterilir
        private void KontrolEtOyunBittiMi()
        {
            int toplamDisk = Convert.ToInt32(cmbDiskSayisi.SelectedItem);

            // 3. kuledeki disk sayısı toplamla aynı mı?
            var diskler = panelKule3.Controls.OfType<Label>().ToList();
            if (diskler.Count != toplamDisk) return;

            // Diskleri yukarıdan aşağıya sırala
            var siraliBoylar = diskler
                .OrderBy(d => d.Top)
                .Select(d => Convert.ToInt32(d.Tag))
                .ToList();

            // Sıralama küçükten büyüğe mi kontrol et
            for (int i = 0; i < siraliBoylar.Count - 1; i++)
            {
                if (siraliBoylar[i] >= siraliBoylar[i + 1])
                    return; // Sıra bozuksa oyun tamamlanmamıştır
            }

            // Oyun başarıyla tamamlandıysa mesaj ver
            MessageBox.Show("Tebrikler! Oyunu başarıyla tamamladınız.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Bu buton kullanılmıyor ama istersek sonradan ekleyebiliriz
        private void btnBaslat_Click_1(object sender, EventArgs e)
        {
            int diskSayisi = Convert.ToInt32(cmbDiskSayisi.SelectedItem);
            DiskleriOlustur(diskSayisi);
        }
    }
}
