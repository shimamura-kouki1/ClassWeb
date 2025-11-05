using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Class1105 _class1105;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            var enemy = _class1105.EnemyGet();

            enemy.transform.position = new Vector3(Random.Range(5, -5), Random.Range(5, -5), Random.Range(5, -5));
        }
    }
}
