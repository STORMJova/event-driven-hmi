using UnityEngine;
using UnityEditor;
using System.IO;

public class FeatureGenerator : EditorWindow
{
    private string _featureName = string.Empty;

    [MenuItem("Tools/Infotainment Feature Generator")]
    private static void ShowWindow()
    {
        var window = GetWindow<FeatureGenerator>();
        window.titleContent = new GUIContent("Feature Gen");
        window.minSize = new Vector2(350f, 150f);
        window.Show();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10f);
        EditorGUILayout.LabelField("Generatore Architettura Feature (Lezione 5)", EditorStyles.boldLabel);
        
        _featureName = EditorGUILayout.TextField("Nome Feature (es. Menu): ", _featureName);

        bool isValid = !string.IsNullOrEmpty(_featureName) && !_featureName.Contains(" ");
        bool enterPressed = Event.current.isKey && Event.current.keyCode == KeyCode.Return && Event.current.type == EventType.KeyDown;

        EditorGUILayout.Space(10f);

        EditorGUI.BeginDisabledGroup(!isValid);
        bool buttonPressed = GUILayout.Button("Genera File Feature", GUILayout.Height(30f));
        EditorGUI.EndDisabledGroup();

        if (isValid && (buttonPressed || enterPressed))
        {
            if (enterPressed) Event.current.Use();
            GenerateFeatureFiles();
        }

        if (!isValid)
        {
            EditorGUILayout.HelpBox("Inserisci un nome valido per la Feature senza spazi (es. MediaPlayer).", MessageType.Info);
        }
    }

    private void GenerateFeatureFiles()
    {
        string folderPath = Path.Combine(Application.dataPath, "Scripts", "Features", _featureName);
        Directory.CreateDirectory(folderPath);

        string dataContent = $"public static class {_featureName}Data \n{{\n    // Costanti, path e configurazioni\n}}";
        File.WriteAllText(Path.Combine(folderPath, $"{_featureName}Data.cs"), dataContent);

        string eventsContent = $"public class {_featureName}StartedEvent \n{{\n    // Dati immutabili per l'evento\n}}";
        File.WriteAllText(Path.Combine(folderPath, $"{_featureName}Events.cs"), eventsContent);

        string publicInterfaceContent = $"using System.Threading.Tasks;\n\npublic interface I{_featureName}Feature : IFeature \n{{\n    Task Instantiate{_featureName}Feature();\n}}";
        File.WriteAllText(Path.Combine(folderPath, $"I{_featureName}Feature.cs"), publicInterfaceContent);

        string internalInterfaceContent = $"public interface I{_featureName}FeatureInternal : IFeatureInternal \n{{\n    Client GetClient();\n}}";
        File.WriteAllText(Path.Combine(folderPath, $"I{_featureName}FeatureInternal.cs"), internalInterfaceContent);

        string featureContent = $@"using System.Threading.Tasks;

public class {_featureName}Feature : BaseFeature, I{_featureName}Feature, I{_featureName}FeatureInternal
{{
    public {_featureName}Feature(Client client) : base(client) {{ }}

    public async Task Instantiate{_featureName}Feature()
    {{
        // Logica di caricamento asset andrà qui
    }}

    public Client GetClient() => _client;
}}";
        File.WriteAllText(Path.Combine(folderPath, $"{_featureName}Feature.cs"), featureContent);

        string behaviourContent = $@"using UnityEngine;

public class {_featureName}Behaviour : BaseMonoBehaviour<I{_featureName}FeatureInternal>
{{
    protected override void ManagedAwake()
    {{
        // Inizializzazione UI andrà qui
    }}
}}";
        File.WriteAllText(Path.Combine(folderPath, $"{_featureName}Behaviour.cs"), behaviourContent);

        AssetDatabase.Refresh();
        
        Debug.Log($"<color=green>✓ Feature '{_featureName}' generata con successo rispettando il pattern MVC!</color>");
        Close();
    }
}