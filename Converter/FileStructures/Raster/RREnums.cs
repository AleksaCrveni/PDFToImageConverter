
namespace Converter.FileStructures.Raster
{
  public enum RR_MOVE : byte
  {
    VMOVE = 1,
    VLINE,
    VCURVE,
    VCUBIC
  }

  /// <summary>
  /// this is separate to PDF_FontType so it can be kind of independent of PDF
  /// even though it will depend on some interpreters for other fonts
  /// </summary>
  public enum RR_FONT
  {
    Null = 0,
    Type0,
    Type1,
    MMType1,
    Type3,
    TrueType,
    CIDFontType0,
    CIDFontType2,
    OpenType,
  }

}
