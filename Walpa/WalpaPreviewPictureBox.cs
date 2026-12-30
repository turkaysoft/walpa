using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Walpa
{
    // Zoom rendering with the Designer's padding applied to the image, not its stored pixels.
    public sealed class WalpaPreviewPictureBox : PictureBox
    {
        public WalpaPreviewPictureBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        internal Size ImageViewport => new Size(
            Math.Max(0, ClientSize.Width - Padding.Horizontal),
            Math.Max(0, ClientSize.Height - Padding.Vertical));

        internal Rectangle GetImageBounds(Size imageSize)
        {
            Size viewport = ImageViewport;
            if (imageSize.Width <= 0 || imageSize.Height <= 0 || viewport.Width <= 0 || viewport.Height <= 0)
                return Rectangle.Empty;
            double scale = Math.Min((double)viewport.Width / imageSize.Width, (double)viewport.Height / imageSize.Height);
            int width = Math.Max(1, Math.Min(viewport.Width, (int)Math.Round(imageSize.Width * scale)));
            int height = Math.Max(1, Math.Min(viewport.Height, (int)Math.Round(imageSize.Height * scale)));
            return new Rectangle(ClientRectangle.Left + Padding.Left + (viewport.Width - width) / 2,
                ClientRectangle.Top + Padding.Top + (viewport.Height - height) / 2, width, height);
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Image image = Image;
            if (image == null || SizeMode != PictureBoxSizeMode.Zoom)
            {
                base.OnPaint(e);
                return;
            }
            Rectangle bounds = GetImageBounds(image.Size);
            if (bounds.IsEmpty) return;
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
                e.Graphics.DrawImage(image, bounds, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
            }
            finally { e.Graphics.Restore(state); }
        }
    }
}