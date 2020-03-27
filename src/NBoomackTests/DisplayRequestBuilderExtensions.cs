using Boomack.Client.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Boomack.Tests
{
    public static class DisplayRequestBuilderExtensions
    {
        public static IDisplayRequestBuilder ImageBlob(
            this IDisplayRequestBuilder builder, Size size, Painter painter) => builder
            .Blob(PaintPNG(size, painter), "image/png")
            .WithOptions(new DisplayOptions { Scale = ScaleMode.Contain });

        public static IDisplayRequestBuilder ImageStream(
            this IDisplayRequestBuilder builder, Size size, Painter painter) => builder
            .Stream(new MemoryStream(PaintPNG(size, painter)), "image/png")
            .WithOptions(new DisplayOptions { Scale = ScaleMode.Contain });

        private static byte[] PaintPNG(Size s, Painter p)
        {
            using var bmp = new Bitmap(s.Width, s.Height, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(bmp);
            using var ms = new MemoryStream();
            p(g, s);
            bmp.Save(ms, ImageFormat.Png);
            return ms.ToArray();
        }

        public delegate void Painter(Graphics g, Size s);
    }
}
