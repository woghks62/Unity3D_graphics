using UnityEngine;

public class TorchSwitch : MonoBehaviour
{
    private Light _light;

    private void Awake()
    {
        CacheLight();
    }

    private void Start()
    {
        TurnOff();
    }

    private void CacheLight()
    {
        _light = GetComponent<Light>();
    }

    private void TurnOff()
    {
        // 여기에 이 오브젝트의 Light 컴포넌트를 끄는 줄을 씁니다.
        _light.enabled = false;
    }
}