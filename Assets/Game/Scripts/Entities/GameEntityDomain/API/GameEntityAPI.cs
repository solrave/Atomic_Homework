/**
* Code generation. Don't modify! 
**/

using Atomic.Entities;
using static Atomic.Entities.EntityNames;
using System.Runtime.CompilerServices;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using Atomic.Elements;
using System.Collections.Generic;
using Unity.Mathematics;
using Game;

namespace Game
{
#if UNITY_EDITOR
	[InitializeOnLoad]
#endif
	public static class GameEntityAPI
	{

		///Tags
		public static readonly int Player;
		public static readonly int Damageable;
		public static readonly int Alive;
		public static readonly int Enemy;
		public static readonly int Pickup;

		///Values
		public static readonly int Animator; // Animator
		public static readonly int Effects; // IReactiveList<Effect>
		public static readonly int EffectRunner; // EffectRunner
		public static readonly int MoveRequest; // IRequest<Vector3>
		public static readonly int MoveCommand; // ICommand<Vector3,float>
		public static readonly int LookDirection; // IVariable<Vector3>
		public static readonly int MoveSpeed; // IVariable<float>
		public static readonly int RotationSpeed; // IVariable<float>
		public static readonly int Rigidbody; // Rigidbody
		public static readonly int Transform; // Transform
		public static readonly int Position; // IValue<Vector3>
		public static readonly int SpeedMultiplier; // IExpression<float>
		public static readonly int MoveDuration; // Const<float>
		public static readonly int MoveTime; // IVariable<float>
		public static readonly int CurrentHealth; // IReactiveVariable<float>
		public static readonly int MaxHealth; // IValue<float>
		public static readonly int HitCollider; // Collider
		public static readonly int TakeDamageRequest; // IRequest<float>
		public static readonly int TakeDamageCommand; // ICommand<float>
		public static readonly int Damage; // IVariable<int>
		public static readonly int HitStunned; // IValue<bool>
		public static readonly int AttackRequest; // IRequest<Vector3>
		public static readonly int AttackCommand; // ICommand<Vector3>
		public static readonly int AttackStartedEvent; // IEvent
		public static readonly int AttackInProgress; // IValue<bool>
		public static readonly int Weapon; // IVariable<IGameEntity>
		public static readonly int Ammo; // IReactiveVariable<float>
		public static readonly int HitDelay; // DownTimer
		public static readonly int LifeTime; // DownTimer
		public static readonly int Trigger; // TriggerEvents
		public static readonly int DespawnEvent; // IEvent
		public static readonly int SphereCastRadius; // Const<float>
		public static readonly int SphereCastDistance; // Const<float>
		public static readonly int LayerMask; // Const<LayerMask>
		public static readonly int TriggerEnemies; // List<GameEntity>
		public static readonly int Target; // IVariable<IGameEntity>
		public static readonly int AttackDistance; // Const<float>
		public static readonly int PickupRequest; // IRequest<IGameEntity>
		public static readonly int PickupCommand; // ICommand<IGameEntity>
		public static readonly int Amount; // Const<int>

