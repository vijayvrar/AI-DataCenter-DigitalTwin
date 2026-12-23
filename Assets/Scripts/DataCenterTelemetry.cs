using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class DataCenterTelemetry : MonoBehaviour
{
    [Header("Dashboard UI")]
    public TMP_Text temperatureText;
    public TMP_Text cpuUsageText;
    public TMP_Text memoryUsageText;
    public TMP_Text powerUsageText;
    public TMP_Text alertStatusText;

    [Header("n8n Webhook")]
    [SerializeField] private string n8nWebhookUrl = "";

    [Serializable]
    private class TelemetryPayload
    {
        public float temperature;
        public int cpu;
        public int memory;
        public int power;
        public string alert;
    }

    void Start()
    {
        InvokeRepeating(nameof(UpdateTelemetry), 1f, 10f);
    }

    void UpdateTelemetry()
    {
        float temperature = UnityEngine.Random.Range(22f, 36f);
        int cpu = UnityEngine.Random.Range(20, 90);
        int memory = UnityEngine.Random.Range(40, 85);
        int power = UnityEngine.Random.Range(350, 600);

        string alert;

        if (temperature >= 35f)
        {
            alert = "CRITICAL";
            alertStatusText.text = "ALERT: CRITICAL";
            alertStatusText.color = Color.red;
        }
        else if (temperature >= 30f)
        {
            alert = "WARNING";
            alertStatusText.text = "ALERT: WARNING";
            alertStatusText.color = new Color(1f, 0.55f, 0f);
        }
        else
        {
            alert = "NORMAL";
            alertStatusText.text = "ALERT: NORMAL";
            alertStatusText.color = Color.cyan;
        }

        temperatureText.text = $"TEMPERATURE: {temperature:F1} °C";
        cpuUsageText.text = $"CPU USAGE: {cpu}%";
        memoryUsageText.text = $"MEMORY USAGE: {memory}%";
        powerUsageText.text = $"POWER USAGE: {power} W";

        if (!string.IsNullOrWhiteSpace(n8nWebhookUrl))
        {
            TelemetryPayload payload = new TelemetryPayload
            {
                temperature = temperature,
                cpu = cpu,
                memory = memory,
                power = power,
                alert = alert
            };

            StartCoroutine(SendTelemetryToN8n(payload));
        }
    }

    private IEnumerator SendTelemetryToN8n(TelemetryPayload payload)
    {
        string json = JsonUtility.ToJson(payload);

        using (UnityWebRequest request = UnityWebRequest.Post(n8nWebhookUrl, json, "application/json"))
        {
            request.timeout = 10;
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Telemetry sent to n8n: " + json);

                if (!string.IsNullOrEmpty(request.downloadHandler.text))
                {
                    Debug.Log("n8n response: " + request.downloadHandler.text);
                }
            }
            else
            {
                Debug.LogError("n8n webhook error: " + request.error);
            }
        }
    }
}
