# Lesson 01: Setting Up the Unity Character Controller

## Objective

In this lesson, we prepare the Unity project for the AI Data Center Digital Twin by importing the **First Person + Third Person | Character Controllers** asset and verifying the Third Person Controller sample.

## Prerequisites

- Unity Hub and the course Unity project installed.
- A Unity account with access to the Unity Asset Store.
- An internet connection to download the asset.

## Step 1: Open the Unity project

1. Launch Unity Hub.
2. Open the AI Data Center Digital Twin project.
3. Wait for the Editor to finish loading.

## Step 2: Find the character controller asset

1. Open the [Unity Asset Store](https://assetstore.unity.com/).
2. Search for **First Person + Third Person | Character Controllers**.
3. Open the matching asset page and sign in to your Unity account.
4. Add the asset to your assets, following the options shown on the Asset Store page.

> Asset Store labels and availability can change. Follow the current prompts shown in your Unity account.

## Step 3: Open Package Manager

1. Return to the Unity Editor.
2. Open **Window → Package Management → Package Manager**.
3. In the Package Manager, select **My Assets**.
4. Search for **First Person + Third Person | Character Controllers**.

## Step 4: Download and import

1. Select the asset.
2. Download it if it is not already downloaded.
3. Select **Import**.
4. Review the listed files and import the required assets.

## Step 5: Verify the Third Person Controller

1. Locate the imported sample content.
2. Open the Third Person Controller sample scene.
3. Enter Play mode.
4. Confirm that the character can move and the camera follows the character.

For this course, we use the **Third Person Controller** as the player character to navigate the data center environment. You do not need to set up the First Person Controller for this project.

## Troubleshooting note

If the starter movement script uses the legacy Input Manager API (for example, `Input.GetAxis`) and the project is configured for the new Input System only, set:

**Edit → Project Settings → Player → Other Settings → Configuration → Active Input Handling → Both**

Restart Unity after changing this setting, then test the movement again.

## Recording notes

- Show the Unity version and the asset name used in the demonstration.
- Explain that the controller provides a ready-made player and camera setup.
- Keep the demonstration focused on importing and verifying the Third Person Controller.
- Asset versions and Package Manager labels may differ between Unity releases.

## Expected outcome

The Unity project has the character controller assets imported, and the Third Person Controller sample runs successfully. The player controller is ready to be used in the data center scene.
