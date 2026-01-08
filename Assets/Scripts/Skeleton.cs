using UnityEngine;

public class Skeleton : MonoBehaviour
{
    #region -- Joint IDs --
    private const int Nose = 0;
    private const int LeftEyeInner = 1;
    private const int LeftEye = 2;
    private const int LeftEyeOuter = 3;
    private const int RightEyeInner = 4;
    private const int RightEye = 5;
    private const int RightEyeOuter = 6;
    private const int LeftEar = 7;
    private const int RightEar = 8;
    private const int MouthLeft = 9;
    private const int MouthRight = 10;
    private const int LeftShoulder = 11;
    private const int RightShoulder = 12;
    private const int LeftElbow = 13;
    private const int RightElbow = 14;
    private const int LeftWrist = 15;
    private const int RightWrist = 16;
    private const int LeftPinky = 17;
    private const int RightPinky = 18;
    private const int LeftIndex = 19;
    private const int RightIndex = 20;
    private const int LeftThumb = 21;
    private const int RightThumb = 22;
    private const int LeftHip = 23;
    private const int RightHip = 24;
    private const int LeftKnee = 25;
    private const int RightKnee = 26;
    private const int LeftAnkle = 27;
    private const int RightAnkle = 28;
    private const int LeftHeel = 29;
    private const int RightHeel = 30;
    private const int LeftFootIndex = 31;
    private const int RightFootIndex = 32;
    #endregion

    [SerializeField] private Transform _head;
    [SerializeField] private Transform _rightHand;
    [SerializeField] private Transform _leftHand;
    [SerializeField] private float _minAlpha = 0.05f;
    [SerializeField] private float _maxAlpha = 0.5f;

    private Vector3[] _landmarks = new Vector3[33];
    private Color _color = Color.red;
    private bool _hasData;

    public void UpdateLandmarks(Vector3[] newLandmarks)
    {
        for (int i = 0; i < newLandmarks.Length; i++)
        {
            newLandmarks[i].y *= -1;
            if (_hasData)
                _landmarks[i] = AdaptiveLPF(newLandmarks[i], _landmarks[i]);
            else
                _landmarks[i] = newLandmarks[i];
        }

        _hasData = true;

        UpdateTransforms();
    }

    private void UpdateTransforms()
    {
        if (_landmarks == null || _landmarks.Length < 33) return;

        _head.position = _landmarks[Nose];
        _rightHand.position = _landmarks[RightWrist];
        _leftHand.position = _landmarks[LeftWrist];
    }

    private void Update()
    {
        DrawSkeleton();
    }

    private Vector3 AdaptiveLPF(Vector3 newValue, Vector3 prevValue)
    {
        return Vector3.Lerp(prevValue, newValue, _minAlpha * Time.deltaTime);

        float speed = (newValue - prevValue).magnitude;
        float alpha = Mathf.Lerp(_minAlpha, _maxAlpha, Mathf.Clamp01(speed));

        return Vector3.Lerp(prevValue, newValue, alpha);
    }

    #region -- Debug Drawing --
    private void DrawSkeleton()
    {
        if (_landmarks == null || _landmarks.Length < 33) return;
        _head.position = _landmarks[Nose];

        //Torso
        DrawLine(_landmarks[12], _landmarks[11]);
        DrawLine(_landmarks[11], _landmarks[23]);
        DrawLine(_landmarks[23], _landmarks[24]);
        DrawLine(_landmarks[24], _landmarks[12]);

        //Left Arm
        DrawLine(_landmarks[11], _landmarks[13]);
        DrawLine(_landmarks[13], _landmarks[15]);
        DrawLine(_landmarks[15], _landmarks[21]);
        DrawLine(_landmarks[15], _landmarks[19]);
        DrawLine(_landmarks[15], _landmarks[17]);
        DrawLine(_landmarks[19], _landmarks[17]);

        //Right Arm
        DrawLine(_landmarks[12], _landmarks[14]);
        DrawLine(_landmarks[14], _landmarks[16]);
        DrawLine(_landmarks[16], _landmarks[22]);
        DrawLine(_landmarks[16], _landmarks[20]);
        DrawLine(_landmarks[16], _landmarks[18]);
        DrawLine(_landmarks[18], _landmarks[20]);

        //Face
        DrawLine(_landmarks[10], _landmarks[9]);
        DrawLine(_landmarks[6], _landmarks[5]);
        DrawLine(_landmarks[5], _landmarks[4]);
        DrawLine(_landmarks[1], _landmarks[2]);
        DrawLine(_landmarks[2], _landmarks[3]);
        DrawLine(_landmarks[5], _landmarks[0]);
        DrawLine(_landmarks[2], _landmarks[0]);
        DrawLine(_landmarks[5], _landmarks[8]);
        DrawLine(_landmarks[2], _landmarks[7]);

        ////Left Leg
        //DrawLine(_landmarks[23], _landmarks[25]);
        //DrawLine(_landmarks[25], _landmarks[27]);
        //DrawLine(_landmarks[27], _landmarks[29]);
        //DrawLine(_landmarks[27], _landmarks[31]);
        //DrawLine(_landmarks[29], _landmarks[31]);

        ////Right Leg
        //DrawLine(_landmarks[24], _landmarks[26]);
        //DrawLine(_landmarks[26], _landmarks[28]);
        //DrawLine(_landmarks[28], _landmarks[32]);
        //DrawLine(_landmarks[28], _landmarks[30]);
        //DrawLine(_landmarks[32], _landmarks[30]);
    }

    private void DrawLine(Vector3 a, Vector3 b)
    {
        Debug.DrawLine(transform.TransformPoint(a), transform.TransformPoint(b), _color);
    }
    #endregion
}
