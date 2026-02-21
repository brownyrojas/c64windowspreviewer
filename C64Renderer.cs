// Copyright (C) 2026 Ruben Rojas
// This file is part of C64 Windows Previewer and is licensed under GPLv3.
// Repository: https://github.com/brownyrojas/c64windowspreviewer

using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace C64PreviewHandler
{
    public static class C64Renderer
    {
        // Helper to slice arrays safely on older .NET versions
        private static byte[] GetChunk(byte[] source, int offset, int length)
        {
            byte[] chunk = new byte[length];
            Array.Copy(source, offset, chunk, 0, length);
            return chunk;
        }

        public static Bitmap RenderPrg(byte[] data)
        {
            int offset = 2; // Skip Load Address

            if (data.Length < 15146) return CreateErrorBitmap("Invalid PRG Size");

            // FIX 2: Use GetChunk instead of ArraySegment to avoid indexing errors
            var colram = GetChunk(data, offset, 1000); offset += 1000;
            var scr1 = GetChunk(data, offset, 1000); offset += 1000;
            var colorBlock = GetChunk(data, offset, 24); offset += 24;
            var spritemap = GetChunk(data, offset, 5120); offset += 5120;
            var bitmap = GetChunk(data, offset, 8000);

            byte bg = colorBlock[0];
            byte mc1 = colorBlock[4];
            byte mc2 = colorBlock[5];
            byte[] sprColors = new byte[8];
            for (int i = 0; i < 8; i++) sprColors[i] = colorBlock[6 + i];
            byte[] commonColors = { bg, mc1, mc2 };

            Bitmap finalImg = new Bitmap(320, 200);
            BitmapData bmpData = finalImg.LockBits(new Rectangle(0, 0, 320, 200), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            int bitmapReadPtr = 0;

            unsafe
            {
                byte* ptr = (byte*)bmpData.Scan0;

                for (int yb = 0; yb < 25; yb++)
                {
                    for (int xb = 0; xb < 40; xb++)
                    {
                        int blockIdx = yb * 40 + xb;
                        int sVal = scr1[blockIdx];
                        int cVal = colram[blockIdx];

                        Color[] blockPals = new Color[] {
                            C64Palette.Pepto[commonColors[0] & 0xF],
                            C64Palette.Pepto[(sVal >> 4) & 0xF],
                            C64Palette.Pepto[sVal & 0xF],
                            C64Palette.Pepto[cVal & 0xF]
                        };

                        for (int y = 0; y < 8; y++)
                        {
                            byte bByte = bitmap[bitmapReadPtr++];
                            for (int p = 0; p < 4; p++)
                            {
                                int shift = (3 - p) * 2;
                                int pixelBits = (bByte >> shift) & 3;
                                Color c = blockPals[pixelBits];

                                int px = (xb * 4 + p) * 2;
                                int py = yb * 8 + y;

                                SetPixelUnsafe(ptr, px, py, c);
                                SetPixelUnsafe(ptr, px + 1, py, c);
                            }
                        }
                    }
                }

                // Sprites
                Color sprMC1 = C64Palette.Pepto[commonColors[1] & 0xF];
                Color sprMC2 = C64Palette.Pepto[commonColors[2] & 0xF];

                for (int sy = 0; sy < 10; sy++)
                {
                    for (int sx = 0; sx < 8; sx++)
                    {
                        int sIdx = sy * 8 + sx;
                        Color sColor = C64Palette.Pepto[sprColors[sx] & 0xF];
                        int baseX = 64 + sx * 24;
                        int baseY = sy * 21;
                        if (sy >= 5) baseY -= 1;

                        for (int r = 0; r < 21; r++)
                        {
                            int py = baseY + r;
                            if (py >= 200 || py < 0) continue;

                            int dataRow = (sy >= 5 && r == 0) ? 20 : (sy >= 5 ? r - 1 : r);

                            for (int b = 0; b < 3; b++)
                            {
                                byte sByte = spritemap[sIdx * 64 + dataRow * 3 + b];
                                for (int p = 0; p < 4; p++)
                                {
                                    // FIX 3: Renamed variable to 'spriteBits' to avoid collision
                                    int spriteBits = (sByte >> ((3 - p) * 2)) & 3;
                                    if (spriteBits == 0) continue;

                                    Color col = (spriteBits == 1) ? sprMC1 : (spriteBits == 3) ? sprMC2 : sColor;
                                    int px = baseX + (b * 4 + p) * 2;

                                    if (px < 320)
                                    {
                                        SetPixelUnsafe(ptr, px, py, col);
                                        SetPixelUnsafe(ptr, px + 1, py, col);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            finalImg.UnlockBits(bmpData);
            return finalImg;
        }

        // Koala Painter (.koa / .kla) renderer
        // Koala canonical sizes: 8000 (bitmap) + 1000 (screen) + 1000 (color) + 1 (bg) = 10001 bytes
        // Some files include a 2-byte load address (PRG wrapper) -> 10003 bytes
        public static Bitmap RenderKoa(byte[] data)
        {
            if (data.Length != 10001 && data.Length != 10003) return CreateErrorBitmap("Unknown KOA Size");

            int offset = (data.Length == 10003 ? 2 : 0);
            var bitmap = GetChunk(data, offset, 8000); offset += 8000;
            var scr1 = GetChunk(data, offset, 1000); offset += 1000;
            var colram = GetChunk(data, offset, 1000); offset += 1000;
            byte bgIndex = data[offset];

            Bitmap finalImg = new Bitmap(320, 200);
            BitmapData bmpData = finalImg.LockBits(new Rectangle(0, 0, 320, 200), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            int ptrRead = 0;
            unsafe
            {
                byte* ptr = (byte*)bmpData.Scan0;

                for (int yb = 0; yb < 25; yb++)
                {
                    for (int xb = 0; xb < 40; xb++)
                    {
                        int idx = yb * 40 + xb;
                        Color c0 = C64Palette.Pepto[bgIndex & 0xF];
                        Color c1 = C64Palette.Pepto[(scr1[idx] >> 4) & 0xF];
                        Color c2 = C64Palette.Pepto[scr1[idx] & 0xF];
                        Color c3 = C64Palette.Pepto[colram[idx] & 0xF];
                        Color[] pals = { c0, c1, c2, c3 };

                        for (int y = 0; y < 8; y++)
                        {
                            byte byteVal = bitmap[ptrRead++];
                            for (int p = 0; p < 4; p++)
                            {
                                int pixelBits = (byteVal >> ((3 - p) * 2)) & 3;
                                Color color = pals[pixelBits];

                                int px = (xb * 4 + p) * 2;
                                int py = yb * 8 + y;

                                SetPixelUnsafe(ptr, px, py, color);
                                SetPixelUnsafe(ptr, px + 1, py, color);
                            }
                        }
                    }
                }
            }

            finalImg.UnlockBits(bmpData);
            return finalImg;
        }

        public static Bitmap RenderBin(byte[] data)
        {
            if (data.Length < 10002 || data.Length > 10004) return CreateErrorBitmap("Unknown BIN Size");

            int offset = (data.Length==10004 ? 2 : 0);
            var bitmap = GetChunk(data, offset, 8000); offset += 8000;
            var scr1 = GetChunk(data, offset, 1000); offset += 1000;
            var colram = GetChunk(data, offset, 1000); offset += 1000;
            byte bgIndex = data[offset];

            Bitmap finalImg = new Bitmap(320, 200);

            // FIX 3: Renamed to bmpData to avoid collision with 'bits' integer later
            BitmapData bmpData = finalImg.LockBits(new Rectangle(0, 0, 320, 200), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            int ptrRead = 0;
            unsafe
            {
                byte* ptr = (byte*)bmpData.Scan0;

                for (int yb = 0; yb < 25; yb++)
                {
                    for (int xb = 0; xb < 40; xb++)
                    {
                        int idx = yb * 40 + xb;
                        Color c0 = C64Palette.Pepto[bgIndex & 0xF];
                        Color c1 = C64Palette.Pepto[(scr1[idx] >> 4) & 0xF];
                        Color c2 = C64Palette.Pepto[scr1[idx] & 0xF];
                        Color c3 = C64Palette.Pepto[colram[idx] & 0xF];
                        Color[] pals = { c0, c1, c2, c3 };

                        for (int y = 0; y < 8; y++)
                        {
                            byte byteVal = bitmap[ptrRead++];
                            for (int p = 0; p < 4; p++)
                            {
                                // FIX 3: Renamed 'bits' to 'pixelBits'
                                int pixelBits = (byteVal >> ((3 - p) * 2)) & 3;
                                Color color = pals[pixelBits];

                                int px = (xb * 4 + p) * 2;
                                int py = yb * 8 + y;

                                SetPixelUnsafe(ptr, px, py, color);
                                SetPixelUnsafe(ptr, px + 1, py, color);
                            }
                        }
                    }
                }
            }
            finalImg.UnlockBits(bmpData);
            return finalImg;
        }

        private static unsafe void SetPixelUnsafe(byte* scan0, int x, int y, Color c)
        {
            if (x < 0 || x >= 320 || y < 0 || y >= 200) return;

            byte r = c.R;
            byte g = c.G;
            byte b = c.B;

            // Scanline Simulation:
            // Every even line is full brightness, every odd line is dimmed.
            // We bit-shift right by 1 (divide by 2) to darken the color efficiently.
            if (y % 2 != 0)
            {
                r = (byte)(r >> 1);
                g = (byte)(g >> 1);
                b = (byte)(b >> 1);
            }

            byte* pixel = scan0 + (y * 320 * 4) + (x * 4);
            pixel[0] = b;
            pixel[1] = g;
            pixel[2] = r;
            pixel[3] = 255; // Alpha
        }

        private static Bitmap CreateErrorBitmap(string msg)
        {
            Bitmap bmp = new Bitmap(200, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Black);
                g.DrawString(msg, SystemFonts.DefaultFont, Brushes.Red, 10, 40);
            }
            return bmp;
        }
    }
}