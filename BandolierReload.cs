using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Weapons;

namespace SulfurEquipmentAdditions;

[HarmonyPatch]
internal static class BandolierReload
{
    private const string ReloadSpeedField = "reloadSpeed";
    private const string ReloadTimeField = "fReloadTime";
    private static readonly AccessTools.FieldRef<Weapon, float> BaseReloadSpeed =
        AccessTools.FieldRefAccess<Weapon, float>(ReloadSpeedField);
    private static readonly AccessTools.FieldRef<Weapon, float> BaseReloadTime =
        AccessTools.FieldRefAccess<Weapon, float>(ReloadTimeField);

    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.DeclaredMethod(typeof(Weapon), nameof(Weapon.Reload));
        yield return AccessTools.DeclaredMethod(typeof(Weapon), "UpdateAnimatorSettings");
        yield return AccessTools.EnumeratorMoveNext(AccessTools.DeclaredMethod(typeof(Weapon), "ReloadRoutine"));
    }

    // Read the multiplier when the reload speed is used. The weapon's cached speed,
    // including any Weapon Tiers and enchantment bonuses, is kept intact.
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions,
        MethodBase __originalMethod)
    {
        bool timedReload = __originalMethod.Name == "MoveNext";
        var field = AccessTools.DeclaredField(typeof(Weapon), timedReload ? ReloadTimeField : ReloadSpeedField);
        var replacement = AccessTools.DeclaredMethod(typeof(BandolierReload),
            timedReload ? nameof(ReloadDuration) : nameof(ReloadSpeed));
        int replacements = 0;
        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Ldfld && Equals(instruction.operand, field))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = replacement;
                replacements++;
            }
            yield return instruction;
        }
        if (replacements != 1)
            throw new InvalidOperationException($"Unexpected reload code in {__originalMethod}.");
    }

    private static float ReloadSpeed(Weapon weapon) => BaseReloadSpeed(weapon) * EquippedMultiplier(weapon);

    private static float ReloadDuration(Weapon weapon) => BaseReloadTime(weapon) / EquippedMultiplier(weapon);

    private static float EquippedMultiplier(Weapon weapon)
    {
        var player = weapon.owningPlayer;
        if (player == null)
            return 1f;

        var game = StaticInstance<GameManager>.Instance;
        if (game == null || game.PlayerScript != player)
            return 1f;

        return CustomItems.IsEquipped(game, Bandolier.Definition) ? Bandolier.ReloadMultiplier : 1f;
    }
}
