using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[CustomPropertyDrawer(typeof(ShowInstanceDescriptionAttribute))]
public class ShowInstanceDescriptionDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        Rect fieldRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);

        EditorGUI.PropertyField(fieldRect, property, label);

        if (property.propertyType == SerializedPropertyType.ObjectReference &&
        property.objectReferenceValue is IDescribedComponent namedComponent &&
        !string.IsNullOrEmpty(namedComponent.InstanceDescription))
        {
            Rect labelRect = new Rect(
                position.x + EditorGUIUtility.labelWidth,
                position.y + EditorGUIUtility.singleLineHeight,
                position.width - EditorGUIUtility.labelWidth,
                EditorGUIUtility.singleLineHeight
            );

            GUIStyle tagStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                fontStyle = FontStyle.Bold
            };

            EditorGUI.LabelField(labelRect, $"   ⤷   {namedComponent.InstanceDescription}", tagStyle);
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        if (property.propertyType == SerializedPropertyType.ObjectReference &&
        property.objectReferenceValue is IDescribedComponent namedComponent &&
        !string.IsNullOrEmpty(namedComponent.InstanceDescription))
        {
            return EditorGUIUtility.singleLineHeight * 2;
        }
        return EditorGUIUtility.singleLineHeight;
    }
}