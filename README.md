# AI Data Center Digital Twin

A practical digital-twin prototype built with Unity, with planned integration to n8n for simulated data-center monitoring and automation.

## Project setup

### 1. Create the Unity project
- Use Unity 6.3 LTS.
- Start from the **Third Person Controller** sample scene from the **First Person + Third Person | Character Controllers** package.
- Keep the robot character and its controller so the scene has a working player and camera setup.

### 2. Prepare the data-center scene
- Save a copy of the sample scene as DataCenter_Main.
- Remove the sample blocks, walls and other structures that are not needed.
- Keep the robot, camera and controller objects.

### 3. Import the 3D data-center model
- Install **glTFast** using the Unity Package Manager (package: com.unity.cloud.gltfast).
- Import the downloaded GLB data-center model into the scene.
- Position and scale the model to fit the scene.

### 4. Add colliders
- Add a collider to the floor so the player can walk on it.
- Add physical colliders to server racks or other obstacles that the player should not walk through.
- Test movement in Play mode and adjust collider placement if required.

### 5. Add server-rack proximity interaction
- Add a Box Collider to the rack-area GameObject and enable **Is Trigger**.
- Resize the trigger to cover the full rack area and the approach path.
- Attach Assets/Scripts/ServerRackProximity.cs to the trigger GameObject.
- Confirm the player has a CharacterController.
- Create a Screen Space - Overlay Canvas and a ServerRackInfoPanel UI Panel.
- Position the panel on the right side of the screen, disable it initially, and assign it to the script's Info Panel field.
- The panel appears when the player enters the trigger and hides when the player exits.
- An optional debug script is available at Assets/Scripts/ServerRackProximityDebug.cs.

See the full tested walkthrough: [Server Rack Proximity and Monitoring Panel](Documentation/Server-Rack-Proximity-Setup.md).

## Current progress
- [x] Unity 6.3 LTS project prepared.
- [x] Third Person Controller sample scene reused.
- [x] Data-center GLB model added to the scene.
- [x] Floor collider added.
- [x] Server-rack physical colliders added and tested.
- [x] Rack-area trigger configured and tested.
- [x] Server-rack proximity script added.
- [x] Debug script added for trigger verification.
- [x] Monitoring panel created, connected, and shown/hidden by proximity.
- [x] Monitoring panel positioned on the right side of the Game view.
- [x] Dashboard title and server status text added.
- [x] Temperature, CPU, memory, and power metrics added to the dashboard.
- [x] DataCenterTelemetry script created and attached to a TelemetryController GameObject.
- [x] TextMeshPro UI references assigned to the telemetry script.
- [x] Simulated telemetry values verified to update every two seconds in Play mode.
- [x] Add temperature-based alert states (normal, warning, critical).
- [x] Connect Unity telemetry to the published n8n production webhook.
- [x] Configure n8n condition branches, alert response fields, Merge, and Respond to Webhook.
- [x] Verify recurring production executions from Unity every two seconds.

## Simulated telemetry

The current dashboard displays simulated values for:
- Temperature (°C)
- CPU usage (%)
- Memory usage (%)
- Power usage (W)

The DataCenterTelemetry component generates new sample readings every two seconds and updates the four TextMeshPro UI fields. These values are for demonstration only; they are not readings from physical data-center equipment.

## Note
This is a learning and workshop prototype. Monitoring values will be simulated unless and until a real data source is connected.


## Unity-to-n8n integration

The `DataCenterTelemetry` component sends simulated telemetry to an n8n production webhook every two seconds using HTTP POST with a JSON payload. The workflow routes the incoming data through temperature/alert conditions, prepares an alert message, and returns a webhook response.

Example payload:

~~~json
{
  "temperature": 29.5,
  "cpu": 68,
  "memory": 77,
  "power": 427,
  "alert": "NORMAL"
}
~~~

Configure the **Production URL** in the Unity Inspector under **TelemetryController > DataCenterTelemetry > n8n Webhook**. The webhook URL is intentionally not stored in this repository. Keep the n8n workflow Published while testing production requests; each incoming request starts an execution automatically.

See [Section 8 of the setup guide](Documentation/Server-Rack-Proximity-Setup.md#8-connect-unity-telemetry-to-n8n) for the n8n workflow and Unity configuration steps.

The telemetry is simulated for demonstration purposes and is not sourced from physical data-center equipment.
