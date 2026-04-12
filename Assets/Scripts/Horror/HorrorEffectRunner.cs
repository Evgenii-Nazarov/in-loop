using System.Collections;
using UnityEngine;
using LoopedIn.Data;

namespace LoopedIn.Horror
{
    /// <summary>
    /// Shared static executor for all ActivitySideEffect types.
    /// Requires a MonoBehaviour owner to start coroutines.
    /// Called by ActivityExecutor (during activity) and HorrorZoneTrigger (between activities).
    /// </summary>
    public static class HorrorEffectRunner
    {
        public static void Execute(ActivitySideEffect effect, MonoBehaviour coroutineOwner)
        {
            Debug.Log($"HorrorEffectRunner: Executing [{effect.type}]");

            switch (effect.type)
            {
                case SideEffectType.Sound:
                    ExecuteSound(effect);
                    break;

                case SideEffectType.LightFlicker:
                    if (effect.targetLight != null)
                        coroutineOwner.StartCoroutine(FlickerLightToggle(effect.targetLight));
                    break;

                case SideEffectType.LightFlickerIntensity:
                    if (effect.targetLight != null)
                        coroutineOwner.StartCoroutine(FlickerLightIntensity(effect));
                    break;

                case SideEffectType.MoveObject:
                    if (effect.objectToMove != null)
                        effect.objectToMove.transform.position += effect.moveOffset;
                    break;

                case SideEffectType.MovePrefabSmooth:
                    if (effect.objectToMoveSmooth != null)
                        coroutineOwner.StartCoroutine(MovePrefabSmooth(effect));
                    break;

                case SideEffectType.Screamer:
                    if (effect.screamerPrefab != null)
                        coroutineOwner.StartCoroutine(ShowScreamer(effect));
                    break;

                case SideEffectType.AnimateDoor:
                    if (effect.doorAnimator != null && !string.IsNullOrEmpty(effect.animatorTriggerName))
                        effect.doorAnimator.SetTrigger(effect.animatorTriggerName);
                    break;

                case SideEffectType.SanityDrain:
                    if (Core.GameManager.Instance != null)
                        Core.GameManager.Instance.ModifySanity(-effect.sanityDrain);
                    break;
            }
        }

        private static void ExecuteSound(ActivitySideEffect effect)
        {
            if (effect.audioClip == null) return;
            Vector3 pos = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            AudioSource.PlayClipAtPoint(effect.audioClip, pos);
        }

        private static IEnumerator FlickerLightToggle(Light light)
        {
            bool original = light.enabled;
            for (int i = 0; i < 4; i++)
            {
                light.enabled = !light.enabled;
                yield return new WaitForSeconds(0.08f);
            }
            light.enabled = original;
        }

        private static IEnumerator FlickerLightIntensity(ActivitySideEffect effect)
        {
            Light light = effect.targetLight;
            float originalIntensity = light.intensity;
            float minIntensity = originalIntensity * effect.flickerMinIntensityFraction;
            int count = effect.flickerCount > 0 ? effect.flickerCount : 4;

            for (int i = 0; i < count; i++)
            {
                light.intensity = minIntensity;
                yield return new WaitForSeconds(effect.flickerOffTime > 0f ? effect.flickerOffTime : 0.08f);
                light.intensity = originalIntensity;
                yield return new WaitForSeconds(effect.flickerOnTime > 0f ? effect.flickerOnTime : 0.15f);
            }

            light.intensity = originalIntensity;
        }

        private static IEnumerator MovePrefabSmooth(ActivitySideEffect effect)
        {
            Transform t = effect.objectToMoveSmooth.transform;
            Vector3 start = t.position;
            Vector3 end = effect.moveSmoothTarget;
            float duration = effect.moveSmoothDuration > 0f ? effect.moveSmoothDuration : 1f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                t.position = Vector3.Lerp(start, end, elapsed / duration);
                yield return null;
            }

            t.position = end;
        }

        private static IEnumerator ShowScreamer(ActivitySideEffect effect)
        {
            Vector3 spawnPos = effect.screamerSpawnPoint != null
                ? effect.screamerSpawnPoint.position
                : Vector3.zero;

            Quaternion spawnRot = effect.screamerSpawnPoint != null
                ? effect.screamerSpawnPoint.rotation
                : Quaternion.identity;

            GameObject instance = Object.Instantiate(effect.screamerPrefab, spawnPos, spawnRot);

            if (!string.IsNullOrEmpty(effect.screamerAnimatorTrigger))
            {
                Animator anim = instance.GetComponent<Animator>();
                if (anim != null)
                    anim.SetTrigger(effect.screamerAnimatorTrigger);
            }

            float duration = effect.screamerDuration > 0f ? effect.screamerDuration : 1f;
            yield return new WaitForSeconds(duration);
            Object.Destroy(instance);
        }
    }
}
