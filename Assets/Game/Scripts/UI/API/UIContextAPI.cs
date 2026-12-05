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
		public static readonly int MovePad; // Joystick
		public static readonly int LookPad; // Joystick
		public static readonly int Character; // IGameEntity

		static UIContextAPI()
		{
			//Values
			DamageLevelView = NameToId(nameof(DamageLevelView));
			HealthView = NameToId(nameof(HealthView));
			AmmoView = NameToId(nameof(AmmoView));
			ScoreView = NameToId(nameof(ScoreView));
			MovePad = NameToId(nameof(MovePad));
			LookPad = NameToId(nameof(LookPad));
			Character = NameToId(nameof(Character));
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

		#region MovePad

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Joystick GetMovePad(this IGameUI entity) => entity.GetValue<Joystick>(MovePad);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetMovePad(this IGameUI entity, out Joystick value) => entity.TryGetValue(MovePad, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddMovePad(this IGameUI entity, Joystick value) => entity.AddValue(MovePad, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasMovePad(this IGameUI entity) => entity.HasValue(MovePad);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelMovePad(this IGameUI entity) => entity.DelValue(MovePad);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetMovePad(this IGameUI entity, Joystick value) => entity.SetValue(MovePad, value);

		#endregion

		#region LookPad

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Joystick GetLookPad(this IGameUI entity) => entity.GetValue<Joystick>(LookPad);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetLookPad(this IGameUI entity, out Joystick value) => entity.TryGetValue(LookPad, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddLookPad(this IGameUI entity, Joystick value) => entity.AddValue(LookPad, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasLookPad(this IGameUI entity) => entity.HasValue(LookPad);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelLookPad(this IGameUI entity) => entity.DelValue(LookPad);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLookPad(this IGameUI entity, Joystick value) => entity.SetValue(LookPad, value);

		#endregion

		#region Character

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IGameEntity GetCharacter(this IGameUI entity) => entity.GetValue<IGameEntity>(Character);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetCharacter(this IGameUI entity, out IGameEntity value) => entity.TryGetValue(Character, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddCharacter(this IGameUI entity, IGameEntity value) => entity.AddValue(Character, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasCharacter(this IGameUI entity) => entity.HasValue(Character);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelCharacter(this IGameUI entity) => entity.DelValue(Character);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetCharacter(this IGameUI entity, IGameEntity value) => entity.SetValue(Character, value);

		#endregion
    }
}
