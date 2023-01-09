using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace su.editor
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(AutoRotation))]
    public class UIEditorAutoRotation : Editor
    {
        SerializedProperty m_speed;
        SerializedProperty m_autoPlay;
        SerializedProperty m_isPlaying;
        SerializedProperty m_orientation;
        SerializedProperty m_useAxis;

        private int m_orientationIndex;

        private void OnEnable()
        {
            m_speed = serializedObject.FindProperty("Speed");
            m_autoPlay = serializedObject.FindProperty("AutoPlay");
            m_isPlaying = serializedObject.FindProperty("m_isPlaying");
            m_orientation = serializedObject.FindProperty("Orientation");
        }

        public override void OnInspectorGUI()
        {
            AutoRotation t = target as AutoRotation;


            EditorGUILayout.PropertyField(m_speed);
            EditorGUILayout.PropertyField(m_autoPlay);
            //EditorGUILayout.PropertyField(m_isPlaying);

            EditorGUILayout.BeginHorizontal(); 

            EditorGUILayout.PropertyField(m_orientation);

            m_orientationIndex = EditorGUILayout.Popup(m_orientationIndex, new string[] { "Default", "X Axis", "Y Axis", "Z Axis" }, GUILayout.Width(30));

            if (m_orientationIndex == 1)
            {
                t.Orientation = Vector3.right;
            }
            else if (m_orientationIndex == 2)
            {
                t.Orientation = Vector3.up;
            }
            else if (m_orientationIndex == 3)
            {
                t.Orientation = Vector3.forward;
            }

            t.Orientation = t.Orientation.normalized;

            EditorGUILayout.EndHorizontal();

            serializedObject.ApplyModifiedProperties();

            var isPlaying = t.IsPlaying;

            if (GUILayout.Button(isPlaying ? "Stop" : "Play"))
            {
                if (isPlaying) t.Stop();
                else t.Play(); 
            }

        }
    }
}