		static GameEntityAPI()
		{
			//Tags
			Player = NameToId(nameof(Player));
			Damageable = NameToId(nameof(Damageable));
			Alive = NameToId(nameof(Alive));
			Enemy = NameToId(nameof(Enemy));
			Pickup = NameToId(nameof(Pickup));

			//Values
			Animator = NameToId(nameof(Animator));
			Effects = NameToId(nameof(Effects));
			EffectRunner = NameToId(nameof(EffectRunner));
			MoveRequest = NameToId(nameof(MoveRequest));
			MoveCommand = NameToId(nameof(MoveCommand));
			LookDirection = NameToId(nameof(LookDirection));
			MoveSpeed = NameToId(nameof(MoveSpeed));
			RotationSpeed = NameToId(nameof(RotationSpeed));
			Rigidbody = NameToId(nameof(Rigidbody));
			Transform = NameToId(nameof(Transform));
			Position = NameToId(nameof(Position));
			SpeedMultiplier = NameToId(nameof(SpeedMultiplier));
			MoveDuration = NameToId(nameof(MoveDuration));
			MoveTime = NameToId(nameof(MoveTime));
			CurrentHealth = NameToId(nameof(CurrentHealth));
			MaxHealth = NameToId(nameof(MaxHealth));
			HitCollider = NameToId(nameof(HitCollider));
			TakeDamageRequest = NameToId(nameof(TakeDamageRequest));
			TakeDamageCommand = NameToId(nameof(TakeDamageCommand));
			Damage = NameToId(nameof(Damage));
			HitStunned = NameToId(nameof(HitStunned));
			AttackRequest = NameToId(nameof(AttackRequest));
			AttackCommand = NameToId(nameof(AttackCommand));
			AttackStartedEvent = NameToId(nameof(AttackStartedEvent));
			AttackInProgress = NameToId(nameof(AttackInProgress));
			Weapon = NameToId(nameof(Weapon));
			Ammo = NameToId(nameof(Ammo));
			HitDelay = NameToId(nameof(HitDelay));
			LifeTime = NameToId(nameof(LifeTime));
			Trigger = NameToId(nameof(Trigger));
			DespawnEvent = NameToId(nameof(DespawnEvent));
			SphereCastRadius = NameToId(nameof(SphereCastRadius));
			SphereCastDistance = NameToId(nameof(SphereCastDistance));
			LayerMask = NameToId(nameof(LayerMask));
			TriggerEnemies = NameToId(nameof(TriggerEnemies));
			Target = NameToId(nameof(Target));
			AttackDistance = NameToId(nameof(AttackDistance));
			PickupRequest = NameToId(nameof(PickupRequest));
			PickupCommand = NameToId(nameof(PickupCommand));
			Amount = NameToId(nameof(Amount));
		}


		///Tag Extensions

		#region Player

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasPlayerTag(this IGameEntity entity) => entity.HasTag(Player);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool AddPlayerTag(this IGameEntity entity) => entity.AddTag(Player);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelPlayerTag(this IGameEntity entity) => entity.DelTag(Player);

		#endregion

		#region Damageable

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasDamageableTag(this IGameEntity entity) => entity.HasTag(Damageable);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool AddDamageableTag(this IGameEntity entity) => entity.AddTag(Damageable);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelDamageableTag(this IGameEntity entity) => entity.DelTag(Damageable);

		#endregion

		#region Alive

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAliveTag(this IGameEntity entity) => entity.HasTag(Alive);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool AddAliveTag(this IGameEntity entity) => entity.AddTag(Alive);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAliveTag(this IGameEntity entity) => entity.DelTag(Alive);

		#endregion

		#region Enemy

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasEnemyTag(this IGameEntity entity) => entity.HasTag(Enemy);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool AddEnemyTag(this IGameEntity entity) => entity.AddTag(Enemy);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelEnemyTag(this IGameEntity entity) => entity.DelTag(Enemy);

		#endregion

		#region Pickup

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasPickupTag(this IGameEntity entity) => entity.HasTag(Pickup);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool AddPickupTag(this IGameEntity entity) => entity.AddTag(Pickup);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelPickupTag(this IGameEntity entity) => entity.DelTag(Pickup);

		#endregion


		///Value Extensions

