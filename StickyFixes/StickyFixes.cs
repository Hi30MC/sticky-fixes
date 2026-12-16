using System;
using System.Linq;
using Quintessential;
using Quintessential.Logging;

namespace StickyFixes;

internal class StickyFixes : QuintessentialMod
{
    public override string ModId => "stickyfixes";
    public static StickyFixes Instance { get; }

    public override void Load()
    {
        Instance.Log.Log(LogLevel.Info, "Sticky Fixes: Loading slimeball cannons...");
    }

    public override void LoadContent()
    {
        Parts.AddPartTypes();
        Atoms.LoadAtoms();
        StickyFixesUtil.API.GenerateLUTs();
        Instance.Log.Log(LogLevel.Info, string.Join(Environment.NewLine, StickyFixesUtil.API.DisposalErrorLUT.Select(kvp => $"{kvp.Key}: {kvp.Value}")));
        StickyFixesUtil.ExportManager.ExportAll();
        Instance.Log.Log(LogLevel.Info, "Sticky Fixes: Enemy bugs and oversights taken down!");
    }
    public override void LoadCompatContent()
    {
        Instance.Log.Log(LogLevel.Info, "Sticky Fixes: Cross-Compatability taken care of.");
    }
    public override void FinaliseContent()
    {
        Instance.Log.Log(LogLevel.Info, string.Join(Environment.NewLine, StickyFixesUtil.API.DisposalErrorLUT.Select(kvp => $"{kvp.Key}: {kvp.Value}")));
    }

    public override void PostLoad() { }
    public override void Unload()
    {
        Instance.Log.Log(LogLevel.Info, "Sticky Faces: The war is over, until the next one!");
    }
}
