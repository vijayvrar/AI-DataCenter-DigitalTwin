# AI Data Center Digital Twin

A practical digital-twin prototype built with Unity, with planned integration to n8n for simulated data-center monitoring and automation.

## Project setup

### 1. Create the Unity project
- Use Unity 6.3 LTS.
- Start from the **Third Person Controller** sample scene from the **First Person + Third Person | Character Controllers** package.
- Keep the robot character and its controller so the scene has a working player and camera setup.

### 2. Prepare the data-center scene
- Save a copy of the sample scene as `DataCenter_Main`.
- Remove the sample blocks, walls and other structures that are not needed.
- Keep the robot, camera and controller objects.

### 3. Import the 3D data-center model
- Install **glTFast** using the Unity Package Manager (package: `com.unity.cloud.gltfast`).
- Import the downloaded GLB data-center model into the scene.
- Position and scale the model to fit the scene.

### 4. Add colliders
- Add a collider to the floor so the player can walk on it.
- Add Box Colliders to server racks or other obstacles that the player should not walk through.
- Test movement in Play mode and adjust collider placement if required.

## Current progress
- [x] Unity 6.3 LTS project prepared.
- [x] Third Person Controller sample scene reused.
- [x] Data-center GLB model added to the scene.
- [x] Floor collider added.
- [x] Server-rack colliders added and tested.

## Next steps
- Add an interactive monitoring panel for a selected server rack.
- Display simulated metrics such as GPU temperature, utilisation and power.
- Explore connecting Unity to n8n through a webhook for monitoring and automation.

## Note
This is a learning and workshop prototype. Monitoring values will be simulated unless and until a real data source is connected.
