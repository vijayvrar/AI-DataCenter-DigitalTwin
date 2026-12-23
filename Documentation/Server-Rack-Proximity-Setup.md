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

## Current implementation notes

- The proximity trigger and panel visibility have been tested in the Unity scene.
- The dashboard is visible when the player enters the rack area.
- Simulated temperature, CPU, memory, and power values update every two seconds.
- Temperature-based NORMAL, WARNING, and CRITICAL alert states have been added and tested.
- Next planned step: Unity-to-n8n webhook integration.
