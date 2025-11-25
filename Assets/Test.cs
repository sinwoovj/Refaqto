using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Tilemaps;


[System.Serializable]
public class Sample
{
    public string name;
    public Texture2D texture;
    public AudioClip audioClip;


}
public class Test : MonoBehaviour
{

    public List<Sample> samples = new List<Sample>();



    private void Awake()
    {
        var path = Path.Combine(Application.streamingAssetsPath, "Songs");

        samples.Clear();

        foreach (var d in System.IO.Directory.GetDirectories(path))
        {

            var endPath = d.Split("/").Last();
            Sample sample = new Sample();
            sample.name = endPath;
            samples.Add(sample);

            var filePathes= System.IO.Directory.GetFiles(d);

            var imgPath = filePathes.Where(l =>
            {
                var ext = System.IO.Path.GetExtension(l);

                return (ext == ".png" || ext == ".jpg");
            }).FirstOrDefault();

            
            if (imgPath != null)
            {
                var file= System.IO.File.OpenRead(imgPath);
                var length = file.Length;

                var bytes= new byte[length];
                file.Read(bytes, 0, (int)length);
                file.Close();
                sample.texture = new Texture2D(2, 2);
                sample.texture.LoadImage(bytes);
            }

            var songPath = filePathes.Where(l =>
            {
                var ext = System.IO.Path.GetExtension(l);

                return (ext == ".mp3" || ext == ".wav");
            }).FirstOrDefault();

            if (songPath != null)
            {
                StartCoroutine(LoadAudio(songPath, sample));
            }
        }

    }

    public IEnumerator LoadAudio(string _songPath, Sample _sample)
    {
        string url = "file://" + _songPath;

        AudioType at = AudioType.MPEG;

        switch (_songPath.Substring(_songPath.LastIndexOf('.') + 1).ToLower())
        {
            case "mp3":
                at = AudioType.MPEG;
                break;
            case "wav":
                at = AudioType.WAV;
                break;
            case "ogg":
                at = AudioType.OGGVORBIS; 
                break;
        }

        UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(url, at);

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Audio load failed: " + req.error);
            yield break;
        }

        AudioClip clip = DownloadHandlerAudioClip.GetContent(req);

        _sample.audioClip = clip;
    }
}
