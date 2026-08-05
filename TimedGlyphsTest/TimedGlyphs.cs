using Quintessential;

namespace TimedGlyphsTest;

public class TimedGlyphs : QuintessentialMod
{
    public static readonly string ToasterPermission = "timedglyphs:toaster";
    public override void Load()
    {
        Logger.Log("Timed Glyphs Loaded");
    }
    public override void LoadPuzzleContent()
    {
        Glyphs.AddPartTypes();
        QApi.AddPuzzlePermission(ToasterPermission, "Glyph of the Toaster", "TimedGlyphs");
    }

    public override void PostLoad()
    {
        
    }

    public override void Unload()
    {
        
    }
}
