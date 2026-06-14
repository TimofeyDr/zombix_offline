using UnityEngine;

public class SpriteSorter : MonoBehaviour
{
    [SerializeField] private float _offset = 0f;
    [SerializeField] private bool _objectIsStatic;
    [SerializeField] private Renderer _rendererSprite;

    private static float _multiplier = 10f;

    private void Start()
    {
        if(_rendererSprite == null) 
            _rendererSprite = GetComponent<Renderer>();

        if (_objectIsStatic)
        {
            sort();
            enabled = false;
        }
        
    }
    private void LateUpdate()
    {
        if (!_objectIsStatic) 
            sort();
    }

    private void sort()
    {
        if (_rendererSprite == null) return;
        _rendererSprite.sortingOrder = (int)(-transform.position.y * _multiplier + _offset);
    }
}
