using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Walpa
{
    public enum WalpaColorMode { Solid, LinearGradient, RadialGradient, ConicGradient, Tint, Duotone }

    public sealed class WalpaColorOptions
    {
        public WalpaColorMode Mode { get; }
        public Color Primary { get; }
        public Color Secondary { get; }
        public Color Midpoint { get; }
        public bool UseMidpoint { get; }
        public int Angle { get; }
        public int CenterX { get; }
        public int CenterY { get; }
        public bool IsGradient => Mode == WalpaColorMode.LinearGradient || Mode == WalpaColorMode.RadialGradient || Mode == WalpaColorMode.ConicGradient;
        public bool UsesSecondary => IsGradient || Mode == WalpaColorMode.Duotone;

        public WalpaColorOptions(WalpaColorMode mode, Color primary, Color secondary, Color midpoint,
            bool useMidpoint, int angle, int centerX, int centerY)
        {
            if (!Enum.IsDefined(typeof(WalpaColorMode), mode)) throw new ArgumentOutOfRangeException(nameof(mode));
            if (angle < 0 || angle > 359) throw new ArgumentOutOfRangeException(nameof(angle));
            if (centerX < 0 || centerX > 100) throw new ArgumentOutOfRangeException(nameof(centerX));
            if (centerY < 0 || centerY > 100) throw new ArgumentOutOfRangeException(nameof(centerY));
            Mode = mode;
            Primary = Color.FromArgb(primary.R, primary.G, primary.B);
            Secondary = Color.FromArgb(secondary.R, secondary.G, secondary.B);
            Midpoint = Color.FromArgb(midpoint.R, midpoint.G, midpoint.B);
            UseMidpoint = useMidpoint && IsGradient;
            Angle = angle;
            CenterX = centerX;
            CenterY = centerY;
        }

        public static WalpaColorOptions Solid(Color color) =>
            new WalpaColorOptions(WalpaColorMode.Solid, color, Color.Blue, Color.Lime, false, 0, 50, 50);

        internal static string ModeKey(WalpaColorMode mode)
        {
            switch (mode)
            {
                case WalpaColorMode.LinearGradient: return "wcp_mode_linear";
                case WalpaColorMode.RadialGradient: return "wcp_mode_radial";
                case WalpaColorMode.ConicGradient: return "wcp_mode_conic";
                case WalpaColorMode.Tint: return "wcp_mode_tint";
                case WalpaColorMode.Duotone: return "wcp_mode_duotone";
                default: return "wcp_mode_solid";
            }
        }
    }


    public class WalpaImageModule
    {
        internal const long MaxPixels = 48000000;
        internal const long MaxFileBytes = 256L * 1024 * 1024;
        internal const int MaxFiles = 50000;
        internal const int MaxScanEntries = 250000;
        internal sealed class ImageLimitException : IOException { }
        internal sealed class MultipleFramesException : IOException { }
        internal sealed class InvalidImageException : IOException { }

        internal sealed class FileEntry
        {
            internal string Path;
            internal long Size;
        }
        internal sealed class ScanResult
        {
            internal readonly List<FileEntry> Files = new List<FileEntry>();
            internal int Skipped;
            internal bool Limited;
        }

        private static readonly HashSet<string> SupportedExtensions = new HashSet<string>(
            new[] { ".png", ".jpg", ".jpeg", ".bmp", ".tiff", ".tif" }, StringComparer.OrdinalIgnoreCase);

        internal static ScanResult ScanFiles(string[] inputs, IEnumerable<string> existing, CancellationToken token)
        {
            var result = new ScanResult();
            var seen = new HashSet<string>(existing, StringComparer.OrdinalIgnoreCase);
            var scannedDirectories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var pending = new Stack<string>();
            for (int i = inputs.Length - 1; i >= 0; --i) pending.Push(inputs[i]);
            int visited = 0;
            while (pending.Count > 0)
            {
                token.ThrowIfCancellationRequested();
                if (++visited > MaxScanEntries || seen.Count >= MaxFiles) { result.Limited = true; break; }
                string path;
                FileAttributes attributes;
                try
                {
                    path = Path.GetFullPath(pending.Pop());
                    attributes = File.GetAttributes(path);
                    if ((attributes & FileAttributes.ReparsePoint) != 0) { result.Skipped++; continue; }
                    if ((attributes & FileAttributes.Directory) != 0)
                    {
                        if (!scannedDirectories.Add(path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))) continue;
                        try
                        {
                            foreach (string entry in Directory.EnumerateFileSystemEntries(path))
                            {
                                token.ThrowIfCancellationRequested();
                                if (pending.Count + visited >= MaxScanEntries) { result.Limited = true; break; }
                                pending.Push(entry);
                            }
                        }
                        catch (IOException) { result.Skipped++; }
                        catch (UnauthorizedAccessException) { result.Skipped++; }
                        continue;
                    }
                    if (!SupportedExtensions.Contains(Path.GetExtension(path))) continue;
                    if (seen.Contains(path)) continue;
                    long length = new FileInfo(path).Length;
                    if (length > MaxFileBytes) { result.Skipped++; continue; }
                    seen.Add(path);
                    result.Files.Add(new FileEntry { Path = path, Size = length });
                }
                catch (IOException) { result.Skipped++; }
                catch (UnauthorizedAccessException) { result.Skipped++; }
                catch (ArgumentException) { result.Skipped++; }
                catch (NotSupportedException) { result.Skipped++; }
            }
            return result;
        }

        private static void ValidateDimensions(Image image)
        {
            if (image.Width <= 0 || image.Height <= 0 || image.Width > 16384 || image.Height > 16384 ||
                (long)image.Width * image.Height > MaxPixels) throw new ImageLimitException();
        }

        internal static Bitmap LoadImage(string path, CancellationToken token, Size previewSize)
        {
            token.ThrowIfCancellationRequested();
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new InvalidImageException();
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length > MaxFileBytes) throw new ImageLimitException();
                using (var image = Image.FromStream(stream, false, true))
                {
                    ValidateDimensions(image);
                    Guid format = image.RawFormat.Guid;
                    if (format != ImageFormat.Png.Guid && format != ImageFormat.Jpeg.Guid &&
                        format != ImageFormat.Bmp.Guid && format != ImageFormat.Tiff.Guid) throw new InvalidImageException();
                    foreach (Guid dimension in image.FrameDimensionsList)
                        if (image.GetFrameCount(new FrameDimension(dimension)) > 1) throw new MultipleFramesException();
                    token.ThrowIfCancellationRequested();
                    int width = image.Width, height = image.Height;
                    if (!previewSize.IsEmpty)
                    {
                        double scale = Math.Min(1.0, Math.Min((double)previewSize.Width / width, (double)previewSize.Height / height));
                        width = Math.Max(1, (int)Math.Round(width * scale));
                        height = Math.Max(1, (int)Math.Round(height * scale));
                    }
                    // Preserve the straight RGB channels under partial transparency whenever no resizing is required.
                    if (width == image.Width && height == image.Height && image is Bitmap exact && exact.PixelFormat == PixelFormat.Format32bppArgb)
                    {
                        return CopyArgb(exact, token);
                    }
                    Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
                    try
                    {
                        using (Graphics graphics = Graphics.FromImage(bitmap))
                        {
                            graphics.CompositingMode = CompositingMode.SourceCopy;
                            graphics.InterpolationMode = previewSize.IsEmpty ? InterpolationMode.NearestNeighbor : InterpolationMode.HighQualityBicubic;
                            graphics.PixelOffsetMode = PixelOffsetMode.Half;
                            graphics.DrawImage(image, new Rectangle(0, 0, width, height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
                        }
                        token.ThrowIfCancellationRequested();
                        return bitmap;
                    }
                    catch { bitmap.Dispose(); throw; }
                }
            }
        }

        private static unsafe Bitmap CopyArgb(Bitmap source, CancellationToken token)
        {
            int width = source.Width, height = source.Height;
            var copy = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            try
            {
                var rect = new Rectangle(0, 0, width, height);
                BitmapData input = source.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    BitmapData output = copy.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                    try
                    {
                        long bytes = (long)width * 4;
                        for (int y = 0; y < height; y++)
                        {
                            token.ThrowIfCancellationRequested();
                            byte* from = (byte*)input.Scan0.ToPointer() + y * input.Stride;
                            byte* to = (byte*)output.Scan0.ToPointer() + y * output.Stride;
                            Buffer.MemoryCopy(from, to, bytes, bytes);
                        }
                    }
                    finally { copy.UnlockBits(output); }
                }
                finally { source.UnlockBits(input); }
                return copy;
            }
            catch { copy.Dispose(); throw; }
        }


        public static Bitmap ApplyMode(Image sourceImage, WalpaColorOptions options, CancellationToken token)
        {
            if (sourceImage == null) throw new ArgumentNullException(nameof(sourceImage));
            if (options == null) throw new ArgumentNullException(nameof(options));
            ValidateDimensions(sourceImage);
            token.ThrowIfCancellationRequested();
            int width = sourceImage.Width, height = sourceImage.Height;
            bool exactArgb = sourceImage is Bitmap sourceBitmap && sourceBitmap.PixelFormat == PixelFormat.Format32bppArgb;
            Bitmap bmp = exactArgb ? CopyArgb((Bitmap)sourceImage, token) :
                new Bitmap(width, height, PixelFormat.Format32bppArgb);
            try
            {
                if (!exactArgb) using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    g.DrawImage(sourceImage, new Rectangle(0, 0, width, height), 0, 0, width, height, GraphicsUnit.Pixel);
                }
                ApplyModeInPlace(bmp, options, token);
                return bmp;
            }
            catch { bmp.Dispose(); throw; }
        }

        private static int Blend(Color first, Color last, double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            int r = (int)Math.Round(first.R + (last.R - first.R) * t);
            int g = (int)Math.Round(first.G + (last.G - first.G) * t);
            int b = (int)Math.Round(first.B + (last.B - first.B) * t);
            return (r << 16) | (g << 8) | b;
        }

        private static int[] BuildPalette(WalpaColorOptions options, int resolution)
        {
            var palette = new int[resolution + 1];
            for (int i = 0; i <= resolution; i++)
            {
                double t = (double)i / resolution;
                if (options.Mode == WalpaColorMode.Tint)
                {
                    // Shadows remain black, selected color maps to the midtone, and highlights remain white.
                    palette[i] = t <= 0.5 ? Blend(Color.Black, options.Primary, t * 2) :
                        Blend(options.Primary, Color.White, (t - 0.5) * 2);
                }
                else if (options.UseMidpoint)
                {
                    palette[i] = t <= 0.5 ? Blend(options.Primary, options.Midpoint, t * 2) :
                        Blend(options.Midpoint, options.Secondary, (t - 0.5) * 2);
                }
                else palette[i] = Blend(options.Primary, options.Secondary, t);
            }
            return palette;
        }

        private static unsafe void ApplyModeInPlace(Bitmap bmp, WalpaColorOptions options, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            int width = bmp.Width, height = bmp.Height;
            double radians = options.Angle * Math.PI / 180.0;
            double dx = Math.Cos(radians), dy = Math.Sin(radians);
            double xExtent = width - 1, yExtent = height - 1;
            double minDot = Math.Min(0, dx * xExtent) + Math.Min(0, dy * yExtent);
            double dotRange = Math.Abs(dx * xExtent) + Math.Abs(dy * yExtent);
            double cx = xExtent * options.CenterX / 100.0, cy = yExtent * options.CenterY / 100.0;
            double farX = Math.Max(cx, xExtent - cx), farY = Math.Max(cy, yExtent - cy);
            double farthest = Math.Sqrt(farX * farX + farY * farY);
            const int gradientResolution = 4096;
            int[] palette = options.Mode == WalpaColorMode.Solid ? null :
                BuildPalette(options, options.IsGradient ? gradientResolution : 255);
            int solid = options.Primary.ToArgb();
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, bmp.PixelFormat);
            try
            {
                int stride = data.Stride;
                byte* scan0 = (byte*)data.Scan0.ToPointer();
                void processRow(int y)
                {
                    token.ThrowIfCancellationRequested();
                    byte* pixel = scan0 + y * stride;
                    double relativeY = y - cy;
                    double rowDot = y * dy - minDot;
                    for (int x = 0; x < width; x++, pixel += 4)
                    {
                        if (pixel[3] == 0) continue;
                        int packed = solid;
                        switch (options.Mode)
                        {
                            case WalpaColorMode.LinearGradient:
                                packed = palette[PaletteIndex(dotRange > 1e-12 ? (x * dx + rowDot) / dotRange : 0, gradientResolution)];
                                break;
                            case WalpaColorMode.RadialGradient:
                                double relX = x - cx;
                                packed = palette[PaletteIndex(farthest > 0 ? Math.Sqrt(relX * relX + relativeY * relativeY) / farthest : 0, gradientResolution)];
                                break;
                            case WalpaColorMode.ConicGradient:
                                double conicX = x - cx;
                                double phase = conicX == 0 && relativeY == 0 ? 0 : (Math.Atan2(relativeY, conicX) - radians) / (2 * Math.PI);
                                phase -= Math.Floor(phase);
                                // Forward and reverse color interpolation meets seamlessly at 360 degrees.
                                packed = palette[PaletteIndex(phase <= 0.5 ? phase * 2 : (1 - phase) * 2, gradientResolution)];
                                break;
                            case WalpaColorMode.Tint:
                            case WalpaColorMode.Duotone:
                                // Integer Rec.709 luma approximation, independent of source alpha.
                                int brightness = (54 * pixel[2] + 183 * pixel[1] + 19 * pixel[0] + 128) >> 8;
                                packed = palette[brightness];
                                break;
                        }
                        pixel[0] = (byte)packed;
                        pixel[1] = (byte)(packed >> 8);
                        pixel[2] = (byte)(packed >> 16);
                    }
                }
                if ((long)width * height < 262144)
                    for (int y = 0; y < height; y++) processRow(y);
                else
                    Parallel.For(0, height, new ParallelOptions { CancellationToken = token, MaxDegreeOfParallelism = Math.Min(4, Environment.ProcessorCount) }, processRow);
            }
            finally { bmp.UnlockBits(data); }
            token.ThrowIfCancellationRequested();
        }

        private static int PaletteIndex(double t, int resolution) =>
            Math.Max(0, Math.Min(resolution, (int)Math.Round(t * resolution)));

        internal static unsafe Bitmap RenderModeSample(Size size, WalpaColorOptions options)
        {
            int width = Math.Max(1, Math.Min(1024, size.Width)), height = Math.Max(1, Math.Min(1024, size.Height));
            var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            try
            {
                BitmapData data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
                try
                {
                    for (int y = 0; y < height; y++)
                    {
                        int* row = (int*)((byte*)data.Scan0.ToPointer() + y * data.Stride);
                        for (int x = 0; x < width; x++)
                        {
                            int value = (int)Math.Round(255.0 * x / Math.Max(1, width - 1));
                            row[x] = unchecked((int)0xff000000) | (value << 16) | (value << 8) | value;
                        }
                    }
                }
                finally { bitmap.UnlockBits(data); }
                ApplyModeInPlace(bitmap, options, CancellationToken.None);
                return bitmap;
            }
            catch { bitmap.Dispose(); throw; }
        }


        // A complete, flushed PNG is published in the destination directory by a no-overwrite rename.
        // A racing writer can occupy a candidate name, but can never have its file overwritten.
        internal static string SavePngAtomic(Image image, string directory, string name, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            string stage = Path.Combine(directory, ".walpa-" + Guid.NewGuid().ToString("N") + ".tmp");
            bool ownsStage = false;
            try
            {
                using (var stream = new FileStream(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    ownsStage = true;
                    image.Save(stream, ImageFormat.Png);
                    stream.Flush(true);
                }
                for (int suffix = 0; suffix < 100000; suffix++)
                {
                    token.ThrowIfCancellationRequested();
                    string target = Path.Combine(directory, (suffix == 0 ? name : name + "_" + suffix.ToString(CultureInfo.InvariantCulture)) + ".png");
                    try
                    {
                        File.Move(stage, target);
                        ownsStage = false;
                        return target;
                    }
                    catch (IOException)
                    {
                        if (!File.Exists(target) && !Directory.Exists(target)) throw;
                    }
                }
                throw new IOException();
            }
            finally
            {
                if (ownsStage) try { File.Delete(stage); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }

        internal static void ConvertFileWithMode(string path, string directory, WalpaColorOptions options, CancellationToken token)
        {
            using (var source = LoadImage(path, token, Size.Empty))
            {
                ApplyModeInPlace(source, options, token);
                SavePngAtomic(source, directory, Path.GetFileNameWithoutExtension(path), token);
            }
        }

    }
}