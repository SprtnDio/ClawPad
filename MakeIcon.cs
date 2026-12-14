using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

class MakeIcon
{
    static void Main()
    {
        Bitmap src = File.Exists("logo.png")
            ? new Bitmap("logo.png")
            : DrawDefaultLogo(128);

        int[] sizes = new int[] { 64, 48, 32, 16 };
        var images = new List<byte[]>();

        foreach (int sz in sizes)
            images.Add(RenderDib(src, sz));

        src.Dispose();

        using (var fs = new FileStream("ClawPad.ico", FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs))
        {
            bw.Write((ushort)0);                  // Reserved
            bw.Write((ushort)1);                  // Type: Icon
            bw.Write((ushort)sizes.Length);       // Count

            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                int sz = sizes[i];
                byte[] data = images[i];
                bw.Write((byte)(sz >= 256 ? 0 : sz));
                bw.Write((byte)(sz >= 256 ? 0 : sz));
                bw.Write((byte)0);                // Color count
                bw.Write((byte)0);                // Reserved
                bw.Write((ushort)1);              // Planes
                bw.Write((ushort)32);             // BPP
                bw.Write((uint)data.Length);      // Size
                bw.Write((uint)offset);           // Offset
                offset += data.Length;
            }

            foreach (byte[] data in images)
                bw.Write(data);
        }
    }

    static Bitmap DrawDefaultLogo(int s)
    {
        var bmp = new Bitmap(s, s, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            // Dunkles abgerundetes Trackpad-Feld
            using (var gp = RoundedRect(new Rectangle(6, 6, s - 12, s - 12), 24))
            using (var bg = new LinearGradientBrush(new Point(0, 0), new Point(s, s),
                Color.FromArgb(30, 34, 48), Color.FromArgb(16, 18, 26)))
            using (var border = new LinearGradientBrush(new Point(0, 0), new Point(s, s),
                Color.FromArgb(0, 220, 200), Color.FromArgb(180, 70, 255)))
            using (var pen = new Pen(border, 6))
            {
                g.FillPath(bg, gp);
                g.DrawPath(pen, gp);
            }

            // Chamäleon-Orbit-Ring
            using (var ringBrush = new LinearGradientBrush(new Point(20, 20), new Point(s - 20, s - 20),
                Color.FromArgb(50, 230, 140), Color.FromArgb(40, 170, 255)))
            using (var ringPen = new Pen(ringBrush, 7))
            {
                g.DrawEllipse(ringPen, 28, 28, s - 56, s - 56);
            }

            // Pinsel- / Touch-Punkt in der Mitte
            using (var brush = new SolidBrush(Color.FromArgb(255, 210, 60)))
            {
                g.FillEllipse(brush, s / 2 - 12, s / 2 - 12, 24, 24);
            }
        }
        return bmp;
    }

    static GraphicsPath RoundedRect(Rectangle r, int rad)
    {
        var p = new GraphicsPath();
        int d = rad * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    static byte[] RenderDib(Bitmap src, int sz)
    {
        using (var bmp = new Bitmap(sz, sz, PixelFormat.Format32bppArgb))
        {
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.Clear(Color.Transparent);
                g.DrawImage(src, 0, 0, sz, sz);
            }

            var rect = new Rectangle(0, 0, sz, sz);
            BitmapData bd = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                int andStride = ((sz + 31) / 32) * 4;
                int andBytes = andStride * sz;
                int xorBytes = sz * sz * 4;

                using (var ms = new MemoryStream(40 + xorBytes + andBytes))
                using (var bw = new BinaryWriter(ms))
                {
                    // BITMAPINFOHEADER
                    bw.Write(40);
                    bw.Write(sz);
                    bw.Write(sz * 2);
                    bw.Write((ushort)1);
                    bw.Write((ushort)32);
                    bw.Write(0);
                    bw.Write(xorBytes);
                    bw.Write(0);
                    bw.Write(0);
                    bw.Write(0);
                    bw.Write(0);

                    byte[] row = new byte[sz * 4];
                    for (int y = sz - 1; y >= 0; y--)
                    {
                        IntPtr ptr = new IntPtr(bd.Scan0.ToInt64() + (long)y * bd.Stride);
                        Marshal.Copy(ptr, row, 0, row.Length);
                        bw.Write(row);
                    }

                    bw.Write(new byte[andBytes]);
                    return ms.ToArray();
                }
            }
            finally
            {
                bmp.UnlockBits(bd);
            }
        }
    }
}