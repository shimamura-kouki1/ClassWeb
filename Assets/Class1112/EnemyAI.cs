using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    //プレイヤーの距離を図る。その距離で追跡可能か図る
    //プレイヤーの方向が必要。回転する
    //前方に進む

    [SerializeField] private Transform _player;

    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _trackingRange;

    private Transform _tr;

    void Start()
    {
        _tr = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        float Distance = Vector3.Distance(_tr.position, _player.position);

        if(Distance <= _trackingRange)
        {
            Vector3 direction = (_player.position - transform.position).normalized;
        }
    }
}
