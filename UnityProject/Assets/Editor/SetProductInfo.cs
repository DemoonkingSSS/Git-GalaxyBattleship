using UnityEditor;
using UnityEngine;

/// <summary>设置打包用的产品信息。批处理：-executeMethod SetProductInfo.Apply</summary>
public static class SetProductInfo
{
    public static void Apply()
    {
        PlayerSettings.productName = "Knight and Slimes";
        PlayerSettings.companyName = "DemoonkingSSS";
        PlayerSettings.bundleVersion = "0.1.0";

        // 允许玩家调整分辨率，窗口化启动（避免全屏卡住的时候没法切出来）
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;

        AssetDatabase.SaveAssets();
        Debug.Log("PRODUCT_INFO_OK");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }
}
