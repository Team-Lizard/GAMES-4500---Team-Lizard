using UnityEngine;
using UnityEditor;
using JetBrains.Annotations;
using UnityEngine.UI;

[CustomPropertyDrawer(typeof(ComponentTitleAttribute))]
public class ComponentTitleDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.LabelField(position, label.text, "Use [ComponentTitle] with strings only.");
            return;
        }

        EditorGUI.BeginProperty(position, label, property);

        GUIStyle headerStyle = new GUIStyle(EditorStyles.textField)
        {
            fontStyle = FontStyle.Bold,
            fontSize = 13,
            alignment = TextAnchor.MiddleLeft
        };

        property.stringValue = EditorGUI.TextField(position, property.stringValue, headerStyle);

        if (string.IsNullOrEmpty(property.stringValue))
        {
            ComponentTitleAttribute titleAttribute = (ComponentTitleAttribute)attribute;

            GUIStyle placeholderStyle = new GUIStyle(EditorStyles.label)
            {
                fontStyle = FontStyle.Italic,
                normal = { textColor = Color.gray }
            };

            Rect placeholderRect = new Rect(position.x + 4, position.y, position.width, position.height);
            EditorGUI.LabelField(placeholderRect, titleAttribute.Placeholder, placeholderStyle);
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return base.GetPropertyHeight(property, label) + 6f;
    }
}