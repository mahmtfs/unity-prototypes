using UnityEngine;
using UnityEditor;

namespace CraterDefence
{
    [CustomEditor(typeof(TerrainGenerator))]
    public class TerrainGeneratorEditor : Editor
    {
        private SerializedProperty squareTerrainProp;
        private SerializedProperty chunksXProp;
        private SerializedProperty chunksZProp;
        private SerializedProperty craterDiameterProp;
        private SerializedProperty craterDepthProp;
        private SerializedProperty chunkSizeProp;
        private SerializedProperty chunkResProp;
        private SerializedProperty terrainMatProp;
        private SerializedProperty craterSteepnessProp;
        private SerializedProperty terrainAmplitudeProp;

        private void OnEnable()
        {
            squareTerrainProp = serializedObject.FindProperty("squareTerrain");
            chunksXProp = serializedObject.FindProperty("chunksX");
            chunksZProp = serializedObject.FindProperty("chunksZ");
            craterDiameterProp = serializedObject.FindProperty("craterDiameter");
            craterDepthProp = serializedObject.FindProperty("craterDepth");
            chunkSizeProp = serializedObject.FindProperty("chunkSize");
            chunkResProp = serializedObject.FindProperty("chunkRes");
            terrainMatProp = serializedObject.FindProperty("terrainMaterial");
            craterSteepnessProp = serializedObject.FindProperty("craterSteepness");
            terrainAmplitudeProp = serializedObject.FindProperty("terrainAmplitude");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(squareTerrainProp, new GUIContent("Square Terrain"));

            if (squareTerrainProp.boolValue)
            {
                EditorGUILayout.PropertyField(chunksXProp, new GUIContent("X/Z Chunks"));
                chunksZProp.intValue = chunksXProp.intValue;
            }
            else
            {
                EditorGUILayout.PropertyField(chunksXProp, new GUIContent("X Chunks"));
                EditorGUILayout.PropertyField(chunksZProp, new GUIContent("Z Chunks"));
            }

            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(terrainAmplitudeProp, new GUIContent("Terrain Amplitude"));
            EditorGUILayout.PropertyField(chunkSizeProp, new GUIContent("Chunk Size"));
            EditorGUILayout.PropertyField(chunkResProp, new GUIContent("Chunk Resolution"));
            EditorGUILayout.PropertyField(craterDiameterProp, new GUIContent("Crater Diameter"));
            EditorGUILayout.PropertyField(craterDepthProp, new GUIContent("Crater Depth"));
            EditorGUILayout.PropertyField(craterSteepnessProp, new GUIContent("Crater Steepness"));
            EditorGUILayout.PropertyField(terrainMatProp, new GUIContent("Terrain Material"));

            serializedObject.ApplyModifiedProperties();
        }
    }
}