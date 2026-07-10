using BepInEx;
using EntityStates.FalseSonBoss;
using MiscFixes.Modules;
using RoR2;
using RoR2.ContentManagement;
using RoR2BepInExPack.GameAssetPathsBetter;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace FS_Audio_Fix;

[BepInDependency("Jeffdev.FalseSonBossTweaks", BepInDependency.DependencyFlags.SoftDependency)]
[BepInPlugin(PluginGUID, PluginName, PluginVersion)]

public class FS_Arena_Fix : BaseUnityPlugin
{
    public const string PluginGUID = PluginAuthor + "." + PluginName;
    public const string PluginAuthor = "Onyx";
    public const string PluginName = "FS_Audio_Fix";
    public const string PluginVersion = "1.0.1";

	public void Awake()
    {
		On.EntityStates.FalseSonBoss.FissureSlam.FixedUpdate += FissureSwingSync;
		On.EntityStates.FalseSonBoss.SwatAwayPlayersSlam.FixedUpdate += SwatSwingSync;

		AssetReferenceT<EntityStateConfiguration> entityConfig = new AssetReferenceT<EntityStateConfiguration>(RoR2_DLC2_FalseSonBoss.EntityStates_FalseSonBoss_FissureSlamWindup_asset);
		AssetAsyncReferenceManager<EntityStateConfiguration>.LoadAsset(entityConfig).Completed += (x) =>
		{
			Extensions.TryModifyFieldValue<String>(x.Result, "enterSFXString", "");
		};

		entityConfig = new AssetReferenceT<EntityStateConfiguration>(RoR2_DLC2_FalseSonBoss.EntityStates_FalseSonBoss_FissureSlam_asset);
		AssetAsyncReferenceManager<EntityStateConfiguration>.LoadAsset(entityConfig).Completed += (x) =>
		{
			Extensions.TryModifyFieldValue<String>(x.Result, "enterSoundString", "");
		};

		entityConfig = new AssetReferenceT<EntityStateConfiguration>(RoR2_DLC2_FalseSonBoss.FalseSonBossSwatAwayPlayersWindup_asset);
		AssetAsyncReferenceManager<EntityStateConfiguration>.LoadAsset(entityConfig).Completed += (x) =>
		{
			Extensions.TryModifyFieldValue<String>(x.Result, "enterSFXString", "");
		};

		entityConfig = new AssetReferenceT<EntityStateConfiguration>(RoR2_DLC2_FalseSonBoss.FalseSonBossSwatAwayPlayersSlam_asset);
		AssetAsyncReferenceManager<EntityStateConfiguration>.LoadAsset(entityConfig).Completed += (x) =>
		{
			Extensions.TryModifyFieldValue<String>(x.Result, "enterSoundString", "");
		};

		if (!FalseSonBossTweaks.enabled) {
			entityConfig = new AssetReferenceT<EntityStateConfiguration>(RoR2_DLC2_meridian.RoR2_MeridianEventPhase1_asset);
			AssetAsyncReferenceManager<EntityStateConfiguration>.LoadAsset(entityConfig).Completed += (x) =>
			{
				Extensions.TryModifyFieldValue<float>(x.Result, "endStateDelay", 4f);
			};

			entityConfig = new AssetReferenceT<EntityStateConfiguration>(RoR2_DLC2_meridian.RoR2_MeridianEventPhase2_asset);
			AssetAsyncReferenceManager<EntityStateConfiguration>.LoadAsset(entityConfig).Completed += (x) =>
			{
				Extensions.TryModifyFieldValue<float>(x.Result, "endStateDelay", 2.5f);
			};
		}
	}

	private void FissureSwingSync(On.EntityStates.FalseSonBoss.FissureSlam.orig_FixedUpdate orig, EntityStates.FalseSonBoss.FissureSlam self)
	{
		orig(self);
		if (self.fixedAge > 0.4f * self.duration / 0.33f && self.fissureExplosionTimer == 0)
		{
			self.fissureExplosionTimer = 0.1f;
			self.fissureExplosionDelay += 0.1f;
			Util.PlaySound("Play_boss_falseson_skill1_swing", self.gameObject);
		}
		if (self.fixedAge > 0.7f * self.duration / 0.33f && self.fissureExplosionTimer <= 0.1f)
		{
			self.fissureExplosionTimer = 0.2f;
			self.fissureExplosionDelay += 0.1f;
			EffectManager.SimpleSoundEffect(FalseSonBossGenericStateWithSwing.impactSound.index, self.characterBody.footPosition, transmit: true);
		}
	}

	private void SwatSwingSync(On.EntityStates.FalseSonBoss.SwatAwayPlayersSlam.orig_FixedUpdate orig, SwatAwayPlayersSlam self)
	{
		orig(self);
		if (self.fixedAge > 0.4f * self.baseDuration / 1.85f && !self.detonateNextFrame)
		{
			self.detonateNextFrame = true;
			Util.PlaySound("Play_boss_falseson_skill1_swing", self.gameObject);
		}
	}
}

public static class FalseSonBossTweaks
{
	private static bool? _enabled;

	public static bool enabled
	{
		get
		{
			if (_enabled == null)
			{
				_enabled = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("Jeffdev.FalseSonBossTweaks");
			}
			return (bool)_enabled;
		}
	}
}
