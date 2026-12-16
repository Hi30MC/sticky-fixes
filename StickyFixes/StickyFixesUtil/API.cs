using System.Collections.Generic;

namespace StickyFixesUtil;

public static class API
{
    public static Dictionary<AtomType, string> DisposalErrorLUT = [];

    public static void GenerateLUTs()
    {
        GenerateDisposalErrorLUT();
    }

    public static void GenerateDisposalErrorLUT()
    {
        DisposalErrorLUT.Add(StickyFixes.Atoms.dummy, StickyFixes.StickyFixes.Instance.Translate("parts.disposal_error"));
    }

    public static void AddGenericDisposalError(AtomType atom_type)
    {
        DisposalErrorLUT.Add(atom_type, StickyFixes.StickyFixes.Instance.Translate("parts.disposal_generic"));
    }
}
