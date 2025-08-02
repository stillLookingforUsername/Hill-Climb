using UnityEngine;
using TMPro;

public class DisplayDistanceText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _distanceText;
    [SerializeField] private Transform _player;

    private Vector2 _startPos;

    private void Start()
    {
        _startPos = _player.position;
    }

    private void Update()
    {
        Vector2 distance = (Vector2)_player.position - _startPos;
        distance.y = 0f;

        if(distance.x < 0f)
        {
            distance.x = 0f;
        }
        _distanceText.text = distance.x.ToString("F0") + "m";
    }
}
