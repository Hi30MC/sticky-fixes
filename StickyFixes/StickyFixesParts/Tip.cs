namespace StickyFixesParts;

internal static class TipGlyph {
    public static readonly HexIndex TipCenter = new(0, 0);
    public static readonly Tip tip = new()
    {
        id = "tip_glyph",
        name = StickyFixes.StickyFixes.Instance.Translate("tip_glyph_tip.name"),
        description = StickyFixes.StickyFixes.Instance.Translate("tip_glyph_tip.desc"),
        fileName = "temp",
        simulationOffset = new(0, 0),
    };

    public static void Render(Part part, Vector2 pos, SolutionEditorBase editor, PartRenderer renderer)
    {
        renderer.RenderBase(Assets.textures.parts.marker_base, new(42, 48));
    }
}
