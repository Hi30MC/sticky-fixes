using Quintessential;

namespace StickyFixes;

public static class Atoms
{
    public static AtomType dummy;

    public static void LoadAtoms()
    {
        dummy = new()
        {
            symbol = Assets.textures.atoms.mors_symbol,
            shadow = Assets.textures.atoms.shadow,
            matteTextures = new()
            {
                diffuse = Assets.textures.atoms.salt_diffuse,
                shade = Assets.textures.atoms.salt_shade,
            },
        };

        StickyFixes.Instance.AddAtomType(dummy, "dummy");
    }
}
