using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

public class BuildFinishedNotification
{
    [PostProcessBuild]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        EditorApplication.Beep();  // Plays a beep sound in the editor
        Debug.Log("Build completed for " + target + " at " + pathToBuiltProject);
    }
}
