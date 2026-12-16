using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

#pragma warning disable IDE1006

class patch_Tip
{
    public string id;

    public LocString name;

    public LocString description;

    public string fileName;

    public Maybe<Texture> image;

    public Vector2 simulationOffset;

    public Vector2 scale;
}
