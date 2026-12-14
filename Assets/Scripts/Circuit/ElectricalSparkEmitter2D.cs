using UnityEngine;
using UnityEngine.Rendering;

namespace Voltage
{
    public static class ElectricalSparkEmitter
    {
        private const int ParticleCount = 8;
        private const string ShaderName = "Sprites/Default";

        private static Material particleMaterial;
        private static bool hasWarnedMissingShader;

        public static void EmitAt(Vector3 position, SpriteRenderer sortingReference = null)
        {
            Material material = GetParticleMaterial();
            if (material == null)
                return;

            ParticleSystem particles = CreateSparkSystem(position, material, sortingReference);
            particles.Play();
            EmitParticles(particles, position);

            Object.Destroy(particles.gameObject, 0.5f);
        }

        private static ParticleSystem CreateSparkSystem(
            Vector3 position,
            Material material,
            SpriteRenderer sortingReference)
        {
            var effectObject = new GameObject("Electrical Spark Burst");
            effectObject.transform.position = position;

            ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();
            particles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = particles.main;
            main.duration = 0.25f;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = ParticleCount;
            main.startLifetime = 0.28f;
            main.startSpeed = 0f;
            main.startSize = 0.055f;
            main.startColor = new Color(0.2f, 0.9f, 1f, 1f);

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.enabled = false;

            ParticleSystemRenderer particleRenderer = particles.GetComponent<ParticleSystemRenderer>();
            particleRenderer.sharedMaterial = material;
            particleRenderer.renderMode = ParticleSystemRenderMode.Stretch;
            particleRenderer.lengthScale = 2.5f;
            particleRenderer.velocityScale = 0.1f;
            particleRenderer.shadowCastingMode = ShadowCastingMode.Off;
            particleRenderer.receiveShadows = false;
            if (sortingReference != null)
            {
                particleRenderer.sortingLayerID = sortingReference.sortingLayerID;
                particleRenderer.sortingOrder = sortingReference.sortingOrder + 1;
            }

            return particles;
        }

        private static void EmitParticles(ParticleSystem particles, Vector3 position)
        {
            for (int i = 0; i < ParticleCount; i++)
            {
                float angle = (360f / ParticleCount) * i + Random.Range(-15f, 15f);
                Vector2 direction = Quaternion.Euler(0f, 0f, angle) * Vector2.up;
                ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
                {
                    position = position,
                    velocity = direction * Random.Range(0.45f, 0.85f),
                    startSize = Random.Range(0.035f, 0.06f),
                    startLifetime = Random.Range(0.16f, 0.28f),
                    startColor = Color.Lerp(
                        new Color(0.25f, 0.95f, 1f, 1f),
                        new Color(1f, 0.9f, 0.35f, 1f),
                        Random.value)
                };
                particles.Emit(emitParams, 1);
            }
        }

        private static Material GetParticleMaterial()
        {
            if (particleMaterial != null)
                return particleMaterial;

            Shader particleShader = Shader.Find(ShaderName);
            if (particleShader == null)
            {
                if (!hasWarnedMissingShader)
                {
                    Debug.LogError(
                        $"Electrical spark particles require the '{ShaderName}' shader.");
                    hasWarnedMissingShader = true;
                }

                return null;
            }

            particleMaterial = new Material(particleShader)
            {
                name = "Electrical Spark Particle Material",
                hideFlags = HideFlags.HideAndDontSave
            };
            return particleMaterial;
        }
    }
}