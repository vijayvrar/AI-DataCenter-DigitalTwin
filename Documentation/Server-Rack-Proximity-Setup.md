# Server Rack Proximity and Monitoring Panel

This guide records the Unity 6.3 LTS setup tested in the DataCenter_Main scene.

## 1. Prepare the rack trigger

1. Select the data-center GameObject that contains the server-rack area (in the tested scene this is data_center_2).
2. Add or use a Box Collider on that same GameObject.
3. Enable **Is Trigger**.
4. Use **Edit Collider** to resize and position the trigger so it covers the full intended rack area and the approach space in front of the racks. Do not leave it covering only the centre rack.
5. Keep the rack's physical colliders (for example, its Mesh Collider or child Box Colliders) separate from this trigger so the player still cannot walk through the racks.
6. Confirm the player object has a **CharacterController** component.

> Collider dimensions depend on the imported model's scale and layout. Adjust the trigger visually in the Scene view; do not copy fixed dimensions from another project.

## 2. Add the production proximity script

1. Create or copy Assets/Scripts/ServerRackProximity.cs.
2. Attach it to the same GameObject as the trigger Box Collider.
3. The script checks for a CharacterController entering or leaving the trigger.
4. Assign the UI panel to the script's **Info Panel** field in the Inspector.

~~~csharp
using UnityEngine;

public class ServerRackProximity : MonoBehaviour
{
    [SerializeField] private GameObject infoPanel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null && infoPanel != null)
        {
            infoPanel.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null && infoPanel != null)
        {
            infoPanel.SetActive(false);
        }
    }
}
~~~

## 3. Create and position the monitoring panel

1. Under the scene's UI setup, create a **Canvas** named DataCenterCanvas if one does not already exist.
2. Set Canvas **Render Mode** to **Screen Space - Overlay**.
3. Create **UI > Panel** as a child of the Canvas and name it ServerRackInfoPanel.
4. Configure its Rect Transform:
   - Anchor preset: **Middle Right**
   - Pos X: -220
   - Pos Y: 0
   - Width: 400
   - Height: 350
5. Disable the ServerRackInfoPanel GameObject initially.
6. Select the GameObject containing ServerRackProximity and drag ServerRackInfoPanel from the Hierarchy into the script's **Info Panel** field.

The panel is a screen-space overlay, so it stays fixed on the screen rather than being placed in the 3D world or attached to the player. The Middle Right anchor keeps it to the right side of the Game view.

## 4. Test the trigger and panel

1. Enter Play mode.
2. Walk into the trigger area in front of the racks: the panel should appear.
3. Walk out of the trigger area: the panel should disappear.
4. If the panel does not appear, check that:
   - The Box Collider has **Is Trigger** enabled.
   - The trigger covers the player's path.
   - The script and Box Collider are on the same GameObject.
   - The player entering the trigger has a CharacterController.
   - The **Info Panel** reference is assigned.

## 5. Optional: use the debug script

Use Assets/Scripts/ServerRackProximityDebug.cs temporarily when verifying trigger events. Attach it to the trigger GameObject instead of the production script while debugging. Do not attach both scripts together unless duplicate trigger callbacks and logs are intended.

Expected Console messages when the player enters and exits:

- Trigger entered by: player object name
- SUCCESS: Player entered server rack area.
- Trigger exited by: player object name
- SUCCESS: Player exited server rack area.

After confirming the trigger, remove or disable the debug component and use ServerRackProximity for the monitoring panel.

## 6. Build the simple monitoring dashboard

Under ServerRackInfoPanel, create TextMeshPro UI text objects for the dashboard. The tested hierarchy is:

~~~text
DataCenterCanvas
  ServerRackInfoPanel
    DashboardTitle
    ServerStatusText
    TemperatureText
    CPUUsageText
    MemoryUsageText
    PowerUsageText
  TelemetryController
~~~

Set the text content and arrange the fields vertically:
- DashboardTitle: SERVER RACK 01
- ServerStatusText: STATUS: ONLINE
- TemperatureText: TEMPERATURE: 24 °C
- CPUUsageText: CPU USAGE: 35%
- MemoryUsageText: MEMORY USAGE: 62%
- PowerUsageText: POWER USAGE: 450 W

The metric values above are initial placeholder values. The telemetry script replaces them with simulated readings during Play mode.

