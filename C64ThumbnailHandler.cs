// Copyright (C) 2026 Ruben Rojas
// This file is part of C64 Windows Previewer and is licensed under GPLv3.
// Repository: https://github.com/brownyrojas/c64windowspreviewer

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using SharpShell.Attributes;
using SharpShell.SharpThumbnailHandler;
using System.IO;

namespace C64PreviewHandler
{
    [ComVisible(true)]
    // Include Koala extensions so Explorer will invoke our handler for .koa/.kla files
    [COMServerAssociation(AssociationType.ClassOfExtension, ".prg", ".bin", ".koa", ".kla")]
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

                // Detect Koala by canonical file sizes (10001 raw, 10003 with 2-byte load address)
                if (data.Length == 10001 || data.Length == 10003)
                {
                    fullImage = C64Renderer.RenderKoa(data);
                }
                else
                {
                    // Fallback to existing size-based heuristics
                    if (data.Length >= 15000)
                    {
                        fullImage = C64Renderer.RenderPrg(data);
                    }
                    else if (data.Length >= 10000)
                    {
                        fullImage = C64Renderer.RenderBin(data);
                    }
                }

                if (fullImage == null) return null;

                // Create the final thumbnail surface
                int thumbWidth = (int)width;
                int thumbHeight = (int)(fullImage.Height * ((float)width / fullImage.Width));
                Bitmap thumb = new Bitmap(thumbWidth, thumbHeight);

                using (Graphics g = Graphics.FromImage(thumb))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawImage(fullImage, 0, 0, thumbWidth, thumbHeight);

                    // 1. Setup Fonts and Colors
                    float fontSize = (float)(thumbHeight * 0.12);
                    Font f = new Font("Segoe UI", fontSize, FontStyle.Bold); // Bold, clean font
                    string label = "C64";
                    SizeF textSize = g.MeasureString(label, f);

                    // Commodore Rainbow Colors
                    Color[] rainbow = {
                                        Color.FromArgb(255, 32, 32),   // Red
                                        Color.FromArgb(255, 160, 32),  // Orange
                                        Color.FromArgb(255, 224, 32),  // Yellow
                                        Color.FromArgb(0, 160, 64),    // Green
                                        Color.FromArgb(32, 96, 255)    // Blue
                                    };

                    // 2. Calculate Layout positions
                    float margin = 5;
                    float stripeWidth = fontSize * 0.8f;
                    float stripeHeight = textSize.Height / rainbow.Length;

                    // Total width of the badge (Stripes + Gap + Text)
                    float badgeWidth = stripeWidth + 4 + textSize.Width;
                    float xStart = thumbWidth - badgeWidth - margin;
                    float yStart = thumbHeight - textSize.Height - margin;

                    // 3. Draw semi-transparent background plate for contrast
                    g.FillRectangle(new SolidBrush(Color.FromArgb(160, 0, 0, 0)),
                                    xStart - 4, yStart - 2, badgeWidth + 8, textSize.Height + 4);

                    // 4. Draw the Rainbow Stripes on the LEFT side of the text
                    for (int i = 0; i < rainbow.Length; i++)
                    {
                        using (Brush b = new SolidBrush(rainbow[i]))
                        {
                            g.FillRectangle(b, xStart, yStart + (i * stripeHeight), stripeWidth, stripeHeight);
                        }
                    }

                    // 5. Draw the "C64" Text
                    g.DrawString(label, f, Brushes.White, xStart + stripeWidth + 2, yStart);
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