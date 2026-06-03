namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.grpImport = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnImport = new System.Windows.Forms.Button();
            this.grpfiles = new System.Windows.Forms.GroupBox();
            this.dgvFiles = new System.Windows.Forms.DataGridView();
            this.filename = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.filesize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.duration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sample_rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.channels = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bit_rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.lblTotalTime = new System.Windows.Forms.Label();
            this.lblCurrentTime = new System.Windows.Forms.Label();
            this.trackPosition = new System.Windows.Forms.TrackBar();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.picWaveForm = new System.Windows.Forms.PictureBox();
            this.grpProperties = new System.Windows.Forms.GroupBox();
            this.lblCodec = new System.Windows.Forms.Label();
            this.lblBitRate = new System.Windows.Forms.Label();
            this.lblChannels = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSampleRate = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblFileSize = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblFileName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.grpCompression = new System.Windows.Forms.GroupBox();
            this.lblProgress = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.button1 = new System.Windows.Forms.Button();
            this.btnBrowseFolder = new System.Windows.Forms.Button();
            this.txtOutputFolder = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbBitrate = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbFormat = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.grpImport.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grpfiles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).BeginInit();
            this.grpPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackPosition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picWaveForm)).BeginInit();
            this.grpProperties.SuspendLayout();
            this.grpCompression.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpImport
            // 
            this.grpImport.Controls.Add(this.panel1);
            this.grpImport.Controls.Add(this.btnImport);
            this.grpImport.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpImport.Location = new System.Drawing.Point(0, 0);
            this.grpImport.Name = "grpImport";
            this.grpImport.Size = new System.Drawing.Size(1182, 120);
            this.grpImport.TabIndex = 0;
            this.grpImport.TabStop = false;
            this.grpImport.Text = "Import Audio";
            // 
            // panel1
            // 
            this.panel1.AllowDrop = true;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(220, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(913, 62);
            this.panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.ImageLocation = "C:\\Users\\msi\\source\\repos\\WindowsFormsApp1\\WindowsFormsApp1\\bin\\upload.png";
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(349, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(40, 40);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(395, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Drag, Drop Audio Files Here";
            // 
            // btnImport
            // 
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(124)))), ((int)(((byte)(215)))));
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(32, 46);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(136, 40);
            this.btnImport.TabIndex = 0;
            this.btnImport.Text = "Import Audio";
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // grpfiles
            // 
            this.grpfiles.Controls.Add(this.dgvFiles);
            this.grpfiles.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpfiles.Location = new System.Drawing.Point(0, 120);
            this.grpfiles.Name = "grpfiles";
            this.grpfiles.Size = new System.Drawing.Size(1182, 74);
            this.grpfiles.TabIndex = 1;
            this.grpfiles.TabStop = false;
            this.grpfiles.Text = "Audio Files";
            // 
            // dgvFiles
            // 
            this.dgvFiles.BackgroundColor = System.Drawing.Color.White;
            this.dgvFiles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFiles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.filename,
            this.filesize,
            this.duration,
            this.sample_rate,
            this.channels,
            this.bit_rate,
            this.codec});
            this.dgvFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFiles.Location = new System.Drawing.Point(3, 18);
            this.dgvFiles.Name = "dgvFiles";
            this.dgvFiles.ReadOnly = true;
            this.dgvFiles.RowHeadersWidth = 51;
            this.dgvFiles.RowTemplate.Height = 24;
            this.dgvFiles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFiles.Size = new System.Drawing.Size(1176, 53);
            this.dgvFiles.TabIndex = 0;
            this.dgvFiles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFiles_CellContentClick);
            // 
            // filename
            // 
            this.filename.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.filename.HeaderText = "File Name";
            this.filename.MinimumWidth = 6;
            this.filename.Name = "filename";
            this.filename.ReadOnly = true;
            // 
            // filesize
            // 
            this.filesize.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.filesize.HeaderText = "File Size";
            this.filesize.MinimumWidth = 6;
            this.filesize.Name = "filesize";
            this.filesize.ReadOnly = true;
            // 
            // duration
            // 
            this.duration.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.duration.HeaderText = "Duration";
            this.duration.MinimumWidth = 6;
            this.duration.Name = "duration";
            this.duration.ReadOnly = true;
            // 
            // sample_rate
            // 
            this.sample_rate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.sample_rate.HeaderText = "Sample Rate";
            this.sample_rate.MinimumWidth = 6;
            this.sample_rate.Name = "sample_rate";
            this.sample_rate.ReadOnly = true;
            // 
            // channels
            // 
            this.channels.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.channels.HeaderText = "Channels";
            this.channels.MinimumWidth = 6;
            this.channels.Name = "channels";
            this.channels.ReadOnly = true;
            // 
            // bit_rate
            // 
            this.bit_rate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.bit_rate.HeaderText = "Bit Rate";
            this.bit_rate.MinimumWidth = 6;
            this.bit_rate.Name = "bit_rate";
            this.bit_rate.ReadOnly = true;
            // 
            // codec
            // 
            this.codec.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.codec.HeaderText = "Codec";
            this.codec.MinimumWidth = 6;
            this.codec.Name = "codec";
            this.codec.ReadOnly = true;
            // 
            // grpPreview
            // 
            this.grpPreview.Controls.Add(this.lblTotalTime);
            this.grpPreview.Controls.Add(this.lblCurrentTime);
            this.grpPreview.Controls.Add(this.trackPosition);
            this.grpPreview.Controls.Add(this.btnStop);
            this.grpPreview.Controls.Add(this.btnPause);
            this.grpPreview.Controls.Add(this.picWaveForm);
            this.grpPreview.Controls.Add(this.btnPlay);
            this.grpPreview.Location = new System.Drawing.Point(3, 200);
            this.grpPreview.Name = "grpPreview";
            this.grpPreview.Size = new System.Drawing.Size(487, 353);
            this.grpPreview.TabIndex = 2;
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Audio Preview";
            // 
            // lblTotalTime
            // 
            this.lblTotalTime.AutoSize = true;
            this.lblTotalTime.Location = new System.Drawing.Point(378, 256);
            this.lblTotalTime.Name = "lblTotalTime";
            this.lblTotalTime.Size = new System.Drawing.Size(31, 16);
            this.lblTotalTime.TabIndex = 6;
            this.lblTotalTime.Text = "2:23";
            // 
            // lblCurrentTime
            // 
            this.lblCurrentTime.AutoSize = true;
            this.lblCurrentTime.Location = new System.Drawing.Point(57, 256);
            this.lblCurrentTime.Name = "lblCurrentTime";
            this.lblCurrentTime.Size = new System.Drawing.Size(31, 16);
            this.lblCurrentTime.TabIndex = 5;
            this.lblCurrentTime.Text = "0:00";
            // 
            // trackPosition
            // 
            this.trackPosition.Location = new System.Drawing.Point(51, 216);
            this.trackPosition.Name = "trackPosition";
            this.trackPosition.Size = new System.Drawing.Size(358, 56);
            this.trackPosition.TabIndex = 4;
            this.trackPosition.Scroll += new System.EventHandler(this.trackPosition_Scroll);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(305, 177);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 33);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnPause
            // 
            this.btnPause.Location = new System.Drawing.Point(189, 177);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(75, 33);
            this.btnPause.TabIndex = 2;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.Location = new System.Drawing.Point(70, 177);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(75, 33);
            this.btnPlay.TabIndex = 1;
            this.btnPlay.Text = "Play";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // picWaveForm
            // 
            this.picWaveForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picWaveForm.Location = new System.Drawing.Point(29, 21);
            this.picWaveForm.Name = "picWaveForm";
            this.picWaveForm.Size = new System.Drawing.Size(400, 150);
            this.picWaveForm.TabIndex = 0;
            this.picWaveForm.TabStop = false;
            // 
            // grpProperties
            // 
            this.grpProperties.Controls.Add(this.lblCodec);
            this.grpProperties.Controls.Add(this.lblBitRate);
            this.grpProperties.Controls.Add(this.lblChannels);
            this.grpProperties.Controls.Add(this.label7);
            this.grpProperties.Controls.Add(this.label5);
            this.grpProperties.Controls.Add(this.label3);
            this.grpProperties.Controls.Add(this.lblSampleRate);
            this.grpProperties.Controls.Add(this.label8);
            this.grpProperties.Controls.Add(this.lblDuration);
            this.grpProperties.Controls.Add(this.label6);
            this.grpProperties.Controls.Add(this.lblFileSize);
            this.grpProperties.Controls.Add(this.label4);
            this.grpProperties.Controls.Add(this.lblFileName);
            this.grpProperties.Controls.Add(this.label2);
            this.grpProperties.Location = new System.Drawing.Point(486, 200);
            this.grpProperties.Name = "grpProperties";
            this.grpProperties.Size = new System.Drawing.Size(696, 353);
            this.grpProperties.TabIndex = 3;
            this.grpProperties.TabStop = false;
            this.grpProperties.Text = "File Properties";
            // 
            // lblCodec
            // 
            this.lblCodec.AutoSize = true;
            this.lblCodec.Location = new System.Drawing.Point(172, 210);
            this.lblCodec.Name = "lblCodec";
            this.lblCodec.Size = new System.Drawing.Size(51, 16);
            this.lblCodec.TabIndex = 13;
            this.lblCodec.Text = "label11";
            // 
            // lblBitRate
            // 
            this.lblBitRate.AutoSize = true;
            this.lblBitRate.Location = new System.Drawing.Point(172, 142);
            this.lblBitRate.Name = "lblBitRate";
            this.lblBitRate.Size = new System.Drawing.Size(51, 16);
            this.lblBitRate.TabIndex = 12;
            this.lblBitRate.Text = "label10";
            // 
            // lblChannels
            // 
            this.lblChannels.AutoSize = true;
            this.lblChannels.Location = new System.Drawing.Point(172, 69);
            this.lblChannels.Name = "lblChannels";
            this.lblChannels.Size = new System.Drawing.Size(44, 16);
            this.lblChannels.TabIndex = 11;
            this.lblChannels.Text = "label9";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(172, 177);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 16);
            this.label7.TabIndex = 10;
            this.label7.Text = "Codec:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(172, 114);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "Bit Rate:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(172, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Channels:";
            // 
            // lblSampleRate
            // 
            this.lblSampleRate.AutoSize = true;
            this.lblSampleRate.Location = new System.Drawing.Point(31, 288);
            this.lblSampleRate.Name = "lblSampleRate";
            this.lblSampleRate.Size = new System.Drawing.Size(44, 16);
            this.lblSampleRate.TabIndex = 7;
            this.lblSampleRate.Text = "label8";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(28, 256);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(89, 16);
            this.label8.TabIndex = 6;
            this.label8.Text = "Sample Rate:";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(31, 210);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(44, 16);
            this.lblDuration.TabIndex = 5;
            this.lblDuration.Text = "label7";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(28, 177);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 16);
            this.label6.TabIndex = 4;
            this.label6.Text = "Duration:";
            // 
            // lblFileSize
            // 
            this.lblFileSize.AutoSize = true;
            this.lblFileSize.Location = new System.Drawing.Point(27, 142);
            this.lblFileSize.Name = "lblFileSize";
            this.lblFileSize.Size = new System.Drawing.Size(44, 16);
            this.lblFileSize.TabIndex = 3;
            this.lblFileSize.Text = "label5";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 16);
            this.label4.TabIndex = 2;
            this.label4.Text = "File Size:";
            // 
            // lblFileName
            // 
            this.lblFileName.AutoSize = true;
            this.lblFileName.Location = new System.Drawing.Point(27, 69);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(44, 16);
            this.lblFileName.TabIndex = 1;
            this.lblFileName.Text = "label3";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "File Name:";
            // 
            // grpCompression
            // 
            this.grpCompression.Controls.Add(this.lblProgress);
            this.grpCompression.Controls.Add(this.label12);
            this.grpCompression.Controls.Add(this.progressBar1);
            this.grpCompression.Controls.Add(this.button1);
            this.grpCompression.Controls.Add(this.btnBrowseFolder);
            this.grpCompression.Controls.Add(this.txtOutputFolder);
            this.grpCompression.Controls.Add(this.label11);
            this.grpCompression.Controls.Add(this.cmbBitrate);
            this.grpCompression.Controls.Add(this.label10);
            this.grpCompression.Controls.Add(this.cmbFormat);
            this.grpCompression.Controls.Add(this.label9);
            this.grpCompression.Location = new System.Drawing.Point(3, 546);
            this.grpCompression.Name = "grpCompression";
            this.grpCompression.Size = new System.Drawing.Size(1176, 207);
            this.grpCompression.TabIndex = 4;
            this.grpCompression.TabStop = false;
            this.grpCompression.Text = "Compression Settings";
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new System.Drawing.Point(564, 182);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(33, 16);
            this.lblProgress.TabIndex = 10;
            this.lblProgress.Text = "68%";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(48, 117);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 16);
            this.label12.TabIndex = 9;
            this.label12.Text = "Progress";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(44, 149);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(1073, 23);
            this.progressBar1.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(136)))), ((int)(((byte)(216)))));
            this.button1.Location = new System.Drawing.Point(930, 58);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 50);
            this.button1.TabIndex = 7;
            this.button1.Text = "Compress Audio";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnBrowseFolder
            // 
            this.btnBrowseFolder.Location = new System.Drawing.Point(820, 64);
            this.btnBrowseFolder.Name = "btnBrowseFolder";
            this.btnBrowseFolder.Size = new System.Drawing.Size(75, 38);
            this.btnBrowseFolder.TabIndex = 6;
            this.btnBrowseFolder.Text = "Browse";
            this.btnBrowseFolder.UseVisualStyleBackColor = true;
            // 
            // txtOutputFolder
            // 
            this.txtOutputFolder.Location = new System.Drawing.Point(381, 72);
            this.txtOutputFolder.Name = "txtOutputFolder";
            this.txtOutputFolder.Size = new System.Drawing.Size(408, 22);
            this.txtOutputFolder.TabIndex = 5;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(435, 51);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(87, 16);
            this.label11.TabIndex = 4;
            this.label11.Text = "Output Folder";
            // 
            // cmbBitrate
            // 
            this.cmbBitrate.FormattingEnabled = true;
            this.cmbBitrate.Items.AddRange(new object[] {
            "64 kbps",
            "128 kbps",
            "192 kbps",
            "256 kbps",
            "320 kbps"});
            this.cmbBitrate.Location = new System.Drawing.Point(230, 70);
            this.cmbBitrate.Name = "cmbBitrate";
            this.cmbBitrate.Size = new System.Drawing.Size(121, 24);
            this.cmbBitrate.TabIndex = 3;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(263, 51);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(45, 16);
            this.label10.TabIndex = 2;
            this.label10.Text = "Bitrate";
            // 
            // cmbFormat
            // 
            this.cmbFormat.FormattingEnabled = true;
            this.cmbFormat.Items.AddRange(new object[] {
            "MP3",
            "AAC",
            "OGG",
            "WAV"});
            this.cmbFormat.Location = new System.Drawing.Point(44, 70);
            this.cmbFormat.Name = "cmbFormat";
            this.cmbFormat.Size = new System.Drawing.Size(121, 24);
            this.cmbFormat.TabIndex = 1;
            this.cmbFormat.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(57, 51);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(87, 16);
            this.label9.TabIndex = 0;
            this.label9.Text = "Ouput Format";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 753);
            this.Controls.Add(this.grpCompression);
            this.Controls.Add(this.grpProperties);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.grpfiles);
            this.Controls.Add(this.grpImport);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpImport.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grpfiles.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).EndInit();
            this.grpPreview.ResumeLayout(false);
            this.grpPreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackPosition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picWaveForm)).EndInit();
            this.grpProperties.ResumeLayout(false);
            this.grpProperties.PerformLayout();
            this.grpCompression.ResumeLayout(false);
            this.grpCompression.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpImport;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox grpfiles;
        private System.Windows.Forms.DataGridView dgvFiles;
        private System.Windows.Forms.DataGridViewTextBoxColumn filename;
        private System.Windows.Forms.DataGridViewTextBoxColumn filesize;
        private System.Windows.Forms.DataGridViewTextBoxColumn duration;
        private System.Windows.Forms.DataGridViewTextBoxColumn sample_rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn channels;
        private System.Windows.Forms.DataGridViewTextBoxColumn bit_rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn codec;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.PictureBox picWaveForm;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Label lblTotalTime;
        private System.Windows.Forms.Label lblCurrentTime;
        private System.Windows.Forms.TrackBar trackPosition;
        private System.Windows.Forms.GroupBox grpProperties;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblFileSize;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCodec;
        private System.Windows.Forms.Label lblBitRate;
        private System.Windows.Forms.Label lblChannels;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSampleRate;
        private System.Windows.Forms.GroupBox grpCompression;
        private System.Windows.Forms.ComboBox cmbFormat;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbBitrate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtOutputFolder;
        private System.Windows.Forms.Button btnBrowseFolder;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Timer timer1;
    }
}

