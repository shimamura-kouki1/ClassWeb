using System.Collections.Generic;
using UnityEngine;

public class Class1105 : MonoBehaviour
{
    [SerializeField] private GameObject m_gameObject;
    [SerializeField] private int _poolsize = 50;
    private readonly Queue<GameObject> _Pool = new Queue<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        InitializePool();
        
    }
    private void Start()
    {
        Application.targetFrameRate = 60;
    }
    private void InitializePool()//必要う人数分格納
    {
        for(int i= 0;i<_poolsize;i++)
        {
            var newEnemy = CreateNewEnemy();
            _Pool.Enqueue(newEnemy);
        }
    }

    private GameObject CreateNewEnemy()//エネミーを格納
    {

        var newEnemy = Instantiate(m_gameObject);        // Instantiateで敵を生成。

        newEnemy.SetActive(false);   // 作った敵は非表示にして、プールされている状態にする。
        return newEnemy;
    }

    public GameObject EnemyGet()//エネミーを生成
    {
        GameObject enemyGet;
        if (_Pool.Count >0)
        {
            enemyGet = _Pool.Dequeue();
        }
        else
        {
            enemyGet= Instantiate(m_gameObject);
        }

        enemyGet.SetActive(true);

        var enemyComponent = enemyGet.GetComponent<Enemy>();
        enemyComponent._class1105 =this;

        return enemyGet;
    }

    public void ReturEnemy(GameObject enmey)//エネミーを返却
    {
        enmey.SetActive(false);
        _Pool.Enqueue(enmey);
    }
}
