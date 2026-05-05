using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PrefabPainterWindow : EditorWindow
{
    [MenuItem("Tools/Prefab Painter")]
    public static void OpenWindow()
    {

        GetWindow<PrefabPainterWindow>("Prefab Painter");
    }

    public List<GameObject> prefabs = new List<GameObject>();
    public int selectedIndex = 0;
    public Transform parent;

    GameObject lastInstance;

    void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    // Aquí farem la interfície
    void OnGUI()
    {
        EditorGUILayout.LabelField("Prefabs disponibles", EditorStyles.boldLabel);

        int removeIndex = -1;

        // Llista de prefabs
        for (int i = 0; i < prefabs.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();

            prefabs[i] = (GameObject)EditorGUILayout.ObjectField(prefabs[i], typeof(GameObject), false);

            if (GUILayout.Button("X", GUILayout.Width(20)))
            {
                removeIndex = i;
            }

            EditorGUILayout.EndHorizontal();
        }

        if (removeIndex >= 0)
        {
            prefabs.RemoveAt(removeIndex);
        }

        if (GUILayout.Button("Afegir prefab"))
        {
            prefabs.Add(null);
        }

        EditorGUILayout.Space();

        // Selector de prefab actiu
        if (prefabs.Count > 0)
        {
            string[] noms = new string[prefabs.Count];
            for (int i = 0; i < prefabs.Count; i++)
            {
                noms[i] = prefabs[i] != null ? prefabs[i].name : "NULL";
            }

            selectedIndex = EditorGUILayout.Popup("Prefab actiu", selectedIndex, noms);
        }
        else
        {
            EditorGUILayout.HelpBox("Afegeix almenys un prefab.", MessageType.Info);
        }

        EditorGUILayout.Space();

        // Parent
        parent = (Transform)EditorGUILayout.ObjectField("Pare a l'escena", parent, typeof(Transform), true);
    }


    // Aquí capturarem el ratolí a la Scene
    void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;

        if (prefabs.Count == 0 || prefabs[selectedIndex] == null)
            return;

        int controlID = GUIUtility.GetControlID(FocusType.Passive);

        if (e.type == EventType.Layout)
        {
            HandleUtility.AddDefaultControl(controlID);
        }

        if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GameObject prefab = prefabs[selectedIndex];

                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Undo.RegisterCreatedObjectUndo(instance, "Create prefab");

                instance.transform.position = hit.point;
                if (parent != null)
                    instance.transform.SetParent(parent);

                lastInstance = instance;

                e.Use();
            }
        }

        // Aquí després farem el drag per orientar
        if (e.type == EventType.MouseDrag && e.button == 0 && lastInstance != null && !e.alt)
        {
            Undo.RecordObject(lastInstance.transform, "Rotate prefab");

            float rotationAmount = e.delta.x; // pots escalar-ho si gira massa ràpid
            lastInstance.transform.Rotate(Vector3.up, rotationAmount, Space.World);

            e.Use();
        }

        if (e.type == EventType.MouseUp && e.button == 0)
        {
            lastInstance = null; // ja no orientem més
        }

    }

}
