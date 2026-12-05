
namespace Converter.FileStructures.Raster
{
  public struct RR_Vertex
  {
    public short x, y, cx, cy, cx1, cy1;
    public byte type; // this isn't enum here because its used in lots of caluclations and having is a int is easier 
    public byte padding;
  }
}
