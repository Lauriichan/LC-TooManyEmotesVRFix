using HarmonyLib;
using LCVR.Managers;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using TooManyEmotesVRFix.Tools;

namespace TooManyEmotesVRFix.Patches
{
    public static class LVCR_Compat_Patches
    {
        public static void Apply(Harmony harmony)
        {
            harmony.Patch(Reflection.Method("TooManyEmotes.Compatibility.LCVR_Compat", "get_LoadedAndEnabled"), transpiler: PatchHelper.Method(() => GetterTranspiler(null, null)));
        }

        private static IEnumerable<CodeInstruction> GetterTranspiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> output = new List<CodeInstruction>();
            foreach (var instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Call && instruction.operand is MethodInfo info && info.Name.Equals("get_VRModeEnabled"))
                {
                    instruction.operand = Reflection.Method("TooManyEmotesVRFix.Patches.LVCR_Compat_Hook", "IsInVr");
                }
                output.Add(instruction);
            }
            return output;
        }
    }

    public static class LVCR_Compat_Hook
    {
        public static bool IsInVr()
        {
            return VRSession.InVR;
        }
        
    }
}
