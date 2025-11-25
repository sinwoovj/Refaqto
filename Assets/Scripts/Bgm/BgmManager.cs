using System.IO;
using UnityEngine;

public class BgmManager : MonoBehaviour
{
    // 싱글톤
    static BgmManager instance;

    // 무작위로 하나를 튼다
    // 버튼에 연결할 기능 함수 구현
    // 백그라운드 영상 있는지 확인하고 있으면 재생
    int bgmVolume = 50; // 차후 따로 저장

    void Start()
    {
        instance = this;

        // 사운드 크기 동기화
        SetBgmVolume(bgmVolume);

        // 리스트 가져옴
        var path = Path.Combine(Application.streamingAssetsPath, "Songs");

        foreach (var d in System.IO.Directory.GetDirectories(path))
        {
            //new code
        }
    }
    void SetBgmVolume(int vol)
    {
        bgmVolume = vol;
        this.GetComponent<AudioSource>().volume = bgmVolume;
    }
}
