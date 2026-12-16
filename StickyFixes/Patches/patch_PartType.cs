using System;
using System.Collections.Generic;
using Quintessential;

#pragma warning disable IDE1006

class patch_PartType
{
    public Tip tip;
    public int cost;
    public bool isFullHexCover;
    public Texture glowTexture;
    public Texture strokeTexture;
    public Texture iconTexture;
    public Texture iconHoverTexture;
    public HexIndex [] glyphHexes;
    public PuzzlePermissions permissionCategory;
    public Predicate<HashSet<Identifier>> CustomPermissionCheck;
}
