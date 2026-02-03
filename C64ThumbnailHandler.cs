using System;
using System.Drawing;
using System.Runtime.InteropServices;
using SharpShell.Attributes;
using SharpShell.SharpThumbnailHandler;
using System.IO;

namespace C64PreviewHandler
{
    [ComVisible(true)]
    [COMServerAssociation(AssociationType.ClassOfExtension, ".prg", ".bin")]
    [Guid("065795D5-E60B-4A50-9D93-5CA9BDFAC7B6")]
    public class C64ThumbnailHandler : SharpThumbnailHandler
    {
        protected override Bitmap GetThumbnailImage(uint width)
        {
            try
            {
                // Safety check: Ensure the stream provided by Windows exists
                if (SelectedItemStream == null) return null;

                byte[] data;
                using (var ms = new MemoryStream())
                {
                    SelectedItemStream.CopyTo(ms);
                    data = ms.ToArray();
                }

                if (data.Length < 2) return null;

                Bitmap fullImage = null;

                // C64 Logic: 
                // A .prg file is typically 15146 bytes (for Koala) 
                // A .bin file is typically 10004 bytes.
                // We use your existing renderer logic.
                if (data.Length >= 15000)
                {
                    fullImage = C64Renderer.RenderPrg(data);
                }
                else if (data.Length >= 10000)
                {
                    fullImage = C64Renderer.RenderBin(data);
                }

                if (fullImage == null) return null;

                // Create the final thumbnail surface
                int thumbWidth = (int)width;
                int thumbHeight = (int)(fullImage.Height * ((float)width / fullImage.Width));
                Bitmap thumb = new Bitmap(thumbWidth, thumbHeight);

                using (Graphics g = Graphics.FromImage(thumb))
                {
                    // Draw the C64 image
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                    g.DrawImage(fullImage, 0, 0, thumbWidth, thumbHeight);

                    // Draw a small "C64" label in the bottom-right corner
                    string label = "C64";
                    Font f = new Font("Arial", (float)(thumbHeight * 0.15), FontStyle.Bold); // Scalable font size
                    SizeF textSize = g.MeasureString(label, f);

                    // Draw a semi-transparent dark box behind the text for readability
                    g.FillRectangle(new SolidBrush(Color.FromArgb(180, 0, 0, 0)),
                                    thumbWidth - textSize.Width - 5,
                                    thumbHeight - textSize.Height - 5,
                                    textSize.Width + 5,
                                    textSize.Height + 5);

                    g.DrawString(label, f, Brushes.White, thumbWidth - textSize.Width - 2, thumbHeight - textSize.Height - 2);
                }

                return thumb;
            }
            catch
            {
                // Fallback to default Windows icon on failure
                return null;
            }
        }
    }
}