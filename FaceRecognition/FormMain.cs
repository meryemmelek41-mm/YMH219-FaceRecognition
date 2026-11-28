using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FaceRecognition
{
    public partial class FormMain : Form
    {
        private FaceDetectionService _detector;
        private FaceLabelService _labeler;

        public FormMain()
        {
            InitializeComponent();
            InitializeServices();
            WireEvents();
            LoadLabelsToList();
        }

        // ==================== Init ====================

        private void InitializeServices()
        {
            _detector = new FaceDetectionService();
            _detector.OnFrameCaptured += OnFrameCaptured;
            _detector.OnError         += (msg) => SafeInvoke(() => ShowError(msg));
            _detector.OnStateChanged  += (s)   => SafeInvoke(() => SetStatus(s));

            _labeler = new FaceLabelService();
            _labeler.OnLabelAdded += (msg) => SafeInvoke(() => SetStatus(msg));
            _labeler.OnError      += (msg) => SafeInvoke(() => ShowError(msg));
        }

        private void WireEvents()
        {
            btnStartCam.Click  += BtnStartCam_Click;
            btnStopCam.Click   += BtnStopCam_Click;
            btnSelectImg.Click += BtnSelectImg_Click;
            btnAddLabel.Click  += BtnAddLabel_Click;
            btnRemove.Click    += BtnRemove_Click;
            btnClear.Click     += (s, e) => lstDetections.Items.Clear();
            this.FormClosing   += (s, e) => _detector?.Dispose();
        }

        private void LoadLabelsToList()
        {
            lstLabels.Items.Clear();
            foreach (var lbl in _labeler.GetAllLabels())
                lstLabels.Items.Add(lbl);
        }

        // ==================== Camera ====================

        private void BtnStartCam_Click(object sender, EventArgs e)
        {
            _detector.StartCamera(0);
            btnStartCam.Enabled = false;
            btnStopCam.Enabled  = true;
            SetStatus("🎥 Kamera Açık — yüz aranıyor...");
        }

        private void BtnStopCam_Click(object sender, EventArgs e)
        {
            _detector.StopCamera();
            btnStartCam.Enabled = true;
            btnStopCam.Enabled  = false;
            pnlCamera.Image     = null;
            SetStatus("⬤ Hazır");
        }

        private void BtnSelectImg_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Görüntü Dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar|*.*",
                Title  = "Yüz Tespiti için Görüntü Seç"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                SetStatus("🔍 Görüntü analiz ediliyor...");
                var faces = _detector.DetectFacesFromFile(dlg.FileName);

                // Etiket ata
                foreach (var face in faces)
                    face.Label = _labeler.MatchFace(face);

                SetStatus($"✅ {faces.Count} yüz tespit edildi: {dlg.SafeFileName}");
            }
        }

        // ==================== Frame Callback ====================

        private void OnFrameCaptured(Bitmap frame, List<FaceDetectionModel> faces)
        {
            SafeInvoke(() =>
            {
                // Kameradan gelen bitmap'i göster
                var old = pnlCamera.Image;
                pnlCamera.Image = frame;
                old?.Dispose();

                // Tespit listesini güncelle
                foreach (var face in faces)
                {
                    face.Label = _labeler.MatchFace(face);
                    lstDetections.Items.Insert(0, face.ToString());
                    if (lstDetections.Items.Count > 100)
                        lstDetections.Items.RemoveAt(100);
                }

                if (faces.Count > 0)
                    SetStatus($"🟢 {faces.Count} yüz tespit edildi");
            });
        }

        // ==================== Labels ====================

        private void BtnAddLabel_Click(object sender, EventArgs e)
        {
            var name = txtPersonName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowError("Lütfen bir kişi adı girin.");
                return;
            }

            using var dlg = new OpenFileDialog
            {
                Filter = "Görüntü Dosyaları|*.jpg;*.jpeg;*.png;*.bmp",
                Title  = $"{name} için örnek fotoğraf seç"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (_labeler.AddLabel(name, dlg.FileName))
                {
                    LoadLabelsToList();
                    txtPersonName.Clear();
                }
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (lstLabels.SelectedItem == null) return;
            var label = lstLabels.SelectedItem.ToString()!;
            _labeler.RemoveLabel(label);
            LoadLabelsToList();
            SetStatus($"'{label}' etiketi kaldırıldı.");
        }

        // ==================== Helpers ====================

        private void SafeInvoke(Action action)
        {
            if (InvokeRequired) Invoke(action);
            else action();
        }

        private void SetStatus(string msg)
        {
            lblStatus.Text = msg;
            bool ok = msg.Contains("Hazır") || msg.Contains("✅") || msg.Contains("✓");
            lblStatus.ForeColor = ok ? Color.Green :
                                  msg.Contains("❌") || msg.Contains("Hata") ? Color.Red :
                                  Color.DodgerBlue;
        }

        private void ShowError(string msg) =>
            MessageBox.Show(msg, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
