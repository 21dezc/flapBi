using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject _cloud;

    [SerializeField]
    private float _yoffsetMin = 1f, _yoffsetMax = 3f;

    [SerializeField]
    private BiBi _player;

    private float _spawnFrequency = 5f;

    private float _timeTillNextSpawn = 0f;


    // Update is called once per frame
    void Update()
    {
        if (_timeTillNextSpawn <= 0f && _player.IsAlive)
        {
            Vector3 newPosition = new Vector3(transform.position.x, Random.Range(_yoffsetMin, _yoffsetMax));
            Instantiate(_cloud, newPosition, transform.rotation);
            _timeTillNextSpawn = _spawnFrequency; ;
        }
        else
        {
            _timeTillNextSpawn -= Time.deltaTime;
        }
    }
}
