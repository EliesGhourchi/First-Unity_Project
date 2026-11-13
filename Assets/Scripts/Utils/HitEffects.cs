using UnityEngine;

// Effets d'impact générés par le code (pas besoin de prefab) :
// gerbes de particules et traînées de tir.
public static class HitEffects
{
    private static Material material;

    public static void Burst(Vector3 position, Vector3 normal, Color color, int count = 12, float speed = 4f, float size = 0.08f)
    {
        GameObject effect = new GameObject("HitEffect");
        effect.transform.SetPositionAndRotation(position, Quaternion.LookRotation(normal.sqrMagnitude > 0f ? normal : Vector3.up));

        ParticleSystem particles = effect.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // il démarre tout seul, on le configure avant

        ParticleSystem.MainModule main = particles.main;
        main.duration = 0.3f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.45f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
        main.startColor = color;
        main.gravityModifier = 0.6f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy; // l'objet se détruit tout seul à la fin

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 40f;
        shape.radius = 0.02f;

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        effect.GetComponent<ParticleSystemRenderer>().sharedMaterial = GetMaterial();
        particles.Play();
    }

    public static void Tracer(Vector3 from, Vector3 to, Color color, float duration = 0.05f)
    {
        GameObject tracer = new GameObject("Tracer");
        LineRenderer line = tracer.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
        line.startWidth = 0.03f;
        line.endWidth = 0.01f;
        line.startColor = color;
        line.endColor = color;
        line.sharedMaterial = GetMaterial();
        Object.Destroy(tracer, duration);
    }

    private static Material GetMaterial()
    {
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            material = new Material(shader);
        }
        return material;
    }
}
