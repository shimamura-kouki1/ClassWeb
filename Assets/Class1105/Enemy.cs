using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Class1105 _class1105 { get; set; }

    private int _limtTime = 6;
    private float _time = 0f;

    private void Start()
    {
        _time = 0f;
    }
    void Update()
    {
        _time += Time.deltaTime;
        //transform.position += speed * transform.forward * Time.deltaTime;
        if (_time >=_limtTime)
        {
            _time = 0f;
            _class1105.ReturEnemy(gameObject);
        }
    }
}