## 7. Add simulated telemetry

1. Create a C# script named DataCenterTelemetry in Assets/Scripts.
2. Replace its contents with the following initial telemetry script:

~~~csharp
using UnityEngine;
using TMPro;

public class DataCenterTelemetry : MonoBehaviour
{
    [Header("Dashboard UI")]
    public TMP_Text temperatureText;
    public TMP_Text cpuUsageText;
    public TMP_Text memoryUsageText;
    public TMP_Text powerUsageText;

    void Start()
    {
        InvokeRepeating(nameof(UpdateTelemetry), 1f, 2f);
    }

    void UpdateTelemetry()
    {
        float temperature = Random.Range(22f, 35f);
        int cpu = Random.Range(20, 90);
        int memory = Random.Range(40, 85);
        int power = Random.Range(350, 600);

        temperatureText.text = $"TEMPERATURE: {temperature:F1} °C";
        cpuUsageText.text = $"CPU USAGE: {cpu}%";
        memoryUsageText.text = $"MEMORY USAGE: {memory}%";
        powerUsageText.text = $"POWER USAGE: {power} W";
    }
}
~~~

3. In the Hierarchy, create an empty GameObject under DataCenterCanvas and name it TelemetryController.
4. Attach the DataCenterTelemetry component to TelemetryController.
5. In the Inspector, assign the four matching TextMeshPro objects from ServerRackInfoPanel to the Temperature Text, CPU Usage Text, Memory Usage Text, and Power Usage Text fields.
6. Enter Play mode and walk into the rack trigger area. The dashboard should appear and the four readings should change every two seconds.

> These are simulated demonstration values, not live sensor readings. Section 7.1 extends this script with temperature-based alert states.

## 7.1 Add temperature alert states

This update extends DataCenterTelemetry with an alert text field and three temperature-based states. Keep the temperature random so the dashboard reflects changing simulated readings. The alert state is evaluated each time the telemetry values update.

1. Under ServerRackInfoPanel, create **UI > Text - TextMeshPro**.
2. Rename the new object **AlertStatusText**.
3. Set its initial text to **ALERT: NORMAL**, choose a font size such as 20, and position it below PowerUsageText.
4. Replace the contents of DataCenterTelemetry.cs with this updated script:

~~~csharp
using UnityEngine;
using TMPro;

public class DataCenterTelemetry : MonoBehaviour
{
    [Header("Dashboard UI")]
    public TMP_Text temperatureText;
    public TMP_Text cpuUsageText;
    public TMP_Text memoryUsageText;
    public TMP_Text powerUsageText;
    public TMP_Text alertStatusText;

    void Start()
    {
        InvokeRepeating(nameof(UpdateTelemetry), 1f, 2f);
    }

    void UpdateTelemetry()
    {
        float temperature = Random.Range(22f, 36f);
        int cpu = Random.Range(20, 90);
        int memory = Random.Range(40, 85);
        int power = Random.Range(350, 600);

        temperatureText.text = $"TEMPERATURE: {temperature:F1} °C";
        cpuUsageText.text = $"CPU USAGE: {cpu}%";
        memoryUsageText.text = $"MEMORY USAGE: {memory}%";
        powerUsageText.text = $"POWER USAGE: {power} W";

        if (temperature >= 35f)
        {
            alertStatusText.text = "ALERT: CRITICAL";
            alertStatusText.color = Color.red;
        }
        else if (temperature >= 30f)
        {
            alertStatusText.text = "ALERT: WARNING";
            alertStatusText.color = new Color(1f, 0.55f, 0f);
        }
        else
        {
            alertStatusText.text = "ALERT: NORMAL";
            alertStatusText.color = Color.cyan;
        }
    }
}
~~~

5. Select **TelemetryController** in the Hierarchy. In the DataCenterTelemetry component, drag **AlertStatusText** into the new **Alert Status Text** field.
6. Keep the existing four TextMeshPro references assigned.
7. Save the script and enter Play mode. The readings continue to update every two seconds, and the alert changes according to the generated temperature:
   - **NORMAL:** temperature below 30°C.
   - **WARNING:** temperature from 30°C to below 35°C.
   - **CRITICAL:** temperature of 35°C or higher.

