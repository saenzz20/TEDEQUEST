using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EfectoParticulas : MonoBehaviour
{
    void Start()
    {
        ParticleSystem ps = gameObject.AddComponent<ParticleSystem>();
        var main = ps.main;
        var emission = ps.emission;
        var shape = ps.shape;

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // ?? detener antes de configurar

        main.loop = false;
        main.startLifetime = 0.4f;
        main.startSpeed = 3f;
        main.startSize = 0.3f;
        main.duration = 1f;

        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 20)
        });

        shape.shapeType = ParticleSystemShapeType.Sphere;

        ps.Play();
        Destroy(gameObject, 1.5f);
    }
}

