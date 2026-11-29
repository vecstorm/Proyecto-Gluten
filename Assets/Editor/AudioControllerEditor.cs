
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(AudioController))]
public class AudioControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        AudioController audioController = (AudioController)target;

        EditorGUILayout.Space(15);
        EditorGUILayout.LabelField("Music Testing", EditorStyles.boldLabel);

        GUI.enabled = Application.isPlaying;

        if (GUILayout.Button("Canción Level 0"))
        {
            audioController.PlayMusicLevel0();
        }

        if (GUILayout.Button("Music State 0 - Primera sección"))
        {
            audioController.SetLevel0MusicState(0);
        }

        if (GUILayout.Button("Music State 1 - Segunda sección"))
        {
            audioController.SetLevel0MusicState(1);
        }

        if (GUILayout.Button("Music State 2 - Tercera sección"))
        {
            audioController.SetLevel0MusicState(2);
        }

        if (GUILayout.Button("Canción Level 1"))
        {
            audioController.PlayMusicLevel1();
        }

        if (GUILayout.Button("Music State 0 - Primera sección"))
        {
            audioController.SetLevel1MusicState(0);
        }

        if (GUILayout.Button("Music State 1 - Segunda sección"))
        {
            audioController.SetLevel1MusicState(1);
        }

        if (GUILayout.Button("Music State 2 - Tercera sección"))
        {
            audioController.SetLevel1MusicState(2);
        }

        if (GUILayout.Button("Canción Level 2"))
        {
            audioController.PlayMusicLevel2();
        }

        if (GUILayout.Button("Music State 0 - Primera sección"))
        {
            audioController.SetLevel2MusicState(0);
        }

        if (GUILayout.Button("Music State 1 - Segunda sección"))
        {
            audioController.SetLevel2MusicState(1);
        }

        GUI.enabled = true;

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox(
                "Entra en Play Mode para probar los cambios musicales.",
                MessageType.Info
            );
        }
    }
}
