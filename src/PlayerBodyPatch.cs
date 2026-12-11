using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using Spt50;

using ResourceKeys = Il2CppSystem.Collections.Generic.IEnumerable<EFT.ResourceKey>;
using ResourceKeyList = Il2CppSystem.Collections.Generic.List<EFT.ResourceKey>;

namespace Transmog
{
	public class PlayerBodyPatch
	{
		public void Enable()
		{
			new PlayerBodyInitPatch().Enable();
			new PrefabPathsPatch().Enable();
			new HideSkinsForGymPatch().Enable();
		}

		/// <summary>레이드·은신처 안 내 몸. 메뉴 미리보기 몸에는 Player가 없으므로 여기서 걸러진다.</summary>
		private class PlayerBodyInitPatch : ModulePatch
		{
			protected override MethodBase GetTargetMethod() =>
				AccessTools.FirstMethod(typeof(PlayerBody), m => m.Name == nameof(PlayerBody.Init) && m.GetParameters().Length == 8);

			[PatchPrefix]
			public static void Prefix(PlayerBody __instance, ref InventoryEquipment __1)
			{
				var player = __instance.GetComponentInParent<Player>(true);
				if (player == null || player.Profile == null || __1 == null) return;

				// Fix game freezing on side selection
				if (Plugin.GetPlayerPmcProfile() == null)
				{
					Plugin.LogDebug("Skip side selection view");
					return;
				}
				Plugin.GetPlayerScavProfile();

				if (!Plugin.AffectIngameModel.Value || !Plugin.costumes.TryGetValue(player.ProfileId, out Plugin.CostumeItem[] costumes)) return;
				Plugin.LogDebug("Found local player's PlayerBody.");
				var newEquipments = __1.CloneVisibleItem();
				foreach (var visualSlot in InventoryEquipment.AllVisualSlotNames)
				{
					if (Plugin.ToSlotType(visualSlot, out var slotType) && costumes[(int)slotType].HasEffect())
					{
						Plugin.LogDebug($"Apply transmog to {slotType} slot.");
						costumes[(int)slotType].AffectSlot(newEquipments.GetSlot(visualSlot));
					}
				}
				__1 = newEquipments;
			}

			[PatchPostfix]
			public static void Postfix(PlayerBody __instance)
			{
				Plugin.LogDebug(__instance.GetSlotViewsDebugString());
			}
		}

		/// <summary>
		/// Tell the game to load the resources of transmog.
		/// </summary>
		private class PrefabPathsPatch : ModulePatch
		{
			protected override MethodBase GetTargetMethod() =>
				AccessTools.Method(typeof(Profile), nameof(Profile.GetAllPrefabPaths));

			[PatchPostfix]
			public static void Postfix(ref ResourceKeys __result, Profile __instance)
			{
				if (__result == null || !Plugin.costumes.TryGetValue(__instance.Id, out Plugin.CostumeItem[] costumes)) return;
				Plugin.LogDebug($"Append transmog resources to {__instance.CorrectedNickname}.");
				var keys = new ResourceKeyList(__result);
				foreach (var costume in costumes)
				{
					var item = costume.Get();
					if (item == null) continue;
					// 헬멧에 달린 바이저처럼 끼워진 부품도 함께 불러온다
					foreach (var part in item.GetAllItems().ToManagedList())
						foreach (var key in part.Template.AllResources.ToManagedList())
							keys.Add(key);
				}
				__result = keys.Cast<ResourceKeys>();
			}
		}

		/// <summary>
		/// Fix game freezing when players who hiding their backpack take exercise.
		/// </summary>
		private class HideSkinsForGymPatch : ModulePatch
		{
			protected override MethodBase GetTargetMethod() =>
				AccessTools.Method(typeof(HideoutPlayerOwner), nameof(HideoutPlayerOwner.HideSkinsForGym));

			[PatchPrefix]
			public static bool Prefix(HideoutPlayerOwner __instance, bool __0)
			{
				var player = __instance.HideoutPlayer;
				player.PlayerBones.HolsterPrimary.gameObject.SetActive(!__0);
				player.PlayerBones.HolsterSecondary.gameObject.SetActive(!__0);
				if (player.PlayerBody.SlotViews.TryGetByKey(EquipmentSlot.Backpack, out var slotView) &&
				    slotView.ContainedItem?.Value != null &&
				    slotView.ParentedModel?.Value != null)
				{
					slotView.ParentedModel.Value.SetActive(!__0);
				}
				return false;
			}
		}
	}
}
