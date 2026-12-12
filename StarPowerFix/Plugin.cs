using System;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using InputManager = RebirthClient.Common.Input.InputManager;
using RebirthClient.Gameplay.Controllers;
using RebirthCommon.Input;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace StageTourStarPowerFix
{
    [BepInPlugin(Id, "starpowerfix", "1.0.1")]
    public sealed class Plugin : BasePlugin
    {
        public const string Id = "local.stagetour.starpowerfix";
        private Harmony harmony;
        public override void Load()
        {
            harmony = new Harmony(Id);
            try
            {
                harmony.PatchAll(typeof(Plugin).Assembly);
                int count = 0;
                foreach (var method in harmony.GetPatchedMethods())
                {
                    count++;
                }
                if (count == 0) throw new InvalidOperationException("No hooks were installed.");
                var metadata = MetadataHelper.GetMetadata(this);
                Log.LogInfo($"{metadata.Name} {metadata.Version} loaded");
            }
            catch { harmony.UnpatchSelf(); throw; }
        }
        public override bool Unload()
        {
            harmony.UnpatchSelf();
            return true;
        }
    }

    internal static class Patches
    {
        internal struct Source
        {
            internal IntPtr Handler;
        }
        [ThreadStatic] private static Source digitalTilt;

        [HarmonyPatch(typeof(InputManager.PlayerInputs),
            "RebirthClient_Common_Input_Actions_IFiveFretGuitarActions_OnTilt")]
        private static class TiltCallback
        {
            private static void Prefix(InputManager.PlayerInputs __instance, InputAction.CallbackContext __0,
                out Source __state)
            {
                __state = digitalTilt;
                digitalTilt = default;
                var control = __0.control;
                var handler = __instance._gameplayInputHandler;
                // Handle every native callback phase: OnTilt also queues started events.
                // Axis controls retain the native analog thresholds and tilt debounce.
                if (control == null || handler == null || control.TryCast<ButtonControl>() == null) return;
                digitalTilt = new Source { Handler = handler.Pointer };
            }
            private static void Finalizer(Source __state) { digitalTilt = __state; }
        }

        [HarmonyPatch(typeof(FiveFretController), nameof(FiveFretController.QueueInput))]
        private static class ButtonInput
        {
            private static void Prefix(FiveFretController __instance, ref GameInput __0)
            {
                if (digitalTilt.Handler == IntPtr.Zero || digitalTilt.Handler != __instance.Pointer ||
                    __0.Action != (int)GuitarAction.Tilt || (__0.Value != 0f && __0.Value != 1f)) return;
                var config = __instance._EngineConfig_k__BackingField;
                if (config == null || config._IsBot_k__BackingField || config._IsReplay_k__BackingField ||
                    config._IsRemotePlayer_k__BackingField) return;
                // Only change which existing native handler sees this real digital
                // event. Preserve its exact value and timestamp, including releases.
                __0 = new GameInput(__0.Time, (int)GuitarAction.StarPower, __0.Value);
            }
        }
    }
}
