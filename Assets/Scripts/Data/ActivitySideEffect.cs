using System;
using UnityEngine;

namespace LoopedIn.Data
{
    public enum SideEffectType { Sound, LightFlicker, LightFlickerIntensity, MoveObject, MovePrefabSmooth, Screamer, AnimateDoor, SanityDrain }

    public enum ConditionType
    {
        OnDay,
        DayAtLeast,
        DayAtMost,
        SanityBelow,
        SanityAbove,
        BalanceBelow,
        BalanceAbove,
        ActivityCompletedAtLeast, // Phase 3
        ActivityCompletedAtMost,  // Phase 3
    }

    [Serializable]
    public class SideEffectCondition
    {
        public ConditionType type;
        public float value;
        public ActivityType trackedActivity; // used only for ActivityCompletedAtLeast / AtMost
    }

    [Serializable]
    public class ActivitySideEffect
    {
        [Range(0f, 1f)] public float triggerAtProgress; // 0.0–1.0 (e.g. 0.5 = halfway)
        public SideEffectType type;

        // Sound
        public AudioClip audioClip;

        // LightFlicker (toggle on/off)
        public Light targetLight;

        // LightFlickerIntensity
        public int flickerCount;
        [Range(0f, 1f)] public float flickerMinIntensityFraction;
        public float flickerOnTime;
        public float flickerOffTime;

        // MoveObject (instant)
        public GameObject objectToMove;
        public Vector3 moveOffset;

        // MovePrefabSmooth (lerp)
        public GameObject objectToMoveSmooth;
        public Vector3 moveSmoothTarget;
        public float moveSmoothDuration;

        // Screamer
        public GameObject screamerPrefab;
        public float screamerDuration;
        public Transform screamerSpawnPoint;
        public string screamerAnimatorTrigger;

        // AnimateDoor
        public Animator doorAnimator;
        public string animatorTriggerName;

        // SanityDrain
        public int sanityDrain;

        [Header("Probability")]
        [Range(0f, 1f)] public float triggerChance = 1f; // 1.0 = always fire
        [Header("Conditions (ALL must pass)")]
        public SideEffectCondition[] conditions = new SideEffectCondition[0];
    }
}
