using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SongItem : MonoBehaviour
{

    public RawImage coverImage;
    public Text title;

    public Sample sample;
    public void SetData(Sample sample)
    {

        this.sample = sample;
        title.text = sample.name;
        coverImage.texture = sample.texture;
    }

  
}
