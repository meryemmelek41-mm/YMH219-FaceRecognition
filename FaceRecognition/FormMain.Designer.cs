namespace FaceRecognition
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ---- declare ----
            this.pnlCamera    = new System.Windows.Forms.PictureBox();
            this.pnlSide      = new System.Windows.Forms.Panel();
            this.lblTitle     = new System.Windows.Forms.Label();
            this.grpCamera    = new System.Windows.Forms.GroupBox();
            this.btnStartCam  = new System.Windows.Forms.Button();
            this.btnStopCam   = new System.Windows.Forms.Button();
            this.btnSelectImg = new System.Windows.Forms.Button();
            this.grpLabels    = new System.Windows.Forms.GroupBox();
            this.lblPerson    = new System.Windows.Forms.Label();
            this.txtPersonName= new System.Windows.Forms.TextBox();
            this.btnAddLabel  = new System.Windows.Forms.Button();
            this.lstLabels    = new System.Windows.Forms.ListBox();
            this.btnRemove    = new System.Windows.Forms.Button();
            this.grpDetections= new System.Windows.Forms.GroupBox();
            this.lstDetections= new System.Windows.Forms.ListBox();
            this.btnClear     = new System.Windows.Forms.Button();
            this.lblStatus    = new System.Windows.Forms.Label();
            this.pnlStatusBar = new System.Windows.Forms.Panel();
            this.lblInfo      = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.pnlCamera)).BeginInit();
            this.SuspendLayout();

            // ===== Camera PictureBox =====
            this.pnlCamera.BackColor = System.Drawing.Color.Black;
            this.pnlCamera.Location  = new System.Drawing.Point(12, 12);
            this.pnlCamera.Name      = "pnlCamera";
            this.pnlCamera.Size      = new System.Drawing.Size(620, 465);
            this.pnlCamera.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pnlCamera.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // ===== Side Panel =====
            this.pnlSide.Location = new System.Drawing.Point(644, 12);
            this.pnlSide.Name     = "pnlSide";
            this.pnlSide.Size     = new System.Drawing.Size(290, 465);

            // --- Title ---
            this.lblTitle.Text     = "🎭 Yüz Tanıma";
            this.lblTitle.Font     = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor= System.Drawing.Color.FromArgb(63, 81, 181);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Size     = new System.Drawing.Size(290, 35);

            // --- Camera GroupBox ---
            this.grpCamera.Text     = "Kamera / Görüntü";
            this.grpCamera.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpCamera.Location = new System.Drawing.Point(0, 42);
            this.grpCamera.Size     = new System.Drawing.Size(290, 115);

            this.btnStartCam.Text      = "▶ Kamera Başlat";
            this.btnStartCam.Location  = new System.Drawing.Point(10, 25);
            this.btnStartCam.Size      = new System.Drawing.Size(130, 36);
            this.btnStartCam.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStartCam.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnStartCam.ForeColor = System.Drawing.Color.White;
            this.btnStartCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartCam.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.btnStopCam.Text      = "⏹ Kamera Durdur";
            this.btnStopCam.Location  = new System.Drawing.Point(150, 25);
            this.btnStopCam.Size      = new System.Drawing.Size(130, 36);
            this.btnStopCam.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnStopCam.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnStopCam.ForeColor = System.Drawing.Color.White;
            this.btnStopCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopCam.Enabled   = false;
            this.btnStopCam.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.btnSelectImg.Text      = "🖼️ Görüntü Seç (Dosya)";
            this.btnSelectImg.Location  = new System.Drawing.Point(10, 70);
            this.btnSelectImg.Size      = new System.Drawing.Size(270, 36);
            this.btnSelectImg.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSelectImg.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.btnSelectImg.ForeColor = System.Drawing.Color.White;
            this.btnSelectImg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectImg.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.grpCamera.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnStartCam, this.btnStopCam, this.btnSelectImg
            });

            // --- Labels GroupBox ---
            this.grpLabels.Text     = "Kişi Etiketleri";
            this.grpLabels.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpLabels.Location = new System.Drawing.Point(0, 165);
            this.grpLabels.Size     = new System.Drawing.Size(290, 160);

            this.lblPerson.Text     = "Kişi Adı:";
            this.lblPerson.Location = new System.Drawing.Point(10, 25);
            this.lblPerson.Size     = new System.Drawing.Size(65, 22);
            this.lblPerson.Font     = new System.Drawing.Font("Segoe UI", 9F);

            this.txtPersonName.Location    = new System.Drawing.Point(78, 23);
            this.txtPersonName.Size        = new System.Drawing.Size(140, 23);
            this.txtPersonName.Font        = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPersonName.PlaceholderText = "örn. Ali";

            this.btnAddLabel.Text      = "+ Ekle";
            this.btnAddLabel.Location  = new System.Drawing.Point(225, 22);
            this.btnAddLabel.Size      = new System.Drawing.Size(55, 25);
            this.btnAddLabel.Font      = new System.Drawing.Font("Segoe UI", 8F);
            this.btnAddLabel.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.btnAddLabel.ForeColor = System.Drawing.Color.White;
            this.btnAddLabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddLabel.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.lstLabels.Location        = new System.Drawing.Point(10, 55);
            this.lstLabels.Size            = new System.Drawing.Size(200, 90);
            this.lstLabels.Font            = new System.Drawing.Font("Segoe UI", 9F);
            this.lstLabels.BorderStyle     = System.Windows.Forms.BorderStyle.FixedSingle;

            this.btnRemove.Text      = "🗑";
            this.btnRemove.Location  = new System.Drawing.Point(218, 55);
            this.btnRemove.Size      = new System.Drawing.Size(62, 35);
            this.btnRemove.Font      = new System.Drawing.Font("Segoe UI", 11F);
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.grpLabels.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPerson, this.txtPersonName, this.btnAddLabel,
                this.lstLabels, this.btnRemove
            });

            // --- Detections GroupBox ---
            this.grpDetections.Text     = "Tespit Geçmişi";
            this.grpDetections.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDetections.Location = new System.Drawing.Point(0, 335);
            this.grpDetections.Size     = new System.Drawing.Size(290, 130);

            this.lstDetections.Location    = new System.Drawing.Point(10, 22);
            this.lstDetections.Size        = new System.Drawing.Size(270, 70);
            this.lstDetections.Font        = new System.Drawing.Font("Consolas", 7.5F);
            this.lstDetections.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstDetections.HorizontalScrollbar = true;

            this.btnClear.Text      = "🗑 Temizle";
            this.btnClear.Location  = new System.Drawing.Point(10, 97);
            this.btnClear.Size      = new System.Drawing.Size(120, 28);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClear.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.grpDetections.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lstDetections, this.btnClear
            });

            // --- Status ---
            this.lblStatus.Text      = "⬤ Hazır";
            this.lblStatus.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Green;
            this.lblStatus.Location  = new System.Drawing.Point(0, 470);
            this.lblStatus.Size      = new System.Drawing.Size(290, 22);

            this.pnlSide.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.grpCamera, this.grpLabels, this.grpDetections, this.lblStatus
            });

            // ===== Status Bar =====
            this.pnlStatusBar.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.pnlStatusBar.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatusBar.Height    = 28;

            this.lblInfo.Text      = "  YMH219 FaceRecognition — Meryem Melek Şimşek | 250541017";
            this.lblInfo.ForeColor = System.Drawing.Color.White;
            this.lblInfo.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInfo.Location  = new System.Drawing.Point(0, 5);
            this.lblInfo.Size      = new System.Drawing.Size(700, 18);
            this.pnlStatusBar.Controls.Add(this.lblInfo);

            // ===== Form =====
            this.ClientSize  = new System.Drawing.Size(948, 530);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.pnlCamera, this.pnlSide, this.pnlStatusBar
            });
            this.Name         = "FormMain";
            this.Text         = "YMH219 - Yüz Tanıma | OpenCV | Meryem Melek Şimşek";
            this.StartPosition= System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor    = System.Drawing.Color.WhiteSmoke;
            this.MinimumSize  = new System.Drawing.Size(960, 570);

            ((System.ComponentModel.ISupportInitialize)(this.pnlCamera)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox   pnlCamera;
        private System.Windows.Forms.Panel        pnlSide;
        private System.Windows.Forms.Label        lblTitle;
        private System.Windows.Forms.GroupBox     grpCamera;
        private System.Windows.Forms.Button       btnStartCam;
        private System.Windows.Forms.Button       btnStopCam;
        private System.Windows.Forms.Button       btnSelectImg;
        private System.Windows.Forms.GroupBox     grpLabels;
        private System.Windows.Forms.Label        lblPerson;
        private System.Windows.Forms.TextBox      txtPersonName;
        private System.Windows.Forms.Button       btnAddLabel;
        private System.Windows.Forms.ListBox      lstLabels;
        private System.Windows.Forms.Button       btnRemove;
        private System.Windows.Forms.GroupBox     grpDetections;
        private System.Windows.Forms.ListBox      lstDetections;
        private System.Windows.Forms.Button       btnClear;
        private System.Windows.Forms.Label        lblStatus;
        private System.Windows.Forms.Panel        pnlStatusBar;
        private System.Windows.Forms.Label        lblInfo;
    }
}
