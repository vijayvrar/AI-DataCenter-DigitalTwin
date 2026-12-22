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

## Current implementation notes

- The proximity trigger and panel visibility have been tested in the Unity scene.
- The panel currently uses a basic Unity UI Panel. Monitoring labels and simulated telemetry values are the next implementation step.
- Telemetry is simulated unless a real data source is connected.