> All readings and alert states are simulated for this prototype. The alert thresholds are demonstration logic, not operational data-center safety limits.


## 7.2 Send telemetry to n8n using a webhook

This update extends the working Section 7.1 script. It keeps the same simulated readings and dashboard alert states, and sends each reading to n8n as a JSON HTTP POST request every ten seconds.

1. Replace the contents of `Assets/Scripts/DataCenterTelemetry.cs` with the complete script below.
2. Save the script and return to Unity. Wait for the script to compile.
3. Select **TelemetryController** in the Hierarchy.
4. In the Inspector, keep all five existing TextMeshPro references assigned.
5. Expand the **n8n Webhook** section and paste the n8n **Production URL** into **N8n Webhook Url**.
6. Save the scene and enter Play mode. The dashboard should continue updating, while Unity sends telemetry to n8n every ten seconds.

~~~csharp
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
~~~

The request body contains the current temperature, CPU, memory, power, and alert state. For example:

~~~json
{
  "temperature": 29.5,
  "cpu": 68,
  "memory": 77,
  "power": 427,
  "alert": "NORMAL"
}
~~~

The example values are illustrative; Unity generates new simulated readings during Play mode.

> Use the **Production URL** from the n8n Webhook node after publishing the workflow. Do not use the Test URL for continuous production requests. Keep the personal webhook URL in the Unity Inspector and out of the public GitHub repository.

## Current implementation notes

- The proximity trigger and panel visibility have been tested in the Unity scene.
- The dashboard is visible when the player enters the rack area.
- Simulated temperature, CPU, memory, and power values update every ten seconds.
- Temperature-based NORMAL, WARNING, and CRITICAL alert states have been added and tested.
- Unity-to-n8n webhook integration is configured and tested.


## 8. Connect Unity telemetry to n8n

This section connects the simulated Unity telemetry to an n8n workflow using an HTTP POST webhook. The tested setup sends a JSON payload every ten seconds. The n8n workflow evaluates the incoming telemetry, prepares an alert response, merges the selected branch output, and returns a response to Unity.

### 8.1 Prepare the n8n workflow

1. Create an n8n workflow and add a **Webhook** node.
2. Set **HTTP Method** to **POST**.
3. Set the webhook **Respond** option to **Using 'Respond to Webhook' Node**.
4. Add the condition and response nodes:
   - An **If** node to check the incoming temperature/alert condition.
   - Additional **If** logic for the next alert level, if required.
   - **Edit Fields** nodes to prepare the alert fields such as `alertLevel` and `message` for each branch.
   - A **Merge** node in **Append** mode to collect the selected branch output.
   - An **Edit Fields** node to add response metadata such as `system`, `processedAt`, and `source`.
   - A **Respond to Webhook** node at the end of the workflow.
5. Connect the selected output branches to the Merge node, then connect Merge to the final Edit Fields node and Respond to Webhook.
6. Test the workflow using the Webhook node's **Test URL** and confirm that the incoming JSON fields appear under the Webhook node's `body`.
7. Once the test is successful, **Publish** the workflow and use its **Production URL**. Production webhook calls trigger the published workflow automatically; you do not need to click Execute Workflow for each request.

> The Test URL is only for a workflow listening for a test event. The Production URL is used by the published workflow. Do not mix the two URLs.

### 8.2 Configure Unity and test the workflow

Follow **Section 7.2** to replace the Unity script and enter the n8n Production URL in the Inspector. Then continue with the verification steps below.

### 8.3 Verify the end-to-end workflow

1. Keep the n8n workflow **Published**.
2. Enter Unity Play mode. The script sends one telemetry request every ten seconds.
3. Open the n8n **Executions** tab. A new production execution should appear for each incoming webhook request.
4. Open an execution and confirm that the Webhook, condition, selected Edit Fields branch, Merge, final Edit Fields, and Respond to Webhook nodes show successful execution.
5. In the Unity Console, check for **Telemetry sent to n8n** and the returned **n8n response** log.
6. Exit Play mode to stop the repeated telemetry requests.

> Each production webhook request triggers an execution automatically while the workflow is Published and the n8n instance is running. The Editor's test-listening indicator is separate from production executions.

> All telemetry is simulated. The current integration demonstrates data transfer and threshold-based workflow routing; it is not connected to physical data-center equipment and does not implement a trained predictive model.
