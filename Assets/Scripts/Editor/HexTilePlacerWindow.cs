using UnityEngine;
using UnityEditor;

public class HexTilePlacerWindow : EditorWindow
{
    [SerializeField] private GameObject[] tilePrefabsArray = new GameObject[0];
    [SerializeField] private GameObject[] decorationPrefabsArray = new GameObject[0];
    [SerializeField] private GameObject placementParentContext;

    private int selectedTilePaletteIndex = -1;
    private int selectedDecorationPaletteIndex = -1;
    private int currentSelectedTab = 0;
    private readonly string[] mainTabLabels = { "Tiles", "Decorations" };

    private bool isPlacementModeActive = false;
    private int uiSelectedPlacementLayer = 0;

    private readonly float[] tileRotationAngleOptions = { 0f, 60f, 120f, 180f, 240f, 300f };
    private readonly string[] tileRotationLabelOptions = { "0°", "60°", "120°", "180°", "240°", "300°" };
    private int selectedTileRotationIndex = 0;

    private float currentDecorationPlacementRotation = 0f;
    private float currentDecorationPlacementOffsetY = 0f;

    private HexGridManager gridManagerInstance;
    private SerializedObject serializedWindowObject;
    private bool prefabsInListsWereModifiedThisCycle = false;

    [MenuItem("Tools/Hex Grid Placer")]
    public static void OpenPlacerWindow()
    {
        HexTilePlacerWindow window = GetWindow<HexTilePlacerWindow>("Hex Placer");
        window.Show();
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
        gridManagerInstance = HexGridManager.Instance;
        serializedWindowObject = new SerializedObject(this);
        HexTilePlacement.Cleanup();
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        HexTilePlacement.Cleanup();

        if (serializedWindowObject != null)
        {
            serializedWindowObject.Dispose();
            serializedWindowObject = null;
        }
    }

    private void OnDestroy()
    {
        HexTilePlacement.Cleanup();
    }

    private void OnGUI()
    {
        InitializeSerializedObject();

        prefabsInListsWereModifiedThisCycle = false;

        DrawWindowHeader();
        DrawGridManagerSection();

        if (gridManagerInstance == null)
        {
            EditorGUILayout.HelpBox("HexGridManager is required.", MessageType.Error);
            FinalizeGUI();
            return;
        }

        DrawSceneControlsHelp();
        DrawTabSelection();
        DrawPrefabPalettes();
        DrawPlacementSettings();
        DrawPlacementModeToggle();

        FinalizeGUI();
    }

    private void InitializeSerializedObject()
    {
        if (serializedWindowObject == null)
        {
            serializedWindowObject = new SerializedObject(this);
        }
        serializedWindowObject.Update();
    }

    private void FinalizeGUI()
    {
        serializedWindowObject.ApplyModifiedProperties();

        if (prefabsInListsWereModifiedThisCycle)
        {
            AssetDatabase.SaveAssets();
        }
    }

    private void DrawWindowHeader()
    {
        EditorGUILayout.LabelField("Ultra Simple Hex Placer", EditorStyles.boldLabel);
        EditorGUILayout.Space();
    }

    private void DrawGridManagerSection()
    {
        if (gridManagerInstance == null)
        {
            gridManagerInstance = HexGridEditorUtility.FindManagerInScene();
        }

        EditorGUILayout.LabelField("Grid Manager Configuration", EditorStyles.boldLabel);

        if (gridManagerInstance == null)
        {
            if (GUILayout.Button("Create HexGridManager Object"))
            {
                CreateNewGridManager();
            }
        }
        else
        {
            DrawGridManagerProperties();
        }

        EditorGUILayout.Space();
    }

    private void CreateNewGridManager()
    {
        GameObject managerGameObject = new GameObject("HexGridManager");
        gridManagerInstance = managerGameObject.AddComponent<HexGridManager>();

        Undo.RegisterCreatedObjectUndo(managerGameObject, "Create GM");
        Selection.activeObject = managerGameObject;
        EditorGUIUtility.PingObject(managerGameObject);
    }

