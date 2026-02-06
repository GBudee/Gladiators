using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Lean.Pool;
using MEC;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using Utilities;

namespace Audio
{
    public class AudioController : MonoBehaviour
    {
        private static AudioController _instance;

        // Audio spawning
        private Dictionary<string, AudioHelper> _audioPrefabs = new();
        private List<(string label, AudioHelper instance)> _spawnedAudio = new();
        
        void Awake()
        {
            var allAudioPrefabs = Resources.LoadAll<AudioHelper>("Audio");
            foreach (var sound in allAudioPrefabs) _audioPrefabs.Add(sound.gameObject.name, sound);
        }
        
        public AudioHelper Play(string label, Vector3? pos = null, Transform anchor = null, float? customPitch = null
            , int? randomizer = null, System.Action onComplete = null)
        {
            string clipName = label;
            if (randomizer != null) clipName += Random.Range(1, randomizer.Value + 1).ToString(); // Randomize clip selection
            if (!_audioPrefabs.TryGetValue(clipName, out var audioHelper)) // Find audio prefab
            {
                Debug.LogError($"Audio clip \"{label}\" doesn't exist.");
                return null;
            }
            
            // Spawn audio prefab
            var instance = LeanPool.Spawn(audioHelper, pos ?? anchor?.position ?? Vector3.zero, Quaternion.identity, anchor ?? transform);
            _spawnedAudio.Add((label, instance));
            
            // Play sound, and despawn when done
            instance.Play(customPitch);
            Timing.RunCoroutine(DespawnFinishedAudio());
            IEnumerator<float> DespawnFinishedAudio()
            {
                yield return Timing.WaitUntilFalse(() => instance.IsPlaying);
                LeanPool.Despawn(instance);
                _spawnedAudio.Remove((label, instance));
                onComplete?.Invoke();
            }

            return instance;
        }
        
        public void FadeAll(string label)
        {
            foreach (var (clipLabel, instance) in _spawnedAudio)
            {
                if (clipLabel == label) instance.FadeOut();
            }
        }
    }
}