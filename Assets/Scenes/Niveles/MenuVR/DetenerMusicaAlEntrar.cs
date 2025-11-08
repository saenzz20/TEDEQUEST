using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetenerMusicaAlEntrar : MonoBehaviour
{
    void Start()
    {
        GameObject musica = GameObject.FindWithTag("MusicaGlobal");
        if (musica != null)
        {
            Destroy(musica);
        }
    }
}

