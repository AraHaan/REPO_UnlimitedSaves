namespace UnlimitedSaves;
using HarmonyLib;

[HarmonyPatch(typeof(MenuPageSaves), nameof(MenuPageSaves.OnNewGame))]
public class RemoveSaves
{
    private static bool Prefix(MenuPageSaves __instance)
    {
        if (SemiFunc.MainMenuIsMultiplayer())
            SemiFunc.MenuActionHostGame();
        else
            SemiFunc.MenuActionSingleplayerGame();
        return false;
    }
}