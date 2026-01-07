using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.InputSystem;
using WebSocketSharp;
using WebSocketSharp.Server;

public struct UpdateLandmarkData
{
    public SocketHandler Handler;
    public Vector3[] Landmarks;
}

public class AppSocketServer : MonoBehaviour
{
    [SerializeField] private GameObject _skeletonPrefab;

    private WebSocketServer _server;
    private ConcurrentQueue<SocketHandler> _newSockets = new ConcurrentQueue<SocketHandler>();
    private ConcurrentQueue<UpdateLandmarkData> _landmarkUpdates = new ConcurrentQueue<UpdateLandmarkData>();
    private ConcurrentQueue<Skeleton> _deadSkeletons = new ConcurrentQueue<Skeleton>();

    private void Start()
    {
        _server = new WebSocketServer(443, true);
        //_server.SslConfiguration.ServerCertificate = new X509Certificate2(@"D:\google-drive\Freelance\Tesura\PoseStreamer\cert.pfx", "tesura");

        var textAsset = Resources.Load<TextAsset>("cert_pfx");
        _server.SslConfiguration.ServerCertificate  = new X509Certificate2(textAsset.bytes, "tesura");

        _server.AddWebSocketService<SocketHandler>("/", InitializeSocketHandler);
        _server.Start();
    }

    private void OnDestroy()
    {
        _server.Stop();
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("Sending message");
            SocketHandler.Instances[0].SendMessage("Hello from the server: " + Time.time);
        }

        while(_newSockets.TryDequeue(out SocketHandler newSocket))
        {
            newSocket.Skeleton = Instantiate<GameObject>(_skeletonPrefab).GetComponent<Skeleton>();
        }

        while (_landmarkUpdates.TryDequeue(out UpdateLandmarkData data))
        {
            data.Handler.Skeleton.UpdateLandmarks(data.Landmarks);
        }

        while (_deadSkeletons.TryDequeue(out Skeleton skeleton))
        {
            Destroy(skeleton.gameObject);
        }
    }

    private void InitializeSocketHandler(SocketHandler handler)
    {
        handler.UpdateLandmarkDataQueue = _landmarkUpdates;
        handler.DeadSkeletonsQueue = _deadSkeletons;
        _newSockets.Enqueue(handler);
    }
}

public class SocketHandler : WebSocketBehavior
{
    public static List<SocketHandler> Instances {  get; private set; } = new List<SocketHandler>();

    public Skeleton Skeleton;
    public ConcurrentQueue<UpdateLandmarkData> UpdateLandmarkDataQueue;
    public ConcurrentQueue<Skeleton> DeadSkeletonsQueue;

    protected override void OnOpen()
    {
        base.OnOpen();

        Debug.Log("New Connection");
        Instances.Add(this);
    }

    protected override void OnClose(CloseEventArgs e)
    {
        base.OnClose(e);

        Debug.Log("Connection closed");
        Instances.Remove(this);

        DeadSkeletonsQueue.Enqueue(Skeleton);
    }

    protected override void OnMessage(MessageEventArgs e)
    {
        base.OnMessage(e);
        var landmarks = Newtonsoft.Json.JsonConvert.DeserializeObject<Vector3[]>(e.Data);

        UpdateLandmarkDataQueue.Enqueue(new UpdateLandmarkData() {  Handler = this, Landmarks = landmarks });
    }

    public void SendMessage(string message)
    {
        Send(message);
    }
}