using Meta.WitAi;
using UnityEngine;
using UnityEngine.Android;
using Vuplex.WebView;
/// <summary>
/// WebViewController is responsible for managing the web view.
/// It handles the initialization of the web view, loading URLs, and managing permissions.
/// </summary>
public class WebViewController : MonoBehaviour
{

    public WebViewPrefab webViewPrefab;


    void Awake()
    {
        //await webViewPrefab.WaitUntilInitialized(); Needs Async
        Web.SetIgnoreCertificateErrors(true);
        //webViewPrefab.WebView.SetDefaultBackgroundEnabled(false);
        

        Debug.Log("Jaydii: Hello from the WebView Control Script awake()");
        webViewPrefab.WebView.LoadUrl("https://192.168.178.116:5000");
    }

    void Start()
    {


        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Debug.Log("Jaydii: Mic Permission was NOT set.");
            // Request the microphone permission from the user.
            Permission.RequestUserPermission(Permission.Microphone);
        } else
        {
            Debug.Log("Jaydii: Mic Permission was  set. Requesting anyway ...");
            // Request the microphone permission from the user.
            Permission.RequestUserPermission(Permission.Microphone);
        } 

    }

    public void ShowWebview()
    {
        
        webViewPrefab.Visible = true;

    }  

    public void HideWebview() { webViewPrefab.Visible = false; }
   
}