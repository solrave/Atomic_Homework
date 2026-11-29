/**
* Code generation. Don't modify! 
**/

using Atomic.Entities;
using static Atomic.Entities.EntityNames;
using System.Runtime.CompilerServices;
#if UNITY_EDITOR
using UnityEditor;
#endif
using Game;
using Game.UI;

namespace Game
{
#if UNITY_EDITOR
	[InitializeOnLoad]
#endif
	public static class UIContextAPI
	{
		///Values
		public static readonly int DamageLevelView; // DamageLevelView
		public static readonly int HealthView; // StatView
		public static readonly int AmmoView; // StatView
		public static readonly int ScoreView; // StatView

		static UIContextAPI()
		{
			//Values
			DamageLevelView = NameToId(nameof(DamageLevelView));
			HealthView = NameToId(nameof(HealthView));
			AmmoView = NameToId(nameof(AmmoView));
			ScoreView = NameToId(nameof(ScoreView));
		}


		///Value Extensions

		#region DamageLevelView

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static DamageLevelView GetDamageLevelView(this IGameUI entity) => entity.GetValue<DamageLevelView>(DamageLevelView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetDamageLevelView(this IGameUI entity, out DamageLevelView value) => entity.TryGetValue(DamageLevelView, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddDamageLevelView(this IGameUI entity, DamageLevelView value) => entity.AddValue(DamageLevelView, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasDamageLevelView(this IGameUI entity) => entity.HasValue(DamageLevelView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelDamageLevelView(this IGameUI entity) => entity.DelValue(DamageLevelView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetDamageLevelView(this IGameUI entity, DamageLevelView value) => entity.SetValue(DamageLevelView, value);

		#endregion

		#region HealthView

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static StatView GetHealthView(this IGameUI entity) => entity.GetValue<StatView>(HealthView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetHealthView(this IGameUI entity, out StatView value) => entity.TryGetValue(HealthView, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddHealthView(this IGameUI entity, StatView value) => entity.AddValue(HealthView, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasHealthView(this IGameUI entity) => entity.HasValue(HealthView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelHealthView(this IGameUI entity) => entity.DelValue(HealthView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetHealthView(this IGameUI entity, StatView value) => entity.SetValue(HealthView, value);

		#endregion

		#region AmmoView

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static StatView GetAmmoView(this IGameUI entity) => entity.GetValue<StatView>(AmmoView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetAmmoView(this IGameUI entity, out StatView value) => entity.TryGetValue(AmmoView, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddAmmoView(this IGameUI entity, StatView value) => entity.AddValue(AmmoView, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAmmoView(this IGameUI entity) => entity.HasValue(AmmoView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAmmoView(this IGameUI entity) => entity.DelValue(AmmoView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetAmmoView(this IGameUI entity, StatView value) => entity.SetValue(AmmoView, value);

		#endregion

		#region ScoreView

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static StatView GetScoreView(this IGameUI entity) => entity.GetValue<StatView>(ScoreView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetScoreView(this IGameUI entity, out StatView value) => entity.TryGetValue(ScoreView, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddScoreView(this IGameUI entity, StatView value) => entity.AddValue(ScoreView, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasScoreView(this IGameUI entity) => entity.HasValue(ScoreView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelScoreView(this IGameUI entity) => entity.DelValue(ScoreView);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetScoreView(this IGameUI entity, StatView value) => entity.SetValue(ScoreView, value);

		#endregion
    }
}
