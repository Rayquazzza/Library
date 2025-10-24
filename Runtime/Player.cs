using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MADev
{
    [RequireComponent(typeof(Rigidbody))]
    public class Player : MonoBehaviour
    {
        [SerializeField] private bool _canAttack = true;
        [SerializeField, EnableIf(nameof(_canAttack))]
        private float _attackRange = 4.0f;


        [Header("Debug")]

        [SerializeField]
        private bool _showDebugUGUI = false;

        private Rigidbody _rigidbody = null;


        public void Jump()
        {
            Debug.Log("SAUTE");
        }

        private void OnGUI()
        {
            if (!_showDebugUGUI) return;
            float speed = _rigidbody.velocity.magnitude;
            using (new GUILayout.VerticalScope(GUI.skin.box))
            {
                using(new GUILayout.HorizontalScope())
                {
                    GUILayout.Label("Player speed");
                    GUILayout.Label(speed.ToString("0.000"));
                }
            }
        }
    }
}
