using System;
using CustomUtility;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using Slider = UnityEngine.UI.Slider;

namespace DefaultNamespace
{
    public class SpawnCountSlider : CustomMonobehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private ColliderSpawner colliderSpawner;
        [SerializeField] private TextMeshProUGUI numberText;
        protected override void Awake()
        {
            base.Awake();
            if (colliderSpawner != null &&  slider != null)
            {
                slider.maxValue = colliderSpawner.NrSpawned;
                slider.value = Constants.defaultMaxSpawnedColliders;
                ConfigureNrText();
            }
        }

        protected override void CheckReferences()
        {
            base.CheckReferences();
            ReferenceValidator.CheckComponentForNull(ref slider, gameObject, nameof(slider));
            ReferenceValidator.CheckComponentForNull(ref colliderSpawner, gameObject, nameof(colliderSpawner));
            ReferenceValidator.CheckComponentForNull(ref numberText, gameObject, nameof(numberText));
        }

        private void ConfigureNrText()
        {
            if (numberText != null)
            {
                numberText.text = $"{slider.value}";
            }
        }

        protected override void SubscribeEvents()
        {
            base.SubscribeEvents();
            if (slider == null) return;
            slider.onValueChanged.AddListener(ChangeNrSpawned);
        }

        protected override void UnsubscribeEvents()
        {
            slider.onValueChanged.RemoveListener(ChangeNrSpawned);
        }

        private void ChangeNrSpawned(float newValue)
        {
            int number = Mathf.FloorToInt(newValue);
            if (colliderSpawner != null)
            {
                Debug.Log($"change to {number}");
                ConfigureNrText();
                colliderSpawner.NrSpawned = number;
            }
        }
    }
}