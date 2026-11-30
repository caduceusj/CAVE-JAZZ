using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CavePackage.EditorTools
{
    /// <summary>
    /// Exporta a calibração da CAVE como .unitypackage para importar em outros projetos
    /// (Assets ▸ Import Package ▸ Custom Package...). A pasta Legacy fica de fora: é específica do CAVE-JAZZ.
    /// </summary>
    public static class CavePackageExporter
    {
        public const string Version = "1.0.0";
        const string Root = "Assets/CavePackage";

        static readonly string[] Contents =
        {
            Root + "/Scripts",
            Root + "/Editor",
            Root + "/Prefabs",
            Root + "/VolumePresets",
            Root + "/RenderTextures",
            Root + "/README.md",
            Root + "/CHANGELOG.md",
        };

        [MenuItem("CAVE/Exportar pacote CAVE Calibration (.unitypackage)")]
        public static void Export()
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            string folder = Path.Combine(projectRoot, "Exports");
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, $"CaveCalibration_v{Version}.unitypackage");

            var paths = new List<string>();
            foreach (string path in Contents)
            {
                if (AssetDatabase.IsValidFolder(path) || File.Exists(Path.Combine(projectRoot, path)))
                    paths.Add(path);
                else
                    Debug.LogWarning($"[CAVE] Não encontrado, fica fora do pacote: {path}");
            }

            AssetDatabase.ExportPackage(paths.ToArray(), file, ExportPackageOptions.Recurse);
            Debug.Log($"[CAVE] Pacote exportado: {file}");
            EditorUtility.RevealInFinder(file);
        }
    }
}
