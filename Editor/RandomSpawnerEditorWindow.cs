using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MADev.EditorOnly
{
    public class RandomSpawnerEditorWindow : EditorWindow
    {
        [SerializeField]
        private GameObject _prefabToSpawn = null;

        [SerializeField]
        private int _quantity = 100;

        [SerializeField]
        private Vector3 _spawnArea = Vector3.one * 100;


        [MenuItem("Tools/RandomSpawner")]
        public static void OpenWindow()
        {
            RandomSpawnerEditorWindow window = GetWindow<RandomSpawnerEditorWindow>("Random Spawner");
            window.Show();
        }

        private void OnGUI()
        {
            _prefabToSpawn = (GameObject)EditorGUILayout.ObjectField("Perfab To Spawn",_prefabToSpawn, typeof(GameObject),false) as GameObject;
            _quantity =  EditorGUILayout.IntField("Quantity", _quantity);
            _spawnArea = EditorGUILayout.Vector3Field("Spawn Area", _spawnArea);
            if(GUILayout.Button("Spawn Objects Randomly"))
            {
                for (int i = 0; i < _quantity; i++)
                {
                    Vector3 randomPosition = new Vector3(Random.Range(0, _spawnArea.x), Random.Range(0, _spawnArea.y), Random.Range(0, _spawnArea.z));
                    Instantiate(_prefabToSpawn, randomPosition, Random.rotation);
                }
                
            }
        }
    }
}
