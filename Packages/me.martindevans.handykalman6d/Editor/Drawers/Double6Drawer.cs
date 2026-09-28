using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using UnityEditor;
using UnityEngine;

namespace Editor.Drawers
{
    [CustomPropertyDrawer(typeof(double6))]
    public class Double6Drawer
        : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.LabelField(position, label, new GUIContent(property.boxedValue.ToString()));
        }
    }

    [CustomPropertyDrawer(typeof(double1x6))]
    public class Double1x6Drawer
        : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.LabelField(position, label, new GUIContent(property.boxedValue.ToString()));
        }
    }

    [CustomPropertyDrawer(typeof(double6x1))]
    public class Double6x1Drawer
        : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.LabelField(position, label, new GUIContent(property.boxedValue.ToString()));
        }
    }
}
