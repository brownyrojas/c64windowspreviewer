using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace C64PreviewHandler
{
    public partial class C64PreviewControl : UserControl
    {
        public C64PreviewControl()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(20, 20, 20); // Dark background
        }

        public void LoadFile(string filePath)
        {
            try
            {
                byte[] data = File.ReadAllBytes(filePath);
                string ext = Path.GetExtension(filePath).ToLower();

                Bitmap bmp = null;

                if (ext == ".prg")
                {
                    bmp = C64Renderer.RenderPrg(data);
                }
                else if (ext == ".bin")
                {
                    bmp = C64Renderer.RenderBin(data);
                }

                if (bmp != null)
                {
                    if (pictureBox1.Image != null) pictureBox1.Image.Dispose();
                    pictureBox1.Image = bmp;
                }
            }
            catch (Exception ex)
            {
                // Optionally render text exception
            }
        }
    }
}