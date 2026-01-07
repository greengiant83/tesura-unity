///////////////////////////
// Mobile App

import {
  PoseLandmarker,
  FilesetResolver,
  DrawingUtils
} from "https://cdn.skypack.dev/@mediapipe/tasks-vision@0.10.0";

import ReconnectingWebSocket from "./ReconnectingWebSocket/reconnecting-websocket.js";

const socketServerUrl = "wss://" + window.location.hostname;
const socket = new ReconnectingWebSocket(socketServerUrl, [], 
{
  maxReconnectionDelay: 3000,
  maxEnqueuedMessages: 1
});

const videoHeight = "360px";
const videoWidth = "480px";

const video = document.getElementById("webcam");
const canvasElement = document.getElementById("output_canvas");
const canvasCtx = canvasElement.getContext("2d");
const drawingUtils = new DrawingUtils(canvasCtx);

let poseLandmarker = undefined;
let lastVideoTime = -1;

const createPoseLandmarker = async () => {
  const vision = await FilesetResolver.forVisionTasks("mediapipe"); //Refers to the folder /mediapipe
  // const vision = await FilesetResolver.forVisionTasks("https://cdn.jsdelivr.net/npm/@mediapipe/tasks-vision@latest/wasm");
  poseLandmarker = await PoseLandmarker.createFromOptions(vision, 
  {
    baseOptions: 
    {
      modelAssetPath: "mediapipe/pose_landmarker_full.task",
      delegate: "GPU"
    },
    runningMode: "VIDEO",
    numPoses: 1,
    minPoseDetectionConfidence: 0.5,
    minPosePresenceConfidence: 0.5,
    minTrackingConfidence: 0.5,


  });
};
await createPoseLandmarker();

// Activate the webcam stream.
navigator.mediaDevices.getUserMedia({ video: true }).then((stream) => 
{
  video.srcObject = stream;
  video.addEventListener("loadeddata", predictWebcam);
});

async function predictWebcam() 
{
  canvasElement.style.width = videoWidth;
  canvasElement.style.height = videoHeight;
  video.style.width = videoWidth;
  video.style.height = videoHeight;

  if (lastVideoTime !== video.currentTime) 
  {
    lastVideoTime = video.currentTime;
    poseLandmarker.detectForVideo(video, performance.now(), (result) => 
    {
      canvasCtx.save();
      canvasCtx.clearRect(0, 0, canvasElement.width, canvasElement.height);

      if(result.worldLandmarks.length > 0 && socket && socket.readyState == WebSocket.OPEN)
      {
        const json = JSON.stringify(result.worldLandmarks[0])
        socket.send(json);
      }

      for (const landmark of result.landmarks) 
      {
        drawingUtils.drawLandmarks(landmark, 
        {
          radius: (data) => DrawingUtils.lerp(data.from.z, -0.15, 0.1, 5, 1)
        });
        drawingUtils.drawConnectors(landmark, PoseLandmarker.POSE_CONNECTIONS);
      }
      canvasCtx.restore();
    });
  }

  window.requestAnimationFrame(predictWebcam);
}