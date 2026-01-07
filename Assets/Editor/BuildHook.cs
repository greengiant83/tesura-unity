using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

public class BuildHook : MonoBehaviour
{
    [PostProcessBuild]
    public static void PostExport(BuildTarget buildTarget, string exportPath)
    {
        Debug.Log("Build Hook sees a build just happened: " + exportPath);
        CopyWebServerToBuild(exportPath);
    }

    [MenuItem("Tesura/Test Build Script")]
    public static void TestBuildScript()
    {
        Debug.Log("Testing build script...");
        CopyWebServerToBuild("D:/Unity/TesuraUnity/Builds/TesuraUnity/TesuraUnity.exe");
    }

    private static void CopyWebServerToBuild(string exportPath)
    {
        Debug.Log("Copying Web Server to Build");

        // Application.dataPath: 
        // ../TesuraUnity/Assets (If running in editor)
        // ../TesuraUnity/Builds/TesuraUnity/TesuraUnity_Data (Runtime)

        // exportPath:
        // ../TesuraUnity/Builds/TesuraUnity/TesuraUnity.exe
        string sourcePath = Application.dataPath + "/../PoseStreamerWebServer";
        string destinationFolderPath = Path.GetDirectoryName(exportPath) + "/PoseStreamerWebServer";

        if(Directory.Exists(destinationFolderPath)) Directory.Delete(destinationFolderPath, true);
        CopyDirectory(sourcePath, destinationFolderPath);

        Debug.Log("Copying Web Server To Build complete");
    }

    private static void CopyDirectory(string source, string dest)
    {
        Directory.CreateDirectory(dest);
        foreach (var file in Directory.GetFiles(source))
        {
            string fileName = Path.GetFileName(file);
            File.Copy(file, Path.Combine(dest, fileName), true);
        }
        foreach (var dir in Directory.GetDirectories(source))
        {
            string dirName = Path.GetFileName(dir);
            CopyDirectory(dir, Path.Combine(dest, dirName));
        }
    }
}
