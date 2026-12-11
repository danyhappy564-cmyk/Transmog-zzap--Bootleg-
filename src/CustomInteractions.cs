// Custom Interactions (IcyClawz / IgorEisberg, University of Illinois/NCSA Open Source License)를
// 다시 쓴 내장판 — 전체 고지는 THIRD-PARTY-NOTICES.md 참고.
// 원본 모드가 설치돼 있어도 충돌하지 않도록 열쇠가 Transmog 것인 항목만 건드린다.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using Il2CppInterop.Runtime;
using UnityEngine;

using EmptyInteractions = EFT.UI.ContextInteractions<EFT.UI.BaseEmptyContextInteractions.EEmptyEnum>;

namespace Transmog.Interactions
{
	public interface ICustomInteractionsProvider
	{
		IEnumerable<CustomInteraction> GetCustomInteractions(ItemUiContext context, EItemViewType viewType, Item item);
	}

	public static class CustomInteractionsManager
	{
		internal static readonly LinkedList<ICustomInteractionsProvider> Providers = new LinkedList<ICustomInteractionsProvider>();

		public static void Register(ICustomInteractionsProvider provider)
		{
			if (!Providers.Contains(provider))
				Providers.AddLast(provider);
		}

		public static void EnablePatches()
		{
			new ItemUiContextPatch().Enable();
			new CreateDynamicContextButtonPatch().Enable();
		}
	}

	/// <summary>
	/// 메뉴 한 칸. 게임 쪽 메뉴 항목에는 열쇠만 넣고, 나머지(글자·동작·하위 메뉴)는 여기 C# 쪽에 둔다.
	/// </summary>
	public class CustomInteraction
	{
		private const int MaxLive = 512;
		private static readonly Dictionary<string, CustomInteraction> Live = new Dictionary<string, CustomInteraction>();
		private static readonly Queue<string> Order = new Queue<string>();
		private static long _next;

		internal readonly ItemUiContext Context;
		internal readonly string Key = $"Transmog.CustomInteractions.{_next++}";

		public CustomInteraction(ItemUiContext context)
		{
			Context = context;
		}

		public Func<string> Caption { get; set; }
		public Func<Sprite> Icon { get; set; }
		public Action Action { get; set; }
		public Func<IEnumerable<CustomInteraction>> SubMenu { get; set; }
		public Func<bool> Enabled { get; set; }
		public Func<string> Error { get; set; }

		internal static bool TryGet(string key, out CustomInteraction interaction)
		{
			interaction = null;
			return key != null && Live.TryGetValue(key, out interaction);
		}

		internal DynamicContextInteraction ToGame()
		{
			if (Live.TryAdd(Key, this))
			{
				Order.Enqueue(Key);
				if (Order.Count > MaxLive)
					Live.Remove(Order.Dequeue());
			}
			return new DynamicContextInteraction(Key, Key, null, null, null, null);
		}
	}

	/// <summary>아이템 우클릭 메뉴가 만들어질 때 등록된 제공자의 항목을 끼워 넣는다.</summary>
	internal class ItemUiContextPatch : ModulePatch
	{
		protected override MethodBase GetTargetMethod() =>
			AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.GetItemContextInteractions));

		[PatchPostfix]
		private static void Postfix(ContextInteractions<EItemInfoButton> __result, ItemUiContext __instance, ItemContext itemContext)
		{
			if (__result == null || itemContext?.Item == null)
				return;
			foreach (var provider in CustomInteractionsManager.Providers)
			{
				var interactions = provider.GetCustomInteractions(__instance, itemContext.ViewType, itemContext.Item);
				if (interactions == null)
					continue;
				foreach (var interaction in interactions)
					__result._dynamicInteractions[interaction.Key] = interaction.ToGame();
			}
		}
	}

	/// <summary>메뉴 버튼을 실제로 그릴 때, 우리 항목만 하위 메뉴가 되는 전용 버튼으로 바꿔 그린다.</summary>
	internal class CreateDynamicContextButtonPatch : ModulePatch
	{
		protected override MethodBase GetTargetMethod() =>
			AccessTools.Method(typeof(InteractionButtonsContainer), nameof(InteractionButtonsContainer.CreateDynamicContextButton));

		[PatchPrefix]
		private static bool Prefix(InteractionButtonsContainer __instance, DynamicContextInteraction interaction)
		{
			if (!CustomInteraction.TryGet(interaction.Key, out CustomInteraction ours))
				return true;
			AddCustomButton(__instance, ours);
			return false;
		}

		private static void AddCustomButton(InteractionButtonsContainer container, CustomInteraction interaction)
		{
			bool isInteractive = interaction.Enabled?.Invoke() ?? true;
			// 하위 메뉴 항목은 한 번만 만들어 둔다(Any 와 순회를 따로 돌리면 항목 객체가 두 번 생긴다).
			List<CustomInteraction> subMenu = interaction.SubMenu?.Invoke()?.ToList();
			bool hasSubMenu = subMenu != null && subMenu.Count > 0;

			SimpleContextMenuButton button = null;
			button = container.CreateContextButton(
				interaction.Key,
				interaction.Caption?.Invoke() ?? "",
				container._buttonTemplate,
				container._buttonsContainer,
				interaction.Icon?.Invoke(),
				(Action)(() =>
				{
					if (isInteractive)
						interaction.Action?.Invoke();
				}),
				(Action)(() =>
				{
					container._subMenuButton = button;
					container.CloseSubMenu();
					if (isInteractive && hasSubMenu)
					{
						EmptyInteractions subInteractions = CreateEmptyInteractions(interaction.Context);
						foreach (var sub in subMenu)
							subInteractions._dynamicInteractions[sub.Key] = sub.ToGame();
						container.SetSubInteractions(subInteractions);
					}
				}),
				hasSubMenu,
				!hasSubMenu);
			button.SetButtonInteraction(isInteractive
				? SuccessfulResult.New
				: new FailedResult(interaction.Error?.Invoke() ?? "", 0));
			container.BindButton(button);
		}

		// 항목이 하나도 없는 메뉴 자료. 부모 클래스는 추상이라 만들 수 없어서, 아이콘 없는 빈 메뉴로 쓸 수 있는 채팅 메뉴 객체를
		// 만들되 채팅 쪽 생성자(서버 목록 요청) 대신 부모 생성자만 부른다
		private static unsafe EmptyInteractions CreateEmptyInteractions(ItemUiContext context)
		{
			IntPtr instance = IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChatContextInteractions>.NativeClassPtr);
			IntPtr constructor = IL2CPP.il2cpp_class_get_method_from_name(Il2CppClassPointerStore<BaseEmptyContextInteractions>.NativeClassPtr, ".ctor", 1);
			IntPtr argument = IL2CPP.Il2CppObjectBaseToPtr(context);
			var result = new EmptyInteractions(instance);
			IntPtr exception = IntPtr.Zero;
			IL2CPP.il2cpp_runtime_invoke(constructor, instance, (void**)&argument, ref exception);
			Il2CppException.RaiseExceptionIfNecessary(exception);
			return result;
		}
	}
}
