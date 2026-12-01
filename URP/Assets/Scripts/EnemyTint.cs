using UnityEngine;

public class EnemyTint : MonoBehaviour
{
    [SerializeField] private Color _tint = Color.red;

    private Renderer _renderer;

    private void Awake()
    {
        CacheRenderer();
    }

    private void Start()
    {
        ApplyTint();
    }

    private void CacheRenderer()
    {
        _renderer = GetComponent<Renderer>();
    }

    private void ApplyTint()
    {
        // 여기에 이 적의 머티리얼 사본 색을 _tint로 바꾸는 줄을 씁니다.
        _renderer.material.color = _tint;
    }
}