    private void DrawGridManagerProperties()
    {
        EditorGUILayout.ObjectField("Active Manager:", gridManagerInstance, typeof(HexGridManager), true);

        SerializedObject managerSerializedObject = new SerializedObject(gridManagerInstance);
        SerializedProperty hexSizeProperty = managerSerializedObject.FindProperty(nameof(HexGridManager.hexSize));
        SerializedProperty layerHeightProperty = managerSerializedObject.FindProperty(nameof(HexGridManager.layerHeight));

        EditorGUILayout.PropertyField(hexSizeProperty);
        EditorGUILayout.PropertyField(layerHeightProperty);

        if (managerSerializedObject.ApplyModifiedProperties() && !Application.isPlaying)
        {
            EditorUtility.SetDirty(gridManagerInstance);
        }
    }

    private void DrawSceneControlsHelp()
    {
        EditorGUILayout.LabelField("Scene Controls:", EditorStyles.miniBoldLabel);
        EditorGUILayout.LabelField("  Left Click: Place selected item.", EditorStyles.miniLabel);
        EditorGUILayout.Space();
    }

    private void DrawTabSelection()
    {
        currentSelectedTab = GUILayout.Toolbar(currentSelectedTab, mainTabLabels);
        EditorGUILayout.Space();
    }

    private void DrawPrefabPalettes()
    {
        string currentArrayFieldName = (currentSelectedTab == 0) ? nameof(tilePrefabsArray) : nameof(decorationPrefabsArray);
        string paletteHeaderLabel = (currentSelectedTab == 0) ? "Tile Prefabs" : "Decoration Prefabs";
        GridObjectType typeToEnsure = (currentSelectedTab == 0) ? GridObjectType.Tile : GridObjectType.Decoration;

        EditorGUILayout.LabelField(paletteHeaderLabel + " Selection", EditorStyles.boldLabel);

        SerializedProperty prefabArrayProperty = serializedWindowObject.FindProperty(currentArrayFieldName);

        EditorGUI.BeginChangeCheck();
        EditorGUILayout.PropertyField(prefabArrayProperty, new GUIContent(paletteHeaderLabel + " List"), true);

        if (EditorGUI.EndChangeCheck())
        {
            serializedWindowObject.ApplyModifiedProperties();
            EnsureGridObjectDataAndColliderOnPrefabs(prefabArrayProperty, typeToEnsure);
            prefabsInListsWereModifiedThisCycle = true;
        }

        if (currentSelectedTab == 0)
        {
            HexPaletteEditor.DrawButtonsForPalette(prefabArrayProperty, ref selectedTilePaletteIndex);
        }
        else
        {
            HexPaletteEditor.DrawButtonsForPalette(prefabArrayProperty, ref selectedDecorationPaletteIndex);
        }

        GameObject selectedPrefab = GetCurrentlySelectedPrefab();
        string selectionText = selectedPrefab != null ? $"To Place: {selectedPrefab.name}" : "No prefab selected.";
        EditorGUILayout.LabelField(selectionText, EditorStyles.centeredGreyMiniLabel);
        EditorGUILayout.Space();
    }

    private GameObject GetCurrentlySelectedPrefab()
    {
        GameObject[] activeArray = (currentSelectedTab == 0) ? tilePrefabsArray : decorationPrefabsArray;
        int currentSelectedIndex = (currentSelectedTab == 0) ? selectedTilePaletteIndex : selectedDecorationPaletteIndex;

        if (currentSelectedIndex >= 0 && currentSelectedIndex < activeArray.Length)
        {
            return activeArray[currentSelectedIndex];
        }

        return null;
    }

    private void EnsureGridObjectDataAndColliderOnPrefabs(SerializedProperty prefabArrayProperty, GridObjectType targetType)
    {
        if (!prefabArrayProperty.isArray)
        {
            return;
        }

        for (int i = 0; i < prefabArrayProperty.arraySize; i++)
        {
            SerializedProperty elementProperty = prefabArrayProperty.GetArrayElementAtIndex(i);
            GameObject prefabAsset = elementProperty.objectReferenceValue as GameObject;

            if (prefabAsset != null && AssetDatabase.Contains(prefabAsset))
            {
                ProcessPrefabAsset(prefabAsset, targetType);
            }
        }
    }

