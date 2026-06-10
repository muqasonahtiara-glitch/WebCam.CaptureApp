using AForge.Video;
using AForge.Video.DirectShow;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WebcamCaptureApp
{
    public partial class Form1 : Form
    {
        private FilterInfoCollection captureDevice;
        private VideoCaptureDevice videoSource;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            captureDevice = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo device in captureDevice)
                comboBoxWebcamList.Items.Add(device.Name);

            if (comboBoxWebcamList.Items.Count > 0)
                comboBoxWebcamList.SelectedIndex = 0;
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
                videoSource.Stop();

            videoSource = new VideoCaptureDevice(captureDevice[comboBoxWebcamList.SelectedIndex].MonikerString);
            videoSource.NewFrame += VideoSource_NewFrame;
            videoSource.Start();
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap bitmap = (Bitmap)eventArgs.Frame.Clone();
            // Cross-thread safe update
            if (pictureBox1.InvokeRequired)
                pictureBox1.Invoke(new Action(() => pictureBox1.Image = (Bitmap)bitmap.Clone()));
            else
                pictureBox1.Image = (Bitmap)bitmap.Clone();
        }

        private void buttonCapture_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox2.Image = (Bitmap)pictureBox1.Image.Clone();
                pictureBox3.Image = (Bitmap)pictureBox1.Image.Clone();
                pictureBox4.Image = (Bitmap)pictureBox1.Image.Clone();
            }
        }

        // Gray -> pictureBox2
        private void buttonGray_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image != null)
            {
                Bitmap original = new Bitmap(pictureBox2.Image);
                Grayscale grayFilter = new Grayscale(0.2125, 0.7154, 0.0721);
                pictureBox2.Image = grayFilter.Apply(original);
                original.Dispose();
            }
        }

        // Red -> pictureBox3
        private void buttonRed_Click(object sender, EventArgs e)
        {
            if (pictureBox3.Image != null)
            {
                Bitmap original = new Bitmap(pictureBox3.Image);
                Bitmap redImage = new Bitmap(original.Width, original.Height);
                for (int y = 0; y < original.Height; y++)
                {
                    for (int x = 0; x < original.Width; x++)
                    {
                        Color pixel = original.GetPixel(x, y);
                        Color newPixel = Color.FromArgb(pixel.A, pixel.R, 0, 0);
                        redImage.SetPixel(x, y, newPixel);
                    }
                }
                pictureBox3.Image = redImage;
                original.Dispose();
            }
        }

        // Brightness -> pictureBox4
        private void buttonBrightness4_Click(object sender, EventArgs e)
        {
            if (pictureBox4.Image != null)
            {
                Bitmap original = new Bitmap(pictureBox4.Image);
                BrightnessCorrection brightFilter = new BrightnessCorrection(50);
                pictureBox4.Image = brightFilter.Apply(original);
                original.Dispose();
            }
        }

        private void buttonSaveImage_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "JPEG Image|*.jpg|Bitmap Image|*.bmp|PNG Image|*.png";
                if (sfd.ShowDialog() == DialogResult.OK)
                    pictureBox1.Image.Save(sfd.FileName);
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            StopVideo(); // Pastikan video berhenti
            this.Close(); // Tutup form
        }

        private void StopVideo()
        {
            if (videoSource != null)
            {
                if (videoSource.IsRunning)
                {
                    videoSource.SignalToStop();
                    videoSource.WaitForStop();
                }
                videoSource = null;
            }
        }

        // Menangani saat form ditutup dengan tombol X
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopVideo();
            base.OnFormClosing(e);
        }
    }
}
