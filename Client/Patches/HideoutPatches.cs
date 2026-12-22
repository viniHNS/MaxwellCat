using System;
using System.Reflection;
using EFT;
using EFT.Hideout;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace viniHNS.MaxwellCat.Patches
{
    // Runs once per hideout scene load, after the areas got their profile data.
    public class HideoutAwakePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutController), nameof(HideoutController.HideoutAwake));
        }

        [PatchPostfix]
        private static void Postfix(HideoutController __instance)
        {
            try
            {
                MaxwellSpawner.Attach(__instance);
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"Could not set Maxwell up in the hideout: {ex}");
            }
        }
    }

    // The game only builds hideout actions for its own interactable types and throws on
    // anything else, so Maxwell's menu is built here.
    public class HideoutActionsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InteractionContextHelper), nameof(InteractionContextHelper.GetAvailableHideoutActions));
        }

        [PatchPrefix]
        private static bool Prefix(ref AvailableInteractionState __result, HideoutPlayerOwner owner, IInteractive interactive)
        {
            var cat = interactive?.TryCast<MaxwellCat>();
            if (cat == null)
            {
                return true;
            }

            var actions = new Il2CppSystem.Collections.Generic.List<InteractionAction>();
            actions.Add(new InteractionAction
            {
                Name = cat.IsDancing ? "Stop Maxwell" : "Pet Maxwell",
                Action = new Action(cat.Toggle)
            });
            __result = new AvailableInteractionState { Actions = actions };
            return false;
        }
    }

    // Going back to the main menu only hides the hideout: the scene stays loaded and active,
    // and the song would keep playing over the menu.
    public class HideHideoutPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(TarkovApplication.HideoutController), nameof(TarkovApplication.HideoutController.HideHideout));
        }

        [PatchPostfix]
        private static void Postfix()
        {
            if (MaxwellCat.Instance != null)
            {
                MaxwellCat.Instance.StopDance();
            }
        }
    }
}
