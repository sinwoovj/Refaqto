using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SongList : MonoBehaviour
{
    public List<Sample> samples;

    public GameObject songPrefab;
    void Start()
    {
        samples = GetComponent<Test>().samples;

        foreach(var sample in samples) {

            var songObj= Instantiate<GameObject>(songPrefab, this.transform);
            songObj.GetComponent<SongItem>().SetData(sample);
            songObj.name = sample.name;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
