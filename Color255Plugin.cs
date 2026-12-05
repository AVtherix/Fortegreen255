using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

[BepInPlugin("com.starlight.color255button", "Fortegreen 255 Button", "1.0.0")]
public class Color255Plugin : BasePlugin
{
    public override void Load()
    {
        var harmony = new Harmony("com.starlight.color255button");
        harmony.PatchAll();
    }
}

[HarmonyPatch(typeof(PlayerTab), nameof(PlayerTab.OnEnable))]
public static class AddColor255ButtonPatch
{
    public static void Postfix(PlayerTab __instance)
    {
        if (__instance.transform.Find("Color255Button") != null)
            return;

        if (__instance.ColorChips == null || __instance.ColorChips.Count == 0)
            return;

        ColorChip template = __instance.ColorChips[0];
        ColorChip fortegreenChip = Object.Instantiate(template, __instance.transform);
        fortegreenChip.name = "Color255Button";

        ColorChip lastChip = __instance.ColorChips[__instance.ColorChips.Count - 1];
        fortegreenChip.transform.localPosition = new Vector3(
            lastChip.transform.localPosition.x + 0.6f,
            lastChip.transform.localPosition.y,
            lastChip.transform.localPosition.z
        );

        // Updated for newer Among Us where Inner is a HatParent
        if (fortegreenChip.Inner.FrontLayer != null)
            fortegreenChip.Inner.FrontLayer.color = new Color32(29, 152, 83, 255);

        fortegreenChip.Button.OnClick = new UnityEngine.UI.Button.ButtonClickedEvent();
        fortegreenChip.Button.OnClick.AddListener((UnityAction)(() =>
        {
            if (PlayerControl.LocalPlayer != null)
            {
                PlayerControl.LocalPlayer.CmdCheckColor(255);
            }
        }));
    }
}
