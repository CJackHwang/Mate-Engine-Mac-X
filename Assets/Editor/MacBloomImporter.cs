using System.IO;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

// 采用 saivinay1805 的思路，仅叠加辉光颜色，保留透明桌面窗口的原始透明度。
[ScriptedImporter(1, "matebloom")]
public sealed class MacBloomImporter : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext context)
    {
        string path = File.ReadAllText(context.assetPath).Trim();
        context.DependsOnSourceAsset(path);
        var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath(path);
        string source = File.ReadAllText(Path.Combine(package.resolvedPath, path.Substring(package.assetPath.Length + 1)));
        const string original = "color += bloom * half4(_Bloom_Color, 1.0);";
        if (!source.Contains(original) || !source.Contains("Hidden/PostProcessing/Uber"))
            throw new InvalidDataException("后处理着色器已变化，请检查辉光透明度。");
        source = source.Replace("Hidden/PostProcessing/Uber", "Hidden/MateEngine/MacUber")
            .Replace(original, "color.rgb += bloom.rgb * _Bloom_Color;");
        Shader shader = ShaderUtil.CreateShaderAsset(context, source, false);
        context.AddObjectToAsset("MacUber", shader);
        context.SetMainObject(shader);
    }
}

[BuildCallbackVersion(1)]
public sealed class MacBloomSceneProcessor : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null || report.summary.platform != BuildTarget.StandaloneOSX) return;
        foreach (var root in scene.GetRootGameObjects())
        foreach (var layer in root.GetComponentsInChildren<PostProcessLayer>(true))
        {
            var serialized = new SerializedObject(layer);
            var field = serialized.FindProperty("m_Resources");
            if (!(field?.objectReferenceValue is PostProcessResources original)) continue;
            var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/MATE ENGINE - Shaders/MacUber.matebloom");
            if (!shader || ShaderUtil.ShaderHasError(shader))
                throw new BuildFailedException("无法编译 macOS 透明窗口辉光着色器");
            var resources = Object.Instantiate(original);
            resources.shaders.uber = shader;
            field.objectReferenceValue = resources;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("已应用透明窗口辉光 " + scene.name);
        }
    }
}
