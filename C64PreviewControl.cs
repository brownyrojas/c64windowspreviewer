// Copyright (C) 2026 Ruben Rojas
// This file is part of C64 Windows Previewer and is licensed under GPLv3.
// Repository: https://github.com/brownyrojas/c64windowspreviewer

using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SharpShell.SharpPreviewHandler;

namespace C64PreviewHandler
{
    // We inherit from PreviewHandlerControl, which works with SharpShell.
    public class C64PreviewControl : PreviewHandlerControl
    {
        // We declare the PictureBox here so we can access it later
        private PictureBox pb;

        public C64PreviewControl()
        {
            // REMOVED: InitializeComponent(); 
            // Reason: If you didn't create a .Designer.cs file, this method doesn't exist.
            // We will build the UI manually below.

            // 1. Initialize the PictureBox
            pb = new PictureBox();

            // 2. Set the Background Color on the PictureBox itself (Fixes your logic error)
            pb.BackColor = Color.FromArgb(20, 20, 20);

            // 3. Configure Docking and Sizing
            pb.Dock = DockStyle.Fill;
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Name = "pictureBox1";

            // 4. Add it to the PreviewHandlerControl's controls
            this.Controls.Add(pb);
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
                else if (ext == ".koa" || ext == ".kla")
                {
                    // Koala Painter files
                    bmp = C64Renderer.RenderKoa(data);
                }
                else
                {
                    // Fallback: some streams or files may lack extensions; try Koala size detection
                    if (data.Length == 10001 || data.Length == 10003)
                        bmp = C64Renderer.RenderKoa(data);
                }

                if (bmp != null)
                {
                    // Clean up old image if one exists to free memory
                    if (pb.Image != null)
                    {
                        var old = pb.Image;
                        pb.Image = null;
                        old.Dispose();
                    }

                    pb.Image = bmp;
                }
            }
            catch (Exception)
            {
                // If something breaks (e.g. file lock), we just show a blank/black screen
                // rather than crashing Explorer.
            }
        }
    }
}