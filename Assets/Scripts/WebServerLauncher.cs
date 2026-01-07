using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class IgnoreSSLCertifcate : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }
}

public class WebServerLauncher : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(CheckIfAlreadyRunning());
    }

    IEnumerator CheckIfAlreadyRunning()
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get("https://localhost:8080"))
        {
            webRequest.certificateHandler = new IgnoreSSLCertifcate(); //We are using a self signed cert so we dont care if the cert fails normal validity check

            yield return webRequest.SendWebRequest();

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    LaunchWebServer();
                    break;
                case UnityWebRequest.Result.Success:
                    Debug.Log("Web Server already running");
                    break;
            }
        }

        Destroy(gameObject);
    }

    private void LaunchWebServer()
    {
        Debug.Log("Launching web server...");

        var startInfo = new System.Diagnostics.ProcessStartInfo("http-server", "-S -C cert.pem -0")
        {
            WorkingDirectory = GetWebServerPath()
        };

        System.Diagnostics.Process.Start(startInfo);
        
        Debug.Log("Launched Web Server");
    }

    private string GetWebServerPath()
    {
        // Application.dataPath:
        // TesuraUnity/Assets (In Editor)
        // TesuraUnity/Builds/TesuraUnity/TesuraUnity_Data (Runtime)
        return Application.dataPath + "/../PoseStreamerWebServer";
    }
}
