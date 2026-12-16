using Quintessential;
using StickyFixesParts;

namespace StickyFixes;

internal static class Parts
{
    public static patch_PartType TipPart;

    public static void AddPartTypes()
    {
        TipPart = new()
        {
            cost = 0,
            isFullHexCover = true,
            glowTexture = Assets.textures.select.single_glow,
            strokeTexture = Assets.textures.select.single_stroke,
            iconTexture = Assets.textures.parts.icons.marker,
            iconHoverTexture = Assets.textures.parts.icons.marker_hover,
            glyphHexes = new HexIndex[] { TipGlyph.TipCenter },
            permissionCategory = PuzzlePermissions.None,
            CustomPermissionCheck = perms => perms.Contains(StickyFixes.Instance.GetIdentifier("tip")),
            tip = (Tip) (object) TipGlyph.tip,
        };

        StickyFixes.Instance.AddPartType((PartType) (object) TipPart, "tip", TipGlyph.Render);
        QApi.AddPartTypeToPanel((PartType) (object) TipPart, PartTypes.equilibriumGlyph);
        StickyFixes.Instance.AddPuzzlePermission("tip");
        StickyFixes.Instance.AddRecipe(new(), ((PartType) (object) TipPart).Id, ((PartType) (object) TipPart).Id);
    }
}
