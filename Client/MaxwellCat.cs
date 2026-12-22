using System;
using Comfort.Common;
using EFT.Interactive;
using UnityEngine;

namespace viniHNS.MaxwellCat
{
    // Behaviour added to an instance of the bundle's prefab:
    // MaxwellCat (AudioSource with his song)
    //   Pivot                 moved by the dance
    //     Mesh
    //   InteractiveCollider   what the player's interaction raycast hits (layer Interactive)
    public class MaxwellCat : InteractableObject
    {
        private const float BlendTime = 0.25f;

        public static MaxwellCat Instance { get; private set; }

        public bool IsDancing { get; private set; }

        private Transform _pivot;
        private AudioSource _audio;
        private Vector3[] _vertices;
        private float _halfWidth;
        private float _danceTime;
        private float _blend;
        private float _musicStartedAt;
        private bool _atRest = true;

        public MaxwellCat(IntPtr pointer) : base(pointer)
        {
        }

        public static MaxwellCat Create(Transform parent)
        {
            GameObject root = Instantiate(MaxwellBundle.Prefab, parent, false);
            root.name = "MaxwellCat";
            MaxwellCat cat = root.AddComponent<MaxwellCat>();
            try
            {
                cat.Init();
            }
            catch
            {
                Destroy(root);
                throw;
            }

            return cat;
        }

        private void Init()
        {
            _pivot = transform.Find("Pivot");
            _audio = GetComponent<AudioSource>();
            MeshFilter filter = GetComponentInChildren<MeshFilter>(true);
            if (_pivot == null || _audio == null || filter == null || filter.sharedMesh == null)
            {
                throw new InvalidOperationException("the Maxwell prefab is missing its Pivot, AudioSource or mesh");
            }

            Mesh mesh = filter.sharedMesh;
            Bounds bounds = mesh.bounds;
            // He rests on less than the full width of the mesh.
            _halfWidth = bounds.extents.x * 0.7f;
            _vertices = mesh.isReadable ? mesh.vertices : BoxCorners(bounds);

            if (Plugin.UseGameMixer.Value && Singleton<BetterAudio>.Instantiated)
            {
                // "Main/Environment/CommonSounds", the game's group for plain world sounds.
                _audio.outputAudioMixerGroup = Singleton<BetterAudio>.Instance.VeryStandartMixerGroup;
            }

            Instance = this;
        }

        public void Toggle()
        {
            if (IsDancing)
            {
                StopDance();
            }
            else
            {
                StartDance();
            }

            // Same as the game's own switches: the player's next interaction raycast rebuilds the menu.
            SetStateUpdateTime();
        }

        public void StartDance()
        {
            IsDancing = true;
            _danceTime = 0f;
            if (_audio.clip != null)
            {
                _audio.loop = Plugin.LoopMusic.Value;
                _audio.volume = Plugin.Volume.Value;
                _audio.time = 0f;
                _audio.Play();
                _musicStartedAt = Time.unscaledTime;
            }
        }

        public void StopDance()
        {
            IsDancing = false;
            if (_audio != null)
            {
                _audio.Stop();
            }
        }

        private void Update()
        {
            if (_pivot == null)
            {
                return;
            }

            if (IsDancing)
            {
                _danceTime += Time.deltaTime;
                _audio.volume = Plugin.Volume.Value;

                bool songEnded = _audio.clip != null && !_audio.loop && !_audio.isPlaying
                                 && Application.isFocused && Time.unscaledTime - _musicStartedAt > 0.5f;
                if (songEnded)
                {
                    StopDance();
                    SetStateUpdateTime();
                }
            }
            else if (_atRest)
            {
                return;
            }

            _blend = Mathf.MoveTowards(_blend, IsDancing ? 1f : 0f, Time.deltaTime / BlendTime);
            ApplyPose();
        }

        // He tips to one side on every beat, rolling over the low edge of his body instead of
        // spinning around his center, and flattens a little as he settles.
        private void ApplyPose()
        {
            if (_blend <= 0f)
            {
                _pivot.localPosition = Vector3.zero;
                _pivot.localRotation = Quaternion.identity;
                _pivot.localScale = Vector3.one;
                _atRest = true;
                return;
            }

            _atRest = false;

            // Follow the song's own clock while it plays, so the dance cannot drift off the beat.
            float seconds = _audio.isPlaying ? (float)_audio.timeSamples / _audio.clip.frequency : _danceTime;
            float beats = (seconds - Plugin.BeatOffset.Value) * Plugin.Bpm.Value / 60f;
            float wave = Mathf.Cos(beats * Mathf.PI);

            // Flattens the top of the wave: he lingers on each side and still crosses the middle smoothly.
            float snap = Plugin.SwaySnap.Value * 4f;
            float shaped = snap > 0.01f ? (float)(Math.Tanh(snap * wave) / Math.Tanh(snap)) : wave;

            float roll = Plugin.SwayAngle.Value * shaped * _blend;
            float squash = Plugin.Squash.Value * Mathf.Abs(shaped) * _blend;

            Quaternion rotation = Quaternion.Euler(0f, 0f, roll);
            var scale = new Vector3(1f + squash * 0.5f, 1f - squash, 1f + squash * 0.5f);

            // Keep the lowest point of the tilted body on the bench.
            float lowest = float.MaxValue;
            for (int i = 0; i < _vertices.Length; i++)
            {
                lowest = Mathf.Min(lowest, (rotation * Vector3.Scale(_vertices[i], scale)).y);
            }

            // A positive roll lifts the +X side, so he leans over to -X.
            var contact = new Vector3(-Mathf.Sign(roll) * _halfWidth, 0f, 0f);
            Vector3 lean = contact - rotation * contact;

            _pivot.localRotation = rotation;
            _pivot.localScale = scale;
            _pivot.localPosition = new Vector3(lean.x, -lowest, 0f);
        }

        private static Vector3[] BoxCorners(Bounds bounds)
        {
            Vector3 min = bounds.min;
            Vector3 max = bounds.max;
            return new[]
            {
                new Vector3(min.x, min.y, min.z), new Vector3(max.x, min.y, min.z),
                new Vector3(min.x, min.y, max.z), new Vector3(max.x, min.y, max.z),
                new Vector3(min.x, max.y, min.z), new Vector3(max.x, max.y, min.z),
                new Vector3(min.x, max.y, max.z), new Vector3(max.x, max.y, max.z),
            };
        }

        private void OnDisable()
        {
            StopDance();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
