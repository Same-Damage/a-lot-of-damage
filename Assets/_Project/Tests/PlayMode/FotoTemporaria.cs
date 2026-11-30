using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ALotOfDamage.Testes.PlayMode
{
    public class FotoTemporaria
    {
        static void Foto(string nome)
        {
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) c.enabled = false;
            var cam = Camera.main;
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.Render(); cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            t.Apply();
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(System.IO.Path.GetTempPath(), nome + ".png"), t.EncodeToPNG());
            cam.targetTexture = null;
            RenderTexture.active = null;
        }

        [UnityTest]
        public IEnumerator Fotos()
        {
            foreach (var cena in new[] { "Batalha", "Cidade" })
            {
                SceneManager.LoadScene(cena);
                for (int i = 0; i < 30; i++) yield return null;
                yield return new WaitForSecondsRealtime(1.5f);
                Foto("foto_" + cena);
            }
            Assert.Pass();
        }
    }
}