		#region Animator

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Animator GetAnimator(this IGameEntity entity) => entity.GetValue<Animator>(Animator);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetAnimator(this IGameEntity entity, out Animator value) => entity.TryGetValue(Animator, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddAnimator(this IGameEntity entity, Animator value) => entity.AddValue(Animator, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAnimator(this IGameEntity entity) => entity.HasValue(Animator);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAnimator(this IGameEntity entity) => entity.DelValue(Animator);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetAnimator(this IGameEntity entity, Animator value) => entity.SetValue(Animator, value);

		#endregion

		#region Effects

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IReactiveList<Effect> GetEffects(this IGameEntity entity) => entity.GetValue<IReactiveList<Effect>>(Effects);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetEffects(this IGameEntity entity, out IReactiveList<Effect> value) => entity.TryGetValue(Effects, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddEffects(this IGameEntity entity, IReactiveList<Effect> value) => entity.AddValue(Effects, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasEffects(this IGameEntity entity) => entity.HasValue(Effects);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelEffects(this IGameEntity entity) => entity.DelValue(Effects);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetEffects(this IGameEntity entity, IReactiveList<Effect> value) => entity.SetValue(Effects, value);

		#endregion

		#region EffectRunner

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EffectRunner GetEffectRunner(this IGameEntity entity) => entity.GetValue<EffectRunner>(EffectRunner);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetEffectRunner(this IGameEntity entity, out EffectRunner value) => entity.TryGetValue(EffectRunner, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddEffectRunner(this IGameEntity entity, EffectRunner value) => entity.AddValue(EffectRunner, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasEffectRunner(this IGameEntity entity) => entity.HasValue(EffectRunner);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelEffectRunner(this IGameEntity entity) => entity.DelValue(EffectRunner);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetEffectRunner(this IGameEntity entity, EffectRunner value) => entity.SetValue(EffectRunner, value);

		#endregion

		#region MoveRequest

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IRequest<Vector3> GetMoveRequest(this IGameEntity entity) => entity.GetValue<IRequest<Vector3>>(MoveRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetMoveRequest(this IGameEntity entity, out IRequest<Vector3> value) => entity.TryGetValue(MoveRequest, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddMoveRequest(this IGameEntity entity, IRequest<Vector3> value) => entity.AddValue(MoveRequest, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasMoveRequest(this IGameEntity entity) => entity.HasValue(MoveRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelMoveRequest(this IGameEntity entity) => entity.DelValue(MoveRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetMoveRequest(this IGameEntity entity, IRequest<Vector3> value) => entity.SetValue(MoveRequest, value);

		#endregion

		#region MoveCommand

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ICommand<Vector3,float> GetMoveCommand(this IGameEntity entity) => entity.GetValue<ICommand<Vector3,float>>(MoveCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetMoveCommand(this IGameEntity entity, out ICommand<Vector3,float> value) => entity.TryGetValue(MoveCommand, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddMoveCommand(this IGameEntity entity, ICommand<Vector3,float> value) => entity.AddValue(MoveCommand, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasMoveCommand(this IGameEntity entity) => entity.HasValue(MoveCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelMoveCommand(this IGameEntity entity) => entity.DelValue(MoveCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetMoveCommand(this IGameEntity entity, ICommand<Vector3,float> value) => entity.SetValue(MoveCommand, value);

		#endregion

		#region LookDirection

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IVariable<Vector3> GetLookDirection(this IGameEntity entity) => entity.GetValue<IVariable<Vector3>>(LookDirection);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetLookDirection(this IGameEntity entity, out IVariable<Vector3> value) => entity.TryGetValue(LookDirection, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddLookDirection(this IGameEntity entity, IVariable<Vector3> value) => entity.AddValue(LookDirection, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasLookDirection(this IGameEntity entity) => entity.HasValue(LookDirection);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelLookDirection(this IGameEntity entity) => entity.DelValue(LookDirection);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLookDirection(this IGameEntity entity, IVariable<Vector3> value) => entity.SetValue(LookDirection, value);

		#endregion

		#region MoveSpeed

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IVariable<float> GetMoveSpeed(this IGameEntity entity) => entity.GetValue<IVariable<float>>(MoveSpeed);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetMoveSpeed(this IGameEntity entity, out IVariable<float> value) => entity.TryGetValue(MoveSpeed, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddMoveSpeed(this IGameEntity entity, IVariable<float> value) => entity.AddValue(MoveSpeed, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasMoveSpeed(this IGameEntity entity) => entity.HasValue(MoveSpeed);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelMoveSpeed(this IGameEntity entity) => entity.DelValue(MoveSpeed);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetMoveSpeed(this IGameEntity entity, IVariable<float> value) => entity.SetValue(MoveSpeed, value);

		#endregion

		#region RotationSpeed

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IVariable<float> GetRotationSpeed(this IGameEntity entity) => entity.GetValue<IVariable<float>>(RotationSpeed);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetRotationSpeed(this IGameEntity entity, out IVariable<float> value) => entity.TryGetValue(RotationSpeed, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddRotationSpeed(this IGameEntity entity, IVariable<float> value) => entity.AddValue(RotationSpeed, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasRotationSpeed(this IGameEntity entity) => entity.HasValue(RotationSpeed);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelRotationSpeed(this IGameEntity entity) => entity.DelValue(RotationSpeed);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetRotationSpeed(this IGameEntity entity, IVariable<float> value) => entity.SetValue(RotationSpeed, value);

		#endregion

		#region Rigidbody

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Rigidbody GetRigidbody(this IGameEntity entity) => entity.GetValue<Rigidbody>(Rigidbody);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetRigidbody(this IGameEntity entity, out Rigidbody value) => entity.TryGetValue(Rigidbody, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddRigidbody(this IGameEntity entity, Rigidbody value) => entity.AddValue(Rigidbody, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasRigidbody(this IGameEntity entity) => entity.HasValue(Rigidbody);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelRigidbody(this IGameEntity entity) => entity.DelValue(Rigidbody);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetRigidbody(this IGameEntity entity, Rigidbody value) => entity.SetValue(Rigidbody, value);

		#endregion

		#region Transform

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Transform GetTransform(this IGameEntity entity) => entity.GetValue<Transform>(Transform);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetTransform(this IGameEntity entity, out Transform value) => entity.TryGetValue(Transform, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddTransform(this IGameEntity entity, Transform value) => entity.AddValue(Transform, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasTransform(this IGameEntity entity) => entity.HasValue(Transform);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelTransform(this IGameEntity entity) => entity.DelValue(Transform);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetTransform(this IGameEntity entity, Transform value) => entity.SetValue(Transform, value);

		#endregion

		#region Position

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IValue<Vector3> GetPosition(this IGameEntity entity) => entity.GetValue<IValue<Vector3>>(Position);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetPosition(this IGameEntity entity, out IValue<Vector3> value) => entity.TryGetValue(Position, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddPosition(this IGameEntity entity, IValue<Vector3> value) => entity.AddValue(Position, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasPosition(this IGameEntity entity) => entity.HasValue(Position);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelPosition(this IGameEntity entity) => entity.DelValue(Position);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetPosition(this IGameEntity entity, IValue<Vector3> value) => entity.SetValue(Position, value);

		#endregion

		#region SpeedMultiplier

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IExpression<float> GetSpeedMultiplier(this IGameEntity entity) => entity.GetValue<IExpression<float>>(SpeedMultiplier);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetSpeedMultiplier(this IGameEntity entity, out IExpression<float> value) => entity.TryGetValue(SpeedMultiplier, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddSpeedMultiplier(this IGameEntity entity, IExpression<float> value) => entity.AddValue(SpeedMultiplier, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasSpeedMultiplier(this IGameEntity entity) => entity.HasValue(SpeedMultiplier);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelSpeedMultiplier(this IGameEntity entity) => entity.DelValue(SpeedMultiplier);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetSpeedMultiplier(this IGameEntity entity, IExpression<float> value) => entity.SetValue(SpeedMultiplier, value);

		#endregion

		#region MoveDuration

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Const<float> GetMoveDuration(this IGameEntity entity) => entity.GetValue<Const<float>>(MoveDuration);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetMoveDuration(this IGameEntity entity, out Const<float> value) => entity.TryGetValue(MoveDuration, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddMoveDuration(this IGameEntity entity, Const<float> value) => entity.AddValue(MoveDuration, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasMoveDuration(this IGameEntity entity) => entity.HasValue(MoveDuration);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelMoveDuration(this IGameEntity entity) => entity.DelValue(MoveDuration);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetMoveDuration(this IGameEntity entity, Const<float> value) => entity.SetValue(MoveDuration, value);

		#endregion

		#region MoveTime

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IVariable<float> GetMoveTime(this IGameEntity entity) => entity.GetValue<IVariable<float>>(MoveTime);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetMoveTime(this IGameEntity entity, out IVariable<float> value) => entity.TryGetValue(MoveTime, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddMoveTime(this IGameEntity entity, IVariable<float> value) => entity.AddValue(MoveTime, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasMoveTime(this IGameEntity entity) => entity.HasValue(MoveTime);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelMoveTime(this IGameEntity entity) => entity.DelValue(MoveTime);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetMoveTime(this IGameEntity entity, IVariable<float> value) => entity.SetValue(MoveTime, value);

		#endregion

		#region CurrentHealth

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IReactiveVariable<float> GetCurrentHealth(this IGameEntity entity) => entity.GetValue<IReactiveVariable<float>>(CurrentHealth);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetCurrentHealth(this IGameEntity entity, out IReactiveVariable<float> value) => entity.TryGetValue(CurrentHealth, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddCurrentHealth(this IGameEntity entity, IReactiveVariable<float> value) => entity.AddValue(CurrentHealth, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasCurrentHealth(this IGameEntity entity) => entity.HasValue(CurrentHealth);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelCurrentHealth(this IGameEntity entity) => entity.DelValue(CurrentHealth);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetCurrentHealth(this IGameEntity entity, IReactiveVariable<float> value) => entity.SetValue(CurrentHealth, value);

		#endregion

		#region MaxHealth

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IValue<float> GetMaxHealth(this IGameEntity entity) => entity.GetValue<IValue<float>>(MaxHealth);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetMaxHealth(this IGameEntity entity, out IValue<float> value) => entity.TryGetValue(MaxHealth, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddMaxHealth(this IGameEntity entity, IValue<float> value) => entity.AddValue(MaxHealth, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasMaxHealth(this IGameEntity entity) => entity.HasValue(MaxHealth);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelMaxHealth(this IGameEntity entity) => entity.DelValue(MaxHealth);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetMaxHealth(this IGameEntity entity, IValue<float> value) => entity.SetValue(MaxHealth, value);

		#endregion

		#region HitCollider

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Collider GetHitCollider(this IGameEntity entity) => entity.GetValue<Collider>(HitCollider);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetHitCollider(this IGameEntity entity, out Collider value) => entity.TryGetValue(HitCollider, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddHitCollider(this IGameEntity entity, Collider value) => entity.AddValue(HitCollider, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasHitCollider(this IGameEntity entity) => entity.HasValue(HitCollider);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelHitCollider(this IGameEntity entity) => entity.DelValue(HitCollider);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetHitCollider(this IGameEntity entity, Collider value) => entity.SetValue(HitCollider, value);

		#endregion

		#region TakeDamageRequest

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IRequest<float> GetTakeDamageRequest(this IGameEntity entity) => entity.GetValue<IRequest<float>>(TakeDamageRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetTakeDamageRequest(this IGameEntity entity, out IRequest<float> value) => entity.TryGetValue(TakeDamageRequest, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddTakeDamageRequest(this IGameEntity entity, IRequest<float> value) => entity.AddValue(TakeDamageRequest, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasTakeDamageRequest(this IGameEntity entity) => entity.HasValue(TakeDamageRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelTakeDamageRequest(this IGameEntity entity) => entity.DelValue(TakeDamageRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetTakeDamageRequest(this IGameEntity entity, IRequest<float> value) => entity.SetValue(TakeDamageRequest, value);

		#endregion

		#region TakeDamageCommand

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ICommand<float> GetTakeDamageCommand(this IGameEntity entity) => entity.GetValue<ICommand<float>>(TakeDamageCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetTakeDamageCommand(this IGameEntity entity, out ICommand<float> value) => entity.TryGetValue(TakeDamageCommand, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddTakeDamageCommand(this IGameEntity entity, ICommand<float> value) => entity.AddValue(TakeDamageCommand, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasTakeDamageCommand(this IGameEntity entity) => entity.HasValue(TakeDamageCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelTakeDamageCommand(this IGameEntity entity) => entity.DelValue(TakeDamageCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetTakeDamageCommand(this IGameEntity entity, ICommand<float> value) => entity.SetValue(TakeDamageCommand, value);

		#endregion

		#region Damage

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IVariable<int> GetDamage(this IGameEntity entity) => entity.GetValue<IVariable<int>>(Damage);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetDamage(this IGameEntity entity, out IVariable<int> value) => entity.TryGetValue(Damage, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddDamage(this IGameEntity entity, IVariable<int> value) => entity.AddValue(Damage, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasDamage(this IGameEntity entity) => entity.HasValue(Damage);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelDamage(this IGameEntity entity) => entity.DelValue(Damage);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetDamage(this IGameEntity entity, IVariable<int> value) => entity.SetValue(Damage, value);

		#endregion

		#region HitStunned

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IValue<bool> GetHitStunned(this IGameEntity entity) => entity.GetValue<IValue<bool>>(HitStunned);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetHitStunned(this IGameEntity entity, out IValue<bool> value) => entity.TryGetValue(HitStunned, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddHitStunned(this IGameEntity entity, IValue<bool> value) => entity.AddValue(HitStunned, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasHitStunned(this IGameEntity entity) => entity.HasValue(HitStunned);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelHitStunned(this IGameEntity entity) => entity.DelValue(HitStunned);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetHitStunned(this IGameEntity entity, IValue<bool> value) => entity.SetValue(HitStunned, value);

		#endregion

		#region AttackRequest

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IRequest<Vector3> GetAttackRequest(this IGameEntity entity) => entity.GetValue<IRequest<Vector3>>(AttackRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetAttackRequest(this IGameEntity entity, out IRequest<Vector3> value) => entity.TryGetValue(AttackRequest, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddAttackRequest(this IGameEntity entity, IRequest<Vector3> value) => entity.AddValue(AttackRequest, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAttackRequest(this IGameEntity entity) => entity.HasValue(AttackRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAttackRequest(this IGameEntity entity) => entity.DelValue(AttackRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetAttackRequest(this IGameEntity entity, IRequest<Vector3> value) => entity.SetValue(AttackRequest, value);

		#endregion

		#region AttackCommand

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ICommand<Vector3> GetAttackCommand(this IGameEntity entity) => entity.GetValue<ICommand<Vector3>>(AttackCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetAttackCommand(this IGameEntity entity, out ICommand<Vector3> value) => entity.TryGetValue(AttackCommand, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddAttackCommand(this IGameEntity entity, ICommand<Vector3> value) => entity.AddValue(AttackCommand, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAttackCommand(this IGameEntity entity) => entity.HasValue(AttackCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAttackCommand(this IGameEntity entity) => entity.DelValue(AttackCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetAttackCommand(this IGameEntity entity, ICommand<Vector3> value) => entity.SetValue(AttackCommand, value);

		#endregion

		#region AttackStartedEvent

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IEvent GetAttackStartedEvent(this IGameEntity entity) => entity.GetValue<IEvent>(AttackStartedEvent);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetAttackStartedEvent(this IGameEntity entity, out IEvent value) => entity.TryGetValue(AttackStartedEvent, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddAttackStartedEvent(this IGameEntity entity, IEvent value) => entity.AddValue(AttackStartedEvent, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAttackStartedEvent(this IGameEntity entity) => entity.HasValue(AttackStartedEvent);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAttackStartedEvent(this IGameEntity entity) => entity.DelValue(AttackStartedEvent);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetAttackStartedEvent(this IGameEntity entity, IEvent value) => entity.SetValue(AttackStartedEvent, value);

		#endregion

		#region AttackInProgress

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IValue<bool> GetAttackInProgress(this IGameEntity entity) => entity.GetValue<IValue<bool>>(AttackInProgress);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetAttackInProgress(this IGameEntity entity, out IValue<bool> value) => entity.TryGetValue(AttackInProgress, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddAttackInProgress(this IGameEntity entity, IValue<bool> value) => entity.AddValue(AttackInProgress, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAttackInProgress(this IGameEntity entity) => entity.HasValue(AttackInProgress);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAttackInProgress(this IGameEntity entity) => entity.DelValue(AttackInProgress);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetAttackInProgress(this IGameEntity entity, IValue<bool> value) => entity.SetValue(AttackInProgress, value);

		#endregion

		#region Weapon

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IVariable<IGameEntity> GetWeapon(this IGameEntity entity) => entity.GetValue<IVariable<IGameEntity>>(Weapon);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetWeapon(this IGameEntity entity, out IVariable<IGameEntity> value) => entity.TryGetValue(Weapon, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddWeapon(this IGameEntity entity, IVariable<IGameEntity> value) => entity.AddValue(Weapon, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasWeapon(this IGameEntity entity) => entity.HasValue(Weapon);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelWeapon(this IGameEntity entity) => entity.DelValue(Weapon);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetWeapon(this IGameEntity entity, IVariable<IGameEntity> value) => entity.SetValue(Weapon, value);

		#endregion

		#region Ammo

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IReactiveVariable<float> GetAmmo(this IGameEntity entity) => entity.GetValue<IReactiveVariable<float>>(Ammo);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetAmmo(this IGameEntity entity, out IReactiveVariable<float> value) => entity.TryGetValue(Ammo, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddAmmo(this IGameEntity entity, IReactiveVariable<float> value) => entity.AddValue(Ammo, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAmmo(this IGameEntity entity) => entity.HasValue(Ammo);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAmmo(this IGameEntity entity) => entity.DelValue(Ammo);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetAmmo(this IGameEntity entity, IReactiveVariable<float> value) => entity.SetValue(Ammo, value);

		#endregion

		#region HitDelay

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static DownTimer GetHitDelay(this IGameEntity entity) => entity.GetValue<DownTimer>(HitDelay);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetHitDelay(this IGameEntity entity, out DownTimer value) => entity.TryGetValue(HitDelay, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddHitDelay(this IGameEntity entity, DownTimer value) => entity.AddValue(HitDelay, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasHitDelay(this IGameEntity entity) => entity.HasValue(HitDelay);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelHitDelay(this IGameEntity entity) => entity.DelValue(HitDelay);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetHitDelay(this IGameEntity entity, DownTimer value) => entity.SetValue(HitDelay, value);

		#endregion

		#region LifeTime

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static DownTimer GetLifeTime(this IGameEntity entity) => entity.GetValue<DownTimer>(LifeTime);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetLifeTime(this IGameEntity entity, out DownTimer value) => entity.TryGetValue(LifeTime, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddLifeTime(this IGameEntity entity, DownTimer value) => entity.AddValue(LifeTime, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasLifeTime(this IGameEntity entity) => entity.HasValue(LifeTime);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelLifeTime(this IGameEntity entity) => entity.DelValue(LifeTime);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLifeTime(this IGameEntity entity, DownTimer value) => entity.SetValue(LifeTime, value);

		#endregion

		#region Trigger

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TriggerEvents GetTrigger(this IGameEntity entity) => entity.GetValue<TriggerEvents>(Trigger);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetTrigger(this IGameEntity entity, out TriggerEvents value) => entity.TryGetValue(Trigger, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddTrigger(this IGameEntity entity, TriggerEvents value) => entity.AddValue(Trigger, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasTrigger(this IGameEntity entity) => entity.HasValue(Trigger);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelTrigger(this IGameEntity entity) => entity.DelValue(Trigger);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetTrigger(this IGameEntity entity, TriggerEvents value) => entity.SetValue(Trigger, value);

		#endregion

		#region DespawnEvent

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IEvent GetDespawnEvent(this IGameEntity entity) => entity.GetValue<IEvent>(DespawnEvent);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetDespawnEvent(this IGameEntity entity, out IEvent value) => entity.TryGetValue(DespawnEvent, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddDespawnEvent(this IGameEntity entity, IEvent value) => entity.AddValue(DespawnEvent, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasDespawnEvent(this IGameEntity entity) => entity.HasValue(DespawnEvent);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelDespawnEvent(this IGameEntity entity) => entity.DelValue(DespawnEvent);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetDespawnEvent(this IGameEntity entity, IEvent value) => entity.SetValue(DespawnEvent, value);

		#endregion

		#region SphereCastRadius

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Const<float> GetSphereCastRadius(this IGameEntity entity) => entity.GetValue<Const<float>>(SphereCastRadius);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetSphereCastRadius(this IGameEntity entity, out Const<float> value) => entity.TryGetValue(SphereCastRadius, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddSphereCastRadius(this IGameEntity entity, Const<float> value) => entity.AddValue(SphereCastRadius, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasSphereCastRadius(this IGameEntity entity) => entity.HasValue(SphereCastRadius);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelSphereCastRadius(this IGameEntity entity) => entity.DelValue(SphereCastRadius);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetSphereCastRadius(this IGameEntity entity, Const<float> value) => entity.SetValue(SphereCastRadius, value);

		#endregion

		#region SphereCastDistance

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Const<float> GetSphereCastDistance(this IGameEntity entity) => entity.GetValue<Const<float>>(SphereCastDistance);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetSphereCastDistance(this IGameEntity entity, out Const<float> value) => entity.TryGetValue(SphereCastDistance, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddSphereCastDistance(this IGameEntity entity, Const<float> value) => entity.AddValue(SphereCastDistance, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasSphereCastDistance(this IGameEntity entity) => entity.HasValue(SphereCastDistance);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelSphereCastDistance(this IGameEntity entity) => entity.DelValue(SphereCastDistance);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetSphereCastDistance(this IGameEntity entity, Const<float> value) => entity.SetValue(SphereCastDistance, value);

		#endregion

		#region LayerMask

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Const<LayerMask> GetLayerMask(this IGameEntity entity) => entity.GetValue<Const<LayerMask>>(LayerMask);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetLayerMask(this IGameEntity entity, out Const<LayerMask> value) => entity.TryGetValue(LayerMask, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddLayerMask(this IGameEntity entity, Const<LayerMask> value) => entity.AddValue(LayerMask, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasLayerMask(this IGameEntity entity) => entity.HasValue(LayerMask);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelLayerMask(this IGameEntity entity) => entity.DelValue(LayerMask);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetLayerMask(this IGameEntity entity, Const<LayerMask> value) => entity.SetValue(LayerMask, value);

		#endregion

		#region TriggerEnemies

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static List<GameEntity> GetTriggerEnemies(this IGameEntity entity) => entity.GetValue<List<GameEntity>>(TriggerEnemies);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetTriggerEnemies(this IGameEntity entity, out List<GameEntity> value) => entity.TryGetValue(TriggerEnemies, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddTriggerEnemies(this IGameEntity entity, List<GameEntity> value) => entity.AddValue(TriggerEnemies, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasTriggerEnemies(this IGameEntity entity) => entity.HasValue(TriggerEnemies);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelTriggerEnemies(this IGameEntity entity) => entity.DelValue(TriggerEnemies);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetTriggerEnemies(this IGameEntity entity, List<GameEntity> value) => entity.SetValue(TriggerEnemies, value);

		#endregion

		#region Target

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IVariable<IGameEntity> GetTarget(this IGameEntity entity) => entity.GetValue<IVariable<IGameEntity>>(Target);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetTarget(this IGameEntity entity, out IVariable<IGameEntity> value) => entity.TryGetValue(Target, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddTarget(this IGameEntity entity, IVariable<IGameEntity> value) => entity.AddValue(Target, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasTarget(this IGameEntity entity) => entity.HasValue(Target);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelTarget(this IGameEntity entity) => entity.DelValue(Target);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetTarget(this IGameEntity entity, IVariable<IGameEntity> value) => entity.SetValue(Target, value);

		#endregion

		#region AttackDistance

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Const<float> GetAttackDistance(this IGameEntity entity) => entity.GetValue<Const<float>>(AttackDistance);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetAttackDistance(this IGameEntity entity, out Const<float> value) => entity.TryGetValue(AttackDistance, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddAttackDistance(this IGameEntity entity, Const<float> value) => entity.AddValue(AttackDistance, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAttackDistance(this IGameEntity entity) => entity.HasValue(AttackDistance);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAttackDistance(this IGameEntity entity) => entity.DelValue(AttackDistance);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetAttackDistance(this IGameEntity entity, Const<float> value) => entity.SetValue(AttackDistance, value);

		#endregion

		#region PickupRequest

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IRequest<IGameEntity> GetPickupRequest(this IGameEntity entity) => entity.GetValue<IRequest<IGameEntity>>(PickupRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetPickupRequest(this IGameEntity entity, out IRequest<IGameEntity> value) => entity.TryGetValue(PickupRequest, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddPickupRequest(this IGameEntity entity, IRequest<IGameEntity> value) => entity.AddValue(PickupRequest, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasPickupRequest(this IGameEntity entity) => entity.HasValue(PickupRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelPickupRequest(this IGameEntity entity) => entity.DelValue(PickupRequest);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetPickupRequest(this IGameEntity entity, IRequest<IGameEntity> value) => entity.SetValue(PickupRequest, value);

		#endregion

		#region PickupCommand

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ICommand<IGameEntity> GetPickupCommand(this IGameEntity entity) => entity.GetValue<ICommand<IGameEntity>>(PickupCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetPickupCommand(this IGameEntity entity, out ICommand<IGameEntity> value) => entity.TryGetValue(PickupCommand, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddPickupCommand(this IGameEntity entity, ICommand<IGameEntity> value) => entity.AddValue(PickupCommand, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasPickupCommand(this IGameEntity entity) => entity.HasValue(PickupCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelPickupCommand(this IGameEntity entity) => entity.DelValue(PickupCommand);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetPickupCommand(this IGameEntity entity, ICommand<IGameEntity> value) => entity.SetValue(PickupCommand, value);

		#endregion

		#region Amount

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Const<int> GetAmount(this IGameEntity entity) => entity.GetValue<Const<int>>(Amount);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetAmount(this IGameEntity entity, out Const<int> value) => entity.TryGetValue(Amount, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddAmount(this IGameEntity entity, Const<int> value) => entity.AddValue(Amount, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasAmount(this IGameEntity entity) => entity.HasValue(Amount);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelAmount(this IGameEntity entity) => entity.DelValue(Amount);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetAmount(this IGameEntity entity, Const<int> value) => entity.SetValue(Amount, value);

		#endregion
    }
}
