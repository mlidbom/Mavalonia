using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

///<summary>A picture of what a <see cref="HeadlessWindow"/> shows.</summary>
class RenderedFrame
{
   static readonly DirectoryInfo Directory = new(typeof(RenderedFrame).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(it => it.Key == "RenderedFramesDirectory").Value!);

   const int BytesOfAPixel = 4;

   readonly PixelSize _size;
   readonly Vector _dpi;

   ///<summary>Each pixel as blue, green, red and alpha, a row after another.</summary>
   readonly byte[] _pixels;

   readonly int _bytesOfARow;

   public RenderedFrame(Bitmap bitmap)
   {
      (_size, _dpi) = (bitmap.PixelSize, bitmap.Dpi);
      (_pixels, _bytesOfARow) = PixelsOf(bitmap);
   }

   static WriteableBitmap CreateBitmap(PixelSize size, Vector dpi) => new(size, dpi, PixelFormat.Bgra8888, AlphaFormat.Premul);

   static (byte[] Pixels, int BytesOfARow) PixelsOf(Bitmap bitmap)
   {
      using var copy = CreateBitmap(bitmap.PixelSize, bitmap.Dpi);
      using var locked = copy.Lock();
      bitmap.CopyPixels(locked);
      var pixels = new byte[locked.RowBytes * locked.Size.Height];
      Marshal.Copy(locked.Address, pixels, 0, pixels.Length);
      return (pixels, locked.RowBytes);
   }

   ///<summary>The same for two frames exactly when they look the same.</summary>
   public string Fingerprint => $"{_size} {Convert.ToHexString(SHA256.HashData(_pixels))}";

   ///<summary>How many pixels of each row of <paramref name="area"/> differ from those of <paramref name="other"/>, from its top row down: such as to see where something is drawn in a colour that differs between them.</summary>
   public IReadOnlyList<int> PixelsThatDifferFrom(RenderedFrame other, PixelRect area) => [..DifferencesFrom(other, area).Select(row => row.Count(it => it > 0))];

   ///<summary>
   /// How much each pixel of each row of <paramref name="area"/> differs from that of <paramref name="other"/>, from its top row down and each row from its left:
   /// the sum of how much its blue, green, red and alpha differ.
   ///</summary>
   public IReadOnlyList<IReadOnlyList<int>> DifferencesFrom(RenderedFrame other, PixelRect area) =>
      [..Enumerable.Range(area.Y, area.Height).Select(row => (IReadOnlyList<int>)[..Enumerable.Range(area.X, area.Width).Select(column => DifferenceBetween(PixelAt(column, row), other.PixelAt(column, row)))])];

   ///<summary>What the pixel at <paramref name="point"/> is drawn in.</summary>
   public Color ColorAt(PixelPoint point)
   {
      var pixel = PixelAt(point.X, point.Y);
      return Color.FromArgb(pixel[3], pixel[2], pixel[1], pixel[0]);
   }

   ///<summary>Whether most pixels of <paramref name="area"/> differ from those of <paramref name="other"/>, as where text is selected, and not where only the caret is another.</summary>
   public bool DiffersInMostOf(PixelRect area, RenderedFrame other) => PixelsThatDifferFrom(other, area).Sum() > area.Width * area.Height / 2;

   static int DifferenceBetween(ReadOnlySpan<byte> pixel, ReadOnlySpan<byte> other)
   {
      var difference = 0;
      for(var channel = 0; channel < BytesOfAPixel; channel++) difference += Math.Abs(pixel[channel] - other[channel]);
      return difference;
   }

   ReadOnlySpan<byte> PixelAt(int column, int row) => _pixels.AsSpan(row * _bytesOfARow + column * BytesOfAPixel, BytesOfAPixel);

   ///<summary>Saves the frame as <c>artifacts/rendered-frames/<paramref name="name"/>.png</c>, for a human or an agent to look at.</summary>
   public void SaveForInspectionAs(string name)
   {
      using var bitmap = CreateBitmap(_size, _dpi);
      using(var locked = bitmap.Lock()) Marshal.Copy(_pixels, 0, locked.Address, _pixels.Length);
      Directory.Create();
      using var file = File.Create(Path.Combine(Directory.FullName, $"{name}.png"));
      bitmap.Save(file, new PngBitmapEncoderOptions());
   }
}
