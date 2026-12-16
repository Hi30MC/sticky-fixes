using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

#pragma warning disable IDE1006

class patch_SolutionEditorProgramPanel
{
    public static Dictionary<PartType, Tip> PartTipDictionary = [];

    public static void AddPartTip(PartType partType, Tip tip)
    {
        PartTipDictionary.Add(partType, tip);
    }

    [MonoModILInject("RenderFrame")]
    public static void PatchRenderFrame(MethodDefinition method, CustomAttribute attribute)
    {
        // throw if method body is empty; nothing to check!
        if (!method.HasBody)
        {
            throw new Exception("[Sticky Fixes] Unable to patch. (no body)");
        }
        // need to wrap in invoke as we have two cursors doing work
        ILContext ctx = new(method);
        ctx.Invoke(il =>
        {
            ILCursor cursor = new(il);

            // bool isEnabled4 = solEditScrn.GetSolution().GetPuzzle().puzzleTip.HasValue() && solEditScrn.GetSimPlayState() == SimPlayState.Stopped;
            VariableReference isEnabled4Stack = null;
            cursor.TryGotoNext(MoveType.Before,
                // solEditScrn.GetSolution().GetPuzzle().puzzleTip.HasValue()
                static instr => instr.OpCode == OpCodes.Ldarg_0,
                static instr => instr.OpCode == OpCodes.Ldfld, //("SolutionEditorPanel", "solEditScrn"),
                static instr => instr.OpCode == OpCodes.Callvirt, //("SolutionEditorBase", "GetSolution"),
                static instr => instr.OpCode == OpCodes.Callvirt, //("Solution", "GetPuzzle"),
                static instr => instr.OpCode == OpCodes.Ldflda, //("Puzzle", "puzzleTip"),
                static instr => instr.OpCode == OpCodes.Call, //("Maybe<Tip>", "HasValue"),
                static instr => instr.OpCode == OpCodes.Brfalse_S, //(out ILLabel a),         // ~IL_23fa
                                                                   // solEditScrn.GetSimPlayState() == SimPlayState.Stopped
                static instr => instr.OpCode == OpCodes.Ldarg_0, //(),
                static instr => instr.OpCode == OpCodes.Ldfld, //("SolutionEditorPanel", "solEditScrn"),
                static instr => instr.OpCode == OpCodes.Callvirt, //("SolutionEditorBase", "GetSimPlayState"),
                static instr => instr.OpCode == OpCodes.Ldc_I4_0, //(0),
                static instr => instr.OpCode == OpCodes.Ceq, //(),
                static instr => instr.OpCode == OpCodes.Br_S, //(out ILLabel b),              // ~IL_23fb
                static instr => instr.OpCode == OpCodes.Ldc_I4_0, //(0),
                instr =>
                {
                    if (instr.OpCode == OpCodes.Stloc_S)
                    {
                        isEnabled4Stack = (VariableReference)instr.Operand; // ~152
                        return true;
                    }
                    return false;
                }
            );

            Console.WriteLine($"[Sticky Fixes] isEnabled4 is at stack position {isEnabled4Stack.Index}, which should be somewhere near 152.");
            if (isEnabled4Stack.Index == -1) throw new SystemException("[Sticky Fixes] Failed to find isEnabled4 stack position. If you are seeing this, scream at me (hi30), please!!!!");

            // inject starts here v                                                     ... and the rest is already done.
            // bool isEnabled4 = (ses.partSelection.Enumerable().Count() == 1 && ... || ...
            cursor.EmitLdarg0();
            TypeDefinition solutionEditorPanel = MonoModRule.Modder.FindType("SolutionEditorPanel").Resolve();
            cursor.EmitLdfld(solutionEditorPanel.Fields.First(m => m.Name == "solEditScrn"));
            TypeDefinition sepp = MonoModRule.Modder.FindType("SolutionEditorProgramPanel").Resolve();
            cursor.EmitCallvirt(sepp.FindMethod("StickyFixes_ValidSelection").Resolve());

            ILCursor grabber = new(il);
            grabber.GotoNext(MoveType.Before,
                static instr => instr.OpCode == OpCodes.Ldarg_0, //(),
                static instr => instr.OpCode == OpCodes.Ldfld, //("SolutionEditorPanel", "solEditScrn"),
                static instr => instr.OpCode == OpCodes.Callvirt, //("SolutionEditorBase", "GetSimPlayState"),
                static instr => instr.OpCode == OpCodes.Ldc_I4_0, //(0),
                static instr => instr.OpCode == OpCodes.Ceq, //(),
                static instr => instr.OpCode == OpCodes.Br_S, //(out ILLabel b),              // ~IL_23fb
                static instr => instr.OpCode == OpCodes.Ldc_I4_0 //(0),
            );
            ILLabel sps = grabber.MarkLabel();
            cursor.Emit(OpCodes.Brtrue, sps);

            // now go to inside the if statement and overwrite logic
            cursor.GotoNext(MoveType.After,
                static instr => instr.OpCode == OpCodes.Call,
                static instr => instr.OpCode == OpCodes.Callvirt,
                static instr => instr.OpCode == OpCodes.Brfalse_S
            );

            // remove the below line from the if block:
            // GameLogic.instance.PushScreen(new PuzzleTipScreen(solEditScrn.GetSolution().GetPuzzle().puzzleTip.GetValue()));
            cursor.RemoveRange(9);

            // call custom function instead
            cursor.EmitLdarg0();
            cursor.EmitLdfld(solutionEditorPanel.Fields.First(m => m.Name == "solEditScrn"));
            cursor.EmitCallvirt(sepp.FindMethod("StickyFixes_ShowTip").Resolve());

        });
    }

    public static bool StickyFixes_ValidSelection(SolutionEditorScreen ses)
    {
        // StickyFixes.StickyFixes.Instance.Log.Info($"Working Dictionary Keys: {PartTipDictionary.Keys.Count}");
        // if (ses.partSelection.Enumerable().Count() >= 1)
        // {
        //     StickyFixes.StickyFixes.Instance.Log.Info($"Working part tip: {((patch_PartType)(object) ses.partSelection.Enumerable().ElementAt(0).GetType()).tip != null}");
        // }
        return ses.partSelection.Enumerable().Count() == 1 && ((patch_PartType)(object) ses.partSelection.Enumerable().ElementAt(0).GetType()).tip != null;
    }

    public static void StickyFixes_ShowTip(SolutionEditorScreen ses) {
        StickyFixes.StickyFixes.Instance.Log.Info("Showing tooltip");
        if (StickyFixes_ValidSelection(ses))
        {
            // GameLogic.instance.PushScreen(new PuzzleTipScreen());
            StickyFixes.StickyFixes.Instance.Log.Info("Showing glyph tooltip");
            GameLogic.instance.PushScreen(new PuzzleTipScreen(((patch_PartType)(object) ses.partSelection.Enumerable().ElementAt(0).GetType()).tip));
        } else {
            StickyFixes.StickyFixes.Instance.Log.Info("Showing puzzle tooltip");
            GameLogic.instance.PushScreen(new PuzzleTipScreen(ses.GetSolution().GetPuzzle().puzzleTip.GetValue()));
        }
    }
}
