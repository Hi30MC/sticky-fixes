using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

#pragma warning disable IDE1006

class patch_PuzzleTipScreen
{
    [MonoModILInject(".ctor")]
    public static void PatchPuzzleTipScreen(MethodDefinition method, CustomAttribute attribute)
    {
        Console.WriteLine("[Sticky Fixes] Patching PuzzleTipScreen");

        // throw if method body is empty; nothing to check!
        if (!method.HasBody)
        {
            throw new Exception("[Sticky Fixes] Unable to patch. (no body)");
        }

        ILCursor cursor = new(new ILContext(method));

        cursor.GotoNext(MoveType.After,
            instr => instr.MatchCall("Utils", "AssertOrThrow"),
            instr => instr.OpCode == OpCodes.Ldarg_0,
            instr => instr.OpCode == OpCodes.Ldloca_S,
            instr => instr.OpCode == OpCodes.Call,
            instr => instr.OpCode == OpCodes.Stfld
        );
        cursor.Remove();
        cursor.EmitLdarg1();

        TypeDefinition tipTypeDefn = MonoModRule.Modder.FindType("Tip").Resolve();
        cursor.EmitLdfld(tipTypeDefn.Fields.First(f => f.Name == "simulationOffset"));

        Console.WriteLine("[Sticky Fixes] wrote position shifting");
//         cursor.GotoNext(MoveType.After,
//             instr => instr.OpCode == OpCodes.Ldflda,
//             instr => instr.OpCode == OpCodes.Call
//         );
//
//         cursor.EmitLdarg1();
//         cursor.EmitLdfld(tipTypeDefn.Fields.First(f => f.Name == "scale"));
//         TypeDefinition vec2Defn = MonoModRule.Modder.FindType("Vector2").Resolve();
//         cursor.EmitCall(vec2Defn.Methods.First(m =>
//             m.Name == "op_Multiply" &&
//             m.Parameters.Count == 2 &&
//             m.Parameters[0].ParameterType.FullName == vec2Defn.FullName &&
//             m.Parameters[1].ParameterType.FullName == vec2Defn.FullName
//         ));

    }
}
