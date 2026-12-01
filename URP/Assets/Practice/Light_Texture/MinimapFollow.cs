using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _height = 20f;

    private void LateUpdate()
    {
        FollowTarget();
    }

    private void FollowTarget()
    {
        Vector3 targetPosition = _target.position;
        // 여기에 이 카메라의 위치를 대상의 X·Z, 높이 _height로 바꾸는 줄을 씁니다.
        transform.position = new Vector3(
            targetPosition.x,
            _height,
            targetPosition.z);
    }
}