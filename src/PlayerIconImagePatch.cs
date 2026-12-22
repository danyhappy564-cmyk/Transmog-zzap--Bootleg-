using System.Reflection;
using EFT;
using HarmonyLib;
using PlayerIcons;

namespace Transmog
{
	/// <summary>작은 초상 그림. 원래 함수는 장비를 복제해 다음 함수로 넘기기만 하므로, 바꾼 장비로 대신 넘긴다.</summary>
	public class PlayerIconImagePatch : ModulePatch
	{
		protected override MethodBase GetTargetMethod() =>
			AccessTools.Method(typeof(PlayerIconImage), nameof(PlayerIconImage.SetPresetIcon), new[] { typeof(Profile) });

		[PatchPrefix]
		public static bool Prefix(PlayerIconImage __instance, Profile __0)
		{
			if (__0 == null) return true;
			__instance.SetPresetIcon(__0.Customization, Plugin.CloneAndModifyEquipmentClass(__0.Inventory.Equipment));
			return false;
		}
	}
}
