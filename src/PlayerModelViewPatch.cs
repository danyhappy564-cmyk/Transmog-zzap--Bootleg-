using System.Reflection;
using EFT;
using EFT.UI;
using EFT.UI.Matchmaker;
using HarmonyLib;
using Spt50;

namespace Transmog
{
	/// <summary>메뉴·탭 화면의 내 캐릭터.</summary>
	public class PlayerModelViewPatch : ModulePatch
	{
		protected override MethodBase GetTargetMethod() =>
			AccessTools.FirstMethod(typeof(PlayerModelView), m => m.Name == nameof(PlayerModelView.Show) &&
				m.GetParameters().Length == 6 && m.GetParameters()[0].ParameterType == typeof(PlayerVisualRepresentation));

		[PatchPrefix]
		public static void Prefix(PlayerModelView __instance, ref PlayerVisualRepresentation __0)
		{
			if (__0 == null) return;
			if (Plugin.GetPlayerPmcProfile() == null)
			{
				Plugin.LogDebug("Skip side selection view");
				return;
			}
			bool isScav = __0.Info.Side == EPlayerSide.Savage;
			if (IsClothingPreview(__instance))
			{
				Plugin.LogDebug("Skip clothing shopping view");
				return;
			}
			if (isScav && Plugin.DisableScavTransmogInLobby.Value && IsScavInLobby(__instance))
			{
				Plugin.LogDebug("Skip scav in the lobby");
				return;
			}
			var player = isScav ? Plugin.GetPlayerScavProfile() : Plugin.GetPlayerPmcProfile();
			if (player == null) return;
			var playerName = isScav ? player.CorrectedNickname : player.Nickname;
			if (__0.Info.CorrectedNickname != playerName)
			{
				Plugin.LogDebug($"Not same one: {__0.Info.CorrectedNickname} vs {playerName}");
				return;
			}
			__0 = new PlayerVisualRepresentation(__0.Info, __0.Customization, Plugin.CloneAndModifyEquipmentClass(__0.Equipment, isScav));
		}

		// 옷 가게에서 장비를 벗긴 미리보기에는 장비 겉모습을 씌우지 않는다(장비를 입힌 미리보기에는 씌운다)
		private static bool IsClothingPreview(PlayerModelView view)
		{
			var screen = view.GetComponentInParent<TacticalClothingView>(true);
			return screen != null && Il2.Same(screen._playerModelView, view) && !screen._fullyEquipped;
		}

		private static bool IsScavInLobby(PlayerModelView view)
		{
			var screen = view.GetComponentInParent<MatchMakerSideSelectionScreen>(true);
			return screen != null && Il2.Same(screen._savageModelView, view);
		}
	}
}
