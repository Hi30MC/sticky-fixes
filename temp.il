// num38 += 59;
IL_23c7: ldloc.s 149 // load num38
IL_23c9: ldc.i4.s 59 // load constant 59
IL_23cb: add         // add
IL_23cc: stloc.s 149 // store in num38

// bool isEnabled4 = solEditScrn.GetSolution().GetPuzzle().puzzleTip.HasValue() && solEditScrn.GetSimPlayState() == SimPlayState.Stopped;
IL_23ce: ldarg.0                                                            // load deltaTime
IL_23cf: ldfld class SolutionEditorScreen SolutionEditorPanel::solEditScrn  // load solEditScrn
IL_23d4: callvirt instance class Solution SolutionEditorBase::GetSolution() // .GetSolution()
IL_23d9: callvirt instance class Puzzle Solution::GetPuzzle()               // .GetPuzzle()
IL_23de: ldflda valuetype Maybe`1<class Tip> Puzzle::puzzleTip              // .puzzleTip
IL_23e3: call instance bool valuetype Maybe`1<class Tip>::HasValue()        // .HasValue()
IL_23e8: brfalse.s IL_23fa                                                  // if HasValue is false, skip to IL_23fa (load false)

IL_23ea: ldarg.0                                                                        // load deltaTime
IL_23eb: ldfld class SolutionEditorScreen SolutionEditorPanel::solEditScrn              // load solEditScrn
IL_23f0: callvirt instance valuetype SimPlayState SolutionEditorBase::GetSimPlayState() // .GetSimPlayState() (enum 0-3, 0 is stopped)
IL_23f5: ldc.i4.0                                                                       // load 0000
IL_23f6: ceq                                                                            // equal?
IL_23f8: br.s IL_23fb                                                                   // always branch to IL_23fb (previous was true, and truth value on stack
                                                                                        // is the same as what this returns)
IL_23fa: ldc.i4.0                                                                       // load 0000
IL_23fb: stloc.s 152                                                                    // store isEnabled4 into 152

// injection point
ldloc.s 152                                                                             // load isEnabled4
ldfld class SolutionEditorScreen SolutionEditorPanel::solEditScrn                       // load solEditScrn
callvirt instance valuetype bool SolutionEditorProgramPanel::StickyFixes_GlyphTip       // call StickyFixes_GlyphTip(SolutionEditorScreen ses) -> bool
ceq                                                                                     // equal?
stloc.s 152                                                                             // store isEnabled4 back into 152

// if (ToolButton(Assets.textures.solution_editor.program_panel.tip_icon, new Vector2(InputManager.screenSize.X + (float)num38, 266f), isEnabled4, isPressed: false, isBlinking: false, Translations.Translate("Show Information"), Translations.Translate("Displays the information shown when first starting this puzzle."), MaybeHelper.empty))
IL_23fd: ldarg.0                                                                                                                    // load deltaTime
IL_23fe: ldsfld class TextureAssets Assets::textures                                                                                // load Assets.textures
IL_2403: ldfld class TextureAssets/SolutionEditorTextures TextureAssets::solution_editor                                            // ...
IL_2408: ldfld class TextureAssets/SolutionEditorTextures/ProgramPanelTextures TextureAssets/SolutionEditorTextures::program_panel  //
IL_240d: ldfld class Texture TextureAssets/SolutionEditorTextures/ProgramPanelTextures::tip_icon                                    //
