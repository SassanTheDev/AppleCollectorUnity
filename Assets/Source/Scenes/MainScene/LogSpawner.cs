using TMPro;
using UnityEngine;

public class LogSpawner : MonoBehaviour
{
    public GameObject log_prefab;
    public TextMeshProUGUI score_ui;
    public Score score;
    public float spawn_interval_time = 1.0f;

    private void Start()
    {
        InvokeRepeating(nameof(spawnLog), 0f, spawn_interval_time);
    }

    private void spawnLog()
    {
        Vector3 spawnPosition = new Vector3(0, 0, 0);
        Quaternion spawnRotation = Quaternion.identity;

        GameObject reference_log = Instantiate(log_prefab, spawnPosition, spawnRotation);
        reference_log.GetComponent<Log>().score = score;
        reference_log.GetComponent<Log>().score_ui = score_ui;

    }
}
