using UnityEngine;
using UnityEditor;
using JetBrains.Annotations;
using UnityEngine.UI;

[CustomPropertyDrawer(typeof(ComponentDescriptionAttribute))]
public class ComponentDescriptionDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.LabelField(position, label.text, "Use [ComponentDescription] with strings only.");
            return;
        }

        EditorGUI.BeginProperty(position, label, property);

        GUIStyle headerStyle = new GUIStyle(EditorStyles.textField)
        {
            alignment = TextAnchor.MiddleLeft
        };

        Rect prefixRect = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);
        property.stringValue = EditorGUI.TextField(prefixRect, property.stringValue, headerStyle);

        if (string.IsNullOrEmpty(property.stringValue))
        {
            ComponentDescriptionAttribute titleAttribute = (ComponentDescriptionAttribute)attribute;

            GUIStyle placeholderStyle = new GUIStyle(EditorStyles.label)
            {
                fontStyle = FontStyle.Italic,
                normal = { textColor = Color.gray }
            };

            EditorGUI.LabelField(prefixRect, titleAttribute.Placeholder, placeholderStyle);
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return base.GetPropertyHeight(property, label) + 6f;
    }
}