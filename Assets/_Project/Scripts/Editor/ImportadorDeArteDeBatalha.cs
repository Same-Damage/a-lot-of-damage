using UnityEditor;

namespace ALotOfDamage.Ferramentas
{
    // A arte de batalha é pixel art: sem filtro, sem compressão e sem redimensionar
    public class ImportadorDeArteDeBatalha : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/Resources/Batalha/")) return;
            var t = (TextureImporter)assetImporter;
            t.filterMode = UnityEngine.FilterMode.Point;
            t.wrapMode = UnityEngine.TextureWrapMode.Clamp;
            t.textureCompression = TextureImporterCompression.Uncompressed;
            t.npotScale = TextureImporterNPOTScale.None;
            t.mipmapEnabled = false;
            t.alphaIsTransparency = true;
        }
    }
}
