using System;
using Comfort.Common;
using EFT;
using EFT.Hideout;
using EFT.Quests;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace viniHNS.MaxwellCat
{
    // Lives in the hideout scene and keeps Maxwell in sync with the profile: he shows up as soon
    // as the quest is completed and follows the shooting range as it gets upgraded.
    public class MaxwellSpawner : MonoBehaviour
    {
        private const float CheckInterval = 0.25f;

        private HideoutController _controller;
        private MaxwellCat _cat;
        private float _nextCheck;
        private bool _failed;
        private bool _questDone;

        private static MaxwellSpawner _instance;

        public MaxwellSpawner(IntPtr pointer) : base(pointer)
        {
        }

        public static void Attach(HideoutController controller)
        {
            if (_instance == null)
            {
                var host = new GameObject("MaxwellSpawner");
                // A root object of the hideout scene: unloaded together with it.
                SceneManager.MoveGameObjectToScene(host, controller.gameObject.scene);
                _instance = host.AddComponent<MaxwellSpawner>();
            }

            _instance._controller = controller;
            _instance._failed = false;
            _instance._questDone = false;
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        private void Update()
        {
            if (_failed || Time.unscaledTime < _nextCheck)
            {
                return;
            }

            _nextCheck = Time.unscaledTime + CheckInterval;
            try
            {
                Refresh();
            }
            catch (Exception ex)
            {
                _failed = true;
                Plugin.LogSource.LogError($"Maxwell could not be placed in the hideout: {ex}");
            }
        }

        private void Refresh()
        {
            if (!TryGetSpot(out Vector3 position, out float yaw))
            {
                if (_cat != null)
                {
                    Destroy(_cat.gameObject);
                    _cat = null;
                }

                return;
            }

            if (!MaxwellBundle.Load())
            {
                // Already logged.
                _failed = true;
                return;
            }

            if (_cat == null)
            {
                _cat = MaxwellCat.Create(transform);
            }

            // Only touch the transform when something changed: every write also re-syncs the collider.
            Transform cat = _cat.transform;
            Vector3 targetPosition = position + Plugin.PositionOffset.Value;
            Quaternion targetRotation = Quaternion.Euler(0f, yaw + Plugin.YawOffset.Value, 0f);
            Vector3 targetScale = Vector3.one * Plugin.Scale.Value;
            if (cat.position != targetPosition || cat.rotation != targetRotation)
            {
                cat.SetPositionAndRotation(targetPosition, targetRotation);
            }

            if (cat.localScale != targetScale)
            {
                cat.localScale = targetScale;
            }
        }

        [HideFromIl2Cpp]
        private bool TryGetSpot(out Vector3 position, out float yaw)
        {
            position = default;
            yaw = 0f;
            // A completed quest stays completed: stop looking once it is.
            _questDone = _questDone || QuestCompleted();
            if (!_questDone && !Plugin.ForceUnlock.Value)
            {
                return false;
            }

            if (Plugin.OverridePosition.Value)
            {
                position = Plugin.OverridePositionValue.Value;
                yaw = Plugin.OverrideYaw.Value;
                return true;
            }

            if (_controller == null
                || !_controller.Areas.TryGetValue(EAreaType.ShootingRange, out HideoutArea area)
                || area == null || area.Data == null)
            {
                return false;
            }

            return MaxwellPlacement.TryGet(area.transform, area.Data.CurrentLevel, out position, out yaw);
        }

        private static bool QuestCompleted()
        {
            if (!Singleton<HideoutRepresentation>.Instantiated)
            {
                return false;
            }

            Profile profile = Singleton<HideoutRepresentation>.Instance._session?.Profile;
            if (profile?.QuestsData == null)
            {
                return false;
            }

            foreach (QuestStatusData quest in profile.QuestsData)
            {
                if (quest.Id == Plugin.QuestId && quest.Status == EQuestStatus.Success)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
