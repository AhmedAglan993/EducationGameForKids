using UnityEngine;
using System.Collections;
using System.IO;

public class DownlogingScripts : MonoBehaviour
{


    string url = "http://www.backendi.com/AgentWalking_1.dll";
    IEnumerator Start()
    {
        while (!Caching.ready)
            yield return null;

        // Start a download of the given URL
        WWW www = WWW.LoadFromCacheOrDownload(url, 1);

        // Wait for download to complete
        yield return www;

        // Load and retrieve the AssetBundle
        AssetBundle bundle = www.assetBundle;

        // Load the TextAsset object
        TextAsset txt = bundle.LoadAsset("myBinaryAsText", typeof(TextAsset)) as TextAsset;

        // Retrieve the binary data as an array of bytes
        byte[] bytes = txt.bytes;
        FileStream video = new FileStream("Assets/" + Path.GetFileName(url), FileMode.Create, FileAccess.ReadWrite);
        video.Write(bytes, 0, bytes.Length);
        video.Close();
    }
}