    private void ProcessPrefabAsset(GameObject prefabAsset, GridObjectType targetType)
    {
        bool wasModified = false;

        GridObjectData dataComponent;
        if (!prefabAsset.TryGetComponent<GridObjectData>(out dataComponent))
        {
            dataComponent = Undo.AddComponent<GridObjectData>(prefabAsset);
            dataComponent.ObjectType = targetType;
            wasModified = true;
        }
        else if (dataComponent.ObjectType != targetType)
        {
            Undo.RecordObject(dataComponent, "Change GridObjectData Type");
            dataComponent.ObjectType = targetType;
            wasModified = true;
        }

        if (prefabAsset.GetComponent<Collider>() == null)
        {
            AddAppropriateCollider(prefabAsset);
            wasModified = true;
        }

        if (wasModified)
        {
            EditorUtility.SetDirty(prefabAsset);
        }
    }

    private void AddAppropriateCollider(GameObject prefabAsset)
    {
        MeshFilter meshFilter = prefabAsset.GetComponent<MeshFilter>();

        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            Undo.AddComponent<MeshCollider>(prefabAsset);
            Debug.Log($"Added MeshCollider to prefab '{prefabAsset.name}'.");
        }
        else
        {
            Undo.AddComponent<BoxCollider>(prefabAsset);
            Debug.LogWarning($"Prefab '{prefabAsset.name}' has no MeshFilter or mesh; added BoxCollider as fallback.");
        }
    }

    private void DrawPlacementSettings()
    {
        uiSelectedPlacementLayer = Mathf.Max(0, EditorGUILayout.IntField("Placement Base Layer", uiSelectedPlacementLayer));

        SerializedProperty parentProperty = serializedWindowObject.FindProperty(nameof(placementParentContext));
        EditorGUILayout.PropertyField(parentProperty, new GUIContent("Parent New Objects To"));

        if (currentSelectedTab == 0)
        {
            selectedTileRotationIndex = EditorGUILayout.Popup("Default Tile Rotation", selectedTileRotationIndex, tileRotationLabelOptions);
        }
        else
        {
            currentDecorationPlacementOffsetY = EditorGUILayout.Slider("Decoration Y Offset", currentDecorationPlacementOffsetY, -2.5f, 2.5f);
            currentDecorationPlacementRotation = EditorGUILayout.Slider("Default Decor Rotation", currentDecorationPlacementRotation, 0f, 359f);
        }
    }

    private void DrawPlacementModeToggle()
    {
        EditorGUILayout.Space();
        isPlacementModeActive = GUILayout.Toggle(isPlacementModeActive, "Enable Placement Mode", "Button");
        EditorGUILayout.Space();
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (gridManagerInstance == null)
        {
            return;
        }

        Event guiEvent = Event.current;
        GameObject prefabToPlace = GetCurrentlySelectedPrefab();

        float placementRotation = CalculatePlacementRotation(prefabToPlace);
        float decorationOffsetY = (currentSelectedTab == 1 && prefabToPlace != null) ? currentDecorationPlacementOffsetY : 0f;
        Transform parentTransform = placementParentContext != null ? placementParentContext.transform : null;

        HexTilePlacement.HandleSceneGUI(
            guiEvent,
            gridManagerInstance,
            prefabToPlace,
            isPlacementModeActive,
            uiSelectedPlacementLayer,
            decorationOffsetY,
            placementRotation,
            parentTransform
        );
    }

    private float CalculatePlacementRotation(GameObject prefabToPlace)
    {
        if (currentSelectedTab == 0 && prefabToPlace != null)
        {
            return tileRotationAngleOptions[selectedTileRotationIndex];
        }
        else if (currentSelectedTab == 1 && prefabToPlace != null)
        {
            return currentDecorationPlacementRotation;
        }

        return 0f;
    }
}