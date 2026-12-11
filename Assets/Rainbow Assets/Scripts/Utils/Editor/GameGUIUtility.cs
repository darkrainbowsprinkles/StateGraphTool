using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace RainbowAssets.Utils.Editor
{
    public static class GameGUIUtlity
    {
        const string inputActionsAssetPath = "Assets/Rainbow Assets/Demo/Assets/State Machine Input Actions.inputactions";

        public enum EExampleMode
        {
            Slow,
            Balanced,
            Fast
        }

        public static void DrawTextField(VisualElement container, SerializedProperty property, string label)
        {
            TextField messageField = new(label);
            messageField.BindProperty(property);

            messageField.RegisterValueChangedCallback(evt =>
            {
                property.stringValue = messageField.value;
                property.serializedObject.ApplyModifiedProperties();
            });

            container.Add(messageField);
        }

        public static void DrawSlider(VisualElement container, SerializedProperty property, string label, float minValue, float maxValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(maxValue), "Maximum value must be greater than or equal to minimum value.");
            }

            string currentValue = property.stringValue;
            float sliderValue = minValue;
            bool isValidValue = string.IsNullOrWhiteSpace(currentValue)
                || (float.TryParse(currentValue, NumberStyles.Float, CultureInfo.InvariantCulture, out sliderValue)
                    && !float.IsNaN(sliderValue)
                    && !float.IsInfinity(sliderValue));

            if (!isValidValue)
            {
                container.Add(new HelpBox($"'{currentValue}' is not a valid number for {label}. Moving the slider will replace it.", HelpBoxMessageType.Warning));
                sliderValue = minValue;
            }

            Slider slider = new(label, minValue, maxValue);
            slider.showInputField = true;
            slider.SetValueWithoutNotify(Mathf.Clamp(sliderValue, minValue, maxValue));
            slider.RegisterValueChangedCallback(evt =>
            {
                property.stringValue = evt.newValue.ToString("R", CultureInfo.InvariantCulture);
                property.serializedObject.ApplyModifiedProperties();
            });

            container.Add(slider);
        }

        public static void DrawEnum<TEnum>(VisualElement container, SerializedProperty property, string label) where TEnum : struct, Enum
        {
            List<string> enumValues = new(Enum.GetNames(typeof(TEnum)));

            if (enumValues.Count == 0)
            {
                container.Add(new HelpBox($"No values found for {typeof(TEnum).Name}.", HelpBoxMessageType.Info));
                return;
            }

            DrawList(container, property, enumValues, label);
        }

        public static void DrawList(VisualElement container, SerializedProperty property, List<string> list, string label)
        {
            string currentValue = property.stringValue;

            if (string.IsNullOrEmpty(currentValue) || !list.Contains(currentValue))
            {
                currentValue = list[0];
                property.stringValue = currentValue;
                property.serializedObject.ApplyModifiedProperties();
            }

            PopupField<string> popup = new(label, list, currentValue);

            popup.RegisterValueChangedCallback(evt =>
            {
                property.stringValue = evt.newValue;
                property.serializedObject.ApplyModifiedProperties();
            });

            container.Add(popup);
        }

        public static void DrawDerivedTypes(VisualElement container, SerializedProperty property, Type type, string label)
        {
            List<string> derivedTypesNames = GetDerivedTypesNames(type);

            if (derivedTypesNames == null || derivedTypesNames.Count == 0)
            {
                DrawTextField(container, property, label);
                container.Add(new HelpBox($"Derived types from {type.Name} not found", HelpBoxMessageType.Info));
                return;
            }

            DrawList(container, property, derivedTypesNames, label);
        }

        public static void DrawInputActions(VisualElement container, SerializedProperty property)
        {
            List<string> inputActionNames = GetInputActionNames();

            if (inputActionNames == null || inputActionNames.Count == 0)
            {
                DrawTextField(container, property, "Input Action");
                container.Add(new HelpBox($"InputActionAsset not found at '{inputActionsAssetPath}", HelpBoxMessageType.Info));
                return;
            }

            DrawList(container, property, inputActionNames, "Input Action");
        }

        static List<string> GetInputActionNames()
        {
            InputActionAsset inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(inputActionsAssetPath);

            if (inputActions == null)
            {
                return null;
            }

            List<string> inputActionNames = new();

            foreach (InputAction action in inputActions)
            {
                inputActionNames.Add(action.name);
            }

            return inputActionNames;
        }

        static List<string> GetDerivedTypesNames(Type type)
        {
            List<string> derivedTypes = new();

            foreach (var derivedType in TypeCache.GetTypesDerivedFrom(type))
            {
                derivedTypes.Add(derivedType.Name);
            }

            return derivedTypes;
        }
    }
}