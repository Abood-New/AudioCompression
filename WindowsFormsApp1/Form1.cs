//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Drawing.Imaging;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace WindowsFormsApp1
//{
//    public partial class Form1 : Form
//    {
//        private Bitmap colorMap;

//        public Form1()
//        {
//            InitializeComponent();
//        }
//    }
//}
using FFMpegCore;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private WaveOutEvent outputDevice;
        private AudioFileReader audioFile;
        private Bitmap waveformBitmap;
        private string currentFile;
        public Form1()
        {
            InitializeComponent();
        }


        private void dgvFiles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter =
                "Audio Files|*.mp3;*.wav;*.aac;*.flac;*.ogg";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadAudio(dialog.FileName);
                await ShowAudioProperties(dialog.FileName);
                DrawWaveform(dialog.FileName);
            }
        }

        private async void LoadAudio(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);

            using (var reader = new AudioFileReader(filePath))
            {
                string fileName = fileInfo.Name;

                double fileSizeMB =
                    fileInfo.Length / (1024.0 * 1024.0);

                TimeSpan duration =
                    reader.TotalTime;

                int sampleRate =
                    reader.WaveFormat.SampleRate;

                int channels =
                    reader.WaveFormat.Channels;

                var mediaInfo = await FFProbe.AnalyseAsync(filePath);

                var audioStream = mediaInfo.PrimaryAudioStream;

                dgvFiles.Rows.Clear();

                dgvFiles.Rows.Add(
                 fileName,
                 $"{fileSizeMB:F2} MB",
                 duration,
                 sampleRate,
                 channels,
                $"{audioStream.BitRate / 1000} kbps",
                audioStream.CodecName
                );
            }

            currentFile = filePath;

            if (audioFile != null)
                audioFile.Dispose();

            if (outputDevice != null)
                outputDevice.Dispose();

            audioFile = new AudioFileReader(filePath);

            outputDevice = new WaveOutEvent();

            outputDevice.Init(audioFile);

            lblTotalTime.Text =
                audioFile.TotalTime.ToString(@"mm\:ss");

            trackPosition.Minimum = 0;

            trackPosition.Maximum =
                (int)audioFile.TotalTime.TotalSeconds;

        }
        private async Task ShowAudioProperties(string filePath)
        {
            var mediaInfo = await FFProbe.AnalyseAsync(filePath);

            FileInfo fileInfo = new FileInfo(filePath);

            var audio = mediaInfo.PrimaryAudioStream;

            lblFileName.Text = fileInfo.Name;
            lblFileSize.Text = $"{fileInfo.Length / 1024.0 / 1024.0:F2} MB";
            lblDuration.Text = mediaInfo.Duration.ToString(@"mm\:ss");
            lblSampleRate.Text = $"{audio.SampleRateHz} Hz";
            lblChannels.Text = audio.Channels.ToString();
            lblBitRate.Text = $"{audio.BitRate / 1000} kbps";
            lblCodec.Text = audio.CodecName;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void PlayAudio(string path)
        {
            outputDevice = new WaveOutEvent();

            audioFile = new AudioFileReader(path);

            outputDevice.Init(audioFile);

            outputDevice.Play();
            timer1.Start();
        }
        private void DrawWaveform(string filePath)
        {
            int width = picWaveForm.Width;
            int height = picWaveForm.Height;

            Bitmap bmp = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                AudioFileReader reader = new AudioFileReader(filePath);

                float[] samples = new float[reader.Length / 4];
                int samplesRead = reader.Read(samples, 0, samples.Length);

                Pen pen = new Pen(Color.Blue, 1);

                int middle = height / 2;

                for (int x = 0; x < width; x++)
                {
                    int sampleIndex = x * samplesRead / width;

                    float sampleValue = Math.Abs(samples[sampleIndex]);

                    int lineHeight = (int)(sampleValue * middle);

                    g.DrawLine(
                        pen,
                        x,
                        middle - lineHeight,
                        x,
                        middle + lineHeight
                    );
                }
            }

            waveformBitmap = bmp;
            picWaveForm.Image = waveformBitmap;
        }

        private void UpdateWaveformPosition()
        {
            if (audioFile == null || waveformBitmap == null)
                return;

            Bitmap displayBitmap = new Bitmap(waveformBitmap);

            using (Graphics g = Graphics.FromImage(displayBitmap))
            {
                double progress =
                    audioFile.CurrentTime.TotalSeconds /
                    audioFile.TotalTime.TotalSeconds;

                int x =
                    (int)(progress * displayBitmap.Width);

                g.DrawLine(
                    Pens.Red,
                    x,
                    0,
                    x,
                    displayBitmap.Height);
            }
            var oldImage = picWaveForm.Image;

            picWaveForm.Image = displayBitmap;

            if (oldImage != waveformBitmap)
                oldImage?.Dispose();

            picWaveForm.Image = displayBitmap;
        }


        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (outputDevice == null)
                return;

            outputDevice.Play();

            timer1.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (outputDevice == null)
                return;

            outputDevice.Stop();

            audioFile.Position = 0;

            trackPosition.Value = 0;

            lblCurrentTime.Text = "00:00";

            timer1.Stop();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (outputDevice == null)
                return;

            outputDevice.Pause();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (audioFile == null)
                return;

            lblCurrentTime.Text = audioFile.CurrentTime.ToString(@"mm\:ss");

            UpdateWaveformPosition();
            int seconds =
        (int)audioFile.CurrentTime.TotalSeconds;

            if (seconds <= trackPosition.Maximum)
                trackPosition.Value = seconds;

            if (audioFile.CurrentTime >= audioFile.TotalTime)
            {
                timer1.Stop();
            }

        }

        private void trackPosition_Scroll(object sender, EventArgs e)
        {
            if (audioFile == null)
                return;

            audioFile.CurrentTime =
                TimeSpan.FromSeconds(
                    trackPosition.Value);
        }
    }
}