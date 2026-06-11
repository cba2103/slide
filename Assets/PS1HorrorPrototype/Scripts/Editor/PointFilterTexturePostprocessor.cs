using UnityEditor;
using UnityEngine;

namespace PS1HorrorPrototype.EditorTools
{
    // Any texture imported under Assets/PS1HorrorPrototype/Textures will automatically keep a crunchy PS1 look.
    // Later, when you replace primitive colors with pixel textures, drop them in that folder first.
    public class PointFilterTexturePostprocessor : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/PS1HorrorPrototype/Textures"))
            {
                return;
            }

            TextureImporter importer = (TextureImporter)assetImporter;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 256;
            importer.wrapMode = TextureWrapMode.Repeat;
        }

        [MenuItem("Tools/PS1 Horror Prototype/Apply Point Filter To Prototype Textures")]
        private static void ApplyToExistingTextures()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture", new[] { "Assets/PS1HorrorPrototype/Textures" });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    continue;
                }

                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 256;
                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();
            }

            Debug.Log("Applied point filtering to PS1HorrorPrototype textures.");
        }
    }
}
