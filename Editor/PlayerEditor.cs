using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

using Editor = UnityEditor.Editor;

namespace MADev.EditorOnly
{
    [CustomEditor(typeof(Player))]
    public class PlayerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if(GUILayout.Button("Make player jump"))
            {
                Player player = target as Player;
                player.Jump();
            }
        }
    }
}
