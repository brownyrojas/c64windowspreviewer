using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace C64PreviewHandler
{
    public static class C64Renderer
    {
        public static Bitmap RenderPrg(byte[] data)
        {
            // Parse Logic based on your JS: parsePRG
            // Structure: LoadAddr(2) + ColRam(1000) + Scr1(1000) + ColorBlock(24) + SpriteMap(5120) + Bitmap(8000)

            int offset = 2; // Skip Load Address

            // Safety check for file size
            if (data.Length < 15146) return CreateErrorBitmap("Invalid PRG Size");

            var colram = new ArraySegment<byte>(data, offset, 1000); offset += 1000;
            var scr1 = new ArraySegment<byte>(data, offset, 1000); offset += 1000;
            var colorBlock = new ArraySegment<byte>(data, offset, 24); offset += 24;
            var spritemap = new ArraySegment<byte>(data, offset, 5120); offset += 5120;
            var bitmap = new ArraySegment<byte>(data, offset, 8000);

            // Extract Colors
            byte bg = colorBlock[0];
            byte mc1 = colorBlock[4];
            byte mc2 = colorBlock[5];
            byte[] sprColors = new byte[8];
            for (int i = 0; i < 8; i++) sprColors[i] = colorBlock[6 + i];
            byte[] commonColors = { bg, mc1, mc2 };

            Bitmap finalImg = new Bitmap(320, 200);

            // Fast pixel manipulation
            BitmapData bits = finalImg.LockBits(new Rectangle(0, 0, 320, 200), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            // 1. Render Background (Bitmap Mode)
            int bitmapReadPtr = 0;
            unsafe
            {
                byte* ptr = (byte*)bits.Scan0;

                for (int yb = 0; yb < 25; yb++)
                {
                    for (int xb = 0; xb < 40; xb++)
                    {
                        int blockIdx = yb * 40 + xb;
                        int sVal = scr1[blockIdx];
                        int cVal = colram[blockIdx];

                        // Palette lookups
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
                                int bitsVal = (bByte >> shift) & 3;
                                Color c = blockPals[bitsVal];

                                // Draw double pixel (Multicolor mode width)
                                int px = (xb * 4 + p) * 2;
                                int py = yb * 8 + y;

                                SetPixelUnsafe(ptr, px, py, c);
                                SetPixelUnsafe(ptr, px + 1, py, c);
                            }
                        }
                    }
                }

                // 2. Render Sprites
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

                        // Debug offset logic from JS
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
                                    int bits = (sByte >> ((3 - p) * 2)) & 3;
                                    if (bits == 0) continue; // Transparent

                                    Color col = (bits == 1) ? sprMC1 : (bits == 3) ? sprMC2 : sColor;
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

            finalImg.UnlockBits(bits);
            return finalImg;
        }

        public static Bitmap RenderBin(byte[] data)
        {
            // Parse Logic based on exportBIN
            // Load Addr (2) + Bitmap (8000) + Screen (1000) + Color (1000) + XtraData (2)

            if (data.Length < 10004) return CreateErrorBitmap("Invalid BIN Size");

            int offset = 2;
            var bitmap = new ArraySegment<byte>(data, offset, 8000); offset += 8000;
            var scr1 = new ArraySegment<byte>(data, offset, 1000); offset += 1000;
            var colram = new ArraySegment<byte>(data, offset, 1000); offset += 1000;

            // Xtra data: BG is at offset, Border is at offset+1
            byte bgIndex = data[offset];

            Bitmap finalImg = new Bitmap(320, 200);
            BitmapData bits = finalImg.LockBits(new Rectangle(0, 0, 320, 200), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            int ptrRead = 0;
            unsafe
            {
                byte* ptr = (byte*)bits.Scan0;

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
                                int bitsVal = (byteVal >> ((3 - p) * 2)) & 3;
                                Color color = pals[bitsVal];

                                int px = (xb * 4 + p) * 2;
                                int py = yb * 8 + y;

                                SetPixelUnsafe(ptr, px, py, color);
                                SetPixelUnsafe(ptr, px + 1, py, color);
                            }
                        }
                    }
                }
            }
            finalImg.UnlockBits(bits);
            return finalImg;
        }

        private static unsafe void SetPixelUnsafe(byte* scan0, int x, int y, Color c)
        {
            // Assuming Format32bppArgb and 320 width
            byte* pixel = scan0 + (y * 320 * 4) + (x * 4);
            pixel[0] = c.B;
            pixel[1] = c.G;
            pixel[2] = c.R;
            pixel[3] = 255;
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