using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace su.editor
{
    public class ReplaceFontEditor : EditorWindow
    {
        [MenuItem("Tools/UI/Replace Font")]
        public static void ReplaceFont()
        {
            GetWindow<ReplaceFontEditor>(true, "替换字体");
        }

        private static Font m_font;
        private static FontStyle m_fontStyle;
        private static int m_fontSize;

        private void OnGUI()
        {
            Text[] transforms = Selection.GetFiltered<Text>(SelectionMode.Deep);

            GUILayout.Label("已选中字体:" + transforms.Length);

            GUILayout.Space(10);

            #region Font

            m_font = EditorGUILayout.ObjectField(m_font, typeof(Font)) as Font;
            
            if (GUILayout.Button("替换字体"))
            {
                if (transforms.Length == 0)
                {
                    ShowNotification(new GUIContent("未选中任何字体"));
                }
                else
                {
                    foreach (var item in transforms)
                    {
                        item.font = m_font;
                        EditorUtility.SetDirty(item);
                    }

                    ShowNotification(new GUIContent("替换字体成功"));
                }

            }

            #endregion

            GUILayout.Space(10);

            #region Font Style

            //m_fontStyle = (FontStyle)EditorGUILayout.EnumPopup(m_fontStyle, GUILayout.MinWidth(100f));
            //if (GUILayout.Button("替换字体样式"))
            //{
            //    if (transforms.Length == 0)
            //    {
            //        ShowNotification(new GUIContent("未选中任何字体"));
            //    }
            //    else
            //    {
            //        foreach (var item in transforms)
            //        {
            //            item.fontStyle = m_fontStyle;
            //            EditorUtility.SetDirty(item);
            //        }

            //        ShowNotification(new GUIContent("替换字体样式成功"));
            //    }

            //}

            #endregion
        }
    }
}


