using MonoMod.ModInterop;
using System;
using StickyFixes;
using System.Collections.Generic;

namespace StickyFixesUtil;

public class ExportManager
{
    public static void ExportAll()
    {
        typeof(AtomExports).ModInterop();
        typeof(APIExports).ModInterop();
    }

    [ModExportName("StickyFixes.Atoms")]
    public static class AtomExports
    {
        public static AtomType GetEitros() => Atoms.dummy;
    }

    [ModExportName("StickyFixes.API")]
    public static class APIExports
    {
        public static Dictionary<AtomType, string> GetDisposalErrorLUT() => API.DisposalErrorLUT;
        public static void GetAddGenericDisposalError(AtomType atom_type) => API.AddGenericDisposalError(atom_type);
    }
}
