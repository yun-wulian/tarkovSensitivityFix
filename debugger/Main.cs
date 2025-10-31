using BepInEx;
using BepInEx.Configuration;
using EFT;
using HarmonyLib;
using System;
using System.Reflection;
using UnityEngine;

namespace TarkovSensitivityFix
{
    [BepInPlugin("com.yunwulian.tarkovsensitivity", "Tarkov Sensitivity Fix", "1.1.0")]
    public class SensitivityPlugin : BaseUnityPlugin
    {
        private static ConfigEntry<bool> modEnabled;

        void Awake()
        {
            Logger.LogInfo("插件开始加载...");

            // 配置设置
            modEnabled = Config.Bind("General", "Enabled", true, "启用灵敏度修复");

            Logger.LogInfo($"插件配置: Enabled={modEnabled.Value}");

            // 应用Harmony补丁
            try
            {
                var harmony = new Harmony("com.yunwulian.tarkovsensitivityfix");
                harmony.PatchAll();
                Logger.LogInfo("Harmony补丁应用完成!");
            }
            catch (Exception ex)
            {
                Logger.LogError($"应用Harmony补丁时出错: {ex}");
            }
        }


        [HarmonyPatch(typeof(MovementContext), "UpdateStateValues")]
        class UpdateStateValuesPatch
        {
            static bool Prefix(MovementContext __instance, ref float stateSensitivity, ref float stateClamp)
            {
                if (!modEnabled.Value)
                {
                    return true; // 继续执行原方法
                }

                try
                {
                    // 关键修改：不执行任何操作，保持stateSensitivity和stateClamp不变
                    stateSensitivity = 1.0f;
                    return false; // 跳过原方法
                }
                catch (Exception ex)
                {
                    return true; // 出错时执行原方法
                }
            }
        }
    }
}