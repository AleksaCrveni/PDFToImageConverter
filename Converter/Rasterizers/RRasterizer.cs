using Converter.FileStructures.Raster;

namespace Converter.Rasterizers
{
  /// <summary>
  /// RRasterizer short of Red Rasterizer
  /// </summary>
  public class RRasterizer
  {
    public byte[] ImageBuffer;
    public int Height;
    public int Width;
    
    public RRasterizer(byte[] fontProgram, RR_FONT fontType, byte[] imageBuffer, int height, int width)
    {
      ImageBuffer = imageBuffer;
      Height = height;
      Width = width;
    }
  }
}
