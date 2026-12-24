# Unity and n8n Integration Guide

This guide documents the tested integration between the Unity 6.3 LTS **AI Data Center Digital Twin** prototype and n8n. It covers the webhook workflow, Gmail OAuth2 setup, warning-email configuration, and end-to-end testing.

> The telemetry values are simulated by Unity. This is a learning prototype, not a connection to physical data-center equipment. The alert thresholds and email notifications are demonstration logic, not operational safety controls.

## 1. Integration overview

The Unity `DataCenterTelemetry` component generates sample temperature, CPU, memory, and power values. It sends them to an n8n Webhook node as JSON over HTTP POST.

The n8n workflow:
1. Receives the telemetry.
2. Checks temperature/alert conditions.
3. Creates a normal, warning, or critical alert result.
4. Merges the selected branch output.
5. Prepares a webhook response and returns it to Unity.
6. Checks whether the alert level should trigger an email.
7. Sends a Gmail notification for the configured alert level.

### Example telemetry payload

```json
{
  "temperature": 31.4,
  "cpu": 68,
  "memory": 77,
  "power": 427,
  "alert": "WARNING"
}
```

The values above are illustrative. Unity generates new simulated values during Play mode.

## 2. Create the n8n webhook workflow

1. Start the local n8n instance. In this project it is accessed at `http://localhost:5678`.
2. Create a workflow named **AI Data Center Digital Twin – Telemetry**.
3. Add a **Webhook** node.
4. Set **HTTP Method** to **POST**.
5. Set the Webhook node's **Respond** option to **Using 'Respond to Webhook' Node**.
6. Save the node. Use the **Test URL** while building and testing the workflow.
7. Add an **If** node after the Webhook node to evaluate the incoming temperature or alert value.
8. Add the next condition node for the second alert level if your workflow uses separate Critical and Warning branches.
9. Add **Edit Fields** nodes to prepare the result for each branch. The workflow used fields such as `alertLevel` and `message`.
10. Connect the branch outputs to a **Merge** node. Set the Merge mode to **Append**.
11. Add a final **Edit Fields** node after Merge. In the tested workflow this adds:
    - `system`: `AI Data Center Digital Twin`
    - `processedAt`: expression `{{ $now }}`
    - `source`: `Unity Simulation`
12. Connect the final Edit Fields node to **Respond to Webhook**.
13. Test with a sample POST request and confirm the Webhook node receives the fields under `body`.

The response should include the selected alert result and the metadata fields. Exact response content depends on the fields configured in your Edit Fields nodes.

## 3. Configure Unity to call the webhook

1. In Unity, select **TelemetryController** in the Hierarchy.
2. In the **DataCenterTelemetry** component, locate the **n8n Webhook** field.
3. Paste the n8n Webhook node's **Production URL** into that field for normal testing with a published workflow.
4. Save the scene.
5. Enter Play mode. The current committed telemetry script sends a request every **10 seconds**.
6. Check the Unity Console for:
   - `Telemetry sent to n8n`
   - `n8n response`
   - Or an error beginning with `n8n webhook error`

Use the Test URL only while the Webhook node is actively listening for a test event. After testing, publish the workflow and use the Production URL. A published production webhook starts an execution automatically when Unity sends a request; you do not need to click **Execute Workflow** for every request.

**Security:** Do not commit your personal webhook URL to GitHub. Keep it in the Unity Inspector or another private configuration mechanism. If a URL has accidentally been exposed publicly, regenerate it in n8n and update the Unity Inspector.

## 4. Configure Gmail OAuth2 in Google Cloud

The Gmail node needs an OAuth2 credential so n8n can send email through the Gmail account you authorize.

### 4.1 Select the Google Cloud project and enable Gmail API

1. Open the [Google Cloud Console](https://console.cloud.google.com/).
2. Select the project you are using for this integration (the walkthrough used **Healthcare Automation**).
3. Open **APIs & Services → Library**.
4. Search for **Gmail API**.
5. Open the Gmail API page and click **Enable**.
6. If it is already enabled, leave it enabled and continue.

### 4.2 Configure the OAuth consent screen

Google Cloud's current navigation may show this under **Google Auth Platform**.

1. Open **Google Auth Platform → Branding** (or the OAuth consent screen setup).
2. Enter an app name, for example **AI Data Center Digital Twin**.
3. Select a user support email.
4. Add your developer contact email.
5. Save the branding details.
6. Open **Audience** and choose the appropriate user type for your Google account:
   - For a personal Gmail account, configure the app as **External** if that is the available option.
   - If the app remains in **Testing**, add the Gmail account you will use under **Test users**.
7. Save the changes.

For a small personal prototype, keep the app in Testing and authorize only your own test account. Do not publish the OAuth app or request broader access just for this demonstration.

### 4.3 Create an OAuth Client ID

1. In Google Auth Platform, open **Clients**. In some Cloud Console layouts this is under **APIs & Services → Credentials**.
2. Click **Create client** or **Create Credentials → OAuth client ID**.
3. Choose **Web application** as the application type.
4. Give the client a recognizable name, such as **n8n Local Gmail OAuth**.
5. Under **Authorized redirect URIs**, add the exact callback URL shown in your n8n Gmail credential.

For the local n8n setup used in this project, the callback URL shown by n8n was:

```text
http://localhost:5678/rest/oauth2-credential/callback
```

6. Create the OAuth client.
7. Copy the generated **Client ID** and **Client Secret**. Keep the Client Secret private. You can return to the Google Cloud client details later if you need to retrieve or rotate credentials.

> The redirect URI must match the URL displayed by your own n8n credential exactly. If your n8n instance uses a different hostname, port, HTTPS address, or public deployment, use the callback URL shown there instead of copying the localhost example.

## 5. Add the Gmail OAuth2 credential in n8n

1. Return to n8n.
2. Open the **Send a message** Gmail node.
3. Under **Credential**, choose **Create new credential** (or open the credential editor).
4. Select **Gmail OAuth2 API** with **OAuth2** authentication.
5. Copy the **OAuth Redirect URL** displayed by n8n.
6. In Google Cloud, confirm that the same URL is listed as an Authorized redirect URI for the OAuth client.
7. Copy the Google Cloud **Client ID** into the n8n **Client ID** field.
8. Copy the Google Cloud **Client Secret** into the n8n **Client Secret** field.
9. Save the credential if the interface asks you to.
10. Click **Sign in with Google**.
11. Choose the Gmail account that will send the alert messages.
12. Review the permissions and allow the requested access.
13. Return to n8n and confirm that the credential shows as connected. Save the credential.

If Google blocks the sign-in because the app is in Testing, confirm that the Gmail account is listed as a Test user in Google Auth Platform → Audience. Also check that the Gmail API is enabled and that the redirect URI matches exactly.

**Credential safety:** Never add the Client Secret, OAuth access/refresh tokens, or exported credential data to GitHub. Store them only in n8n's credential manager.

## 6. Configure the Gmail alert node

1. In the workflow, connect the **true** output of **Check_Email_Alert_Level** to the Gmail **Send a message** node.
2. Open the Gmail node and select the OAuth2 credential you just connected.
3. Set:
   - **Resource:** Message
   - **Operation:** Send
   - **To:** the recipient email address for the alert
   - **Subject:** for example, `Data Center Digital Twin – Warning Alert`
   - **Email Type:** HTML
4. Add an email message. For example:

```html
<h2>Data Center Warning Alert</h2>
<p>The Unity digital twin has reported a warning-level telemetry condition.</p>
<p>Please review the latest simulated data in the monitoring dashboard.</p>
```

5. Save the Gmail node and the workflow.

The recipient address, subject, and message are configurable. For a real deployment, use an approved recipient and an appropriate notification policy.

## 7. Set the email alert condition

The tested Gmail path was configured to send an email when the alert value was **WARNING**.

1. Open **Check_Email_Alert_Level**.
2. Configure the condition:
   - Value 1 (Expression): `{{ $json.alert }}`
   - Operator: **is equal to**
   - Value 2: `WARNING`
3. Connect the **true** output to the Gmail node.
4. Leave the **false** output unconnected if no email is required for other alert levels.
5. Save and publish the workflow.

The expression must reference the alert field that reaches this node. If the preceding node changes the data structure, inspect its output and adjust the expression to match the actual incoming field.

## 8. Test the complete integration

1. Confirm that the Gmail OAuth2 credential is connected.
2. Confirm that the workflow is **Published**.
3. Keep the n8n instance running.
4. Enter Play mode in Unity. Keep the scene running while waiting for the next telemetry request.
5. For a quick email test, wait until Unity generates a **WARNING** alert. The configured test alert condition only sends email for WARNING.
6. Open n8n **Executions** and select the latest production execution.
7. Verify that the webhook and alert-processing nodes succeeded.
8. Verify that **Check_Email_Alert_Level** took the **true** branch and that **Send a message** has a green success check.
9. Check the recipient Gmail inbox, including Spam or Promotions if the message is not visible in the primary inbox.
10. Confirm that Unity's Console logs the n8n response.
11. Exit Play mode when testing is complete. This stops Unity's repeated telemetry requests.

A successful workflow execution does not by itself prove an email was sent: check that the Gmail node actually ran on the true branch. If the Gmail node is absent from an execution, inspect the condition's input and branch output first.

## 9. Troubleshooting

| Symptom | What to check |
|---|---|
| Gmail node shows a credential warning | Confirm Client ID and Client Secret were saved and the Google sign-in completed. |
| Google OAuth redirect error | The Authorized redirect URI in Google Cloud must exactly match the OAuth Redirect URL shown in n8n. |
| Google says the app is not authorized for the user | If the OAuth app is in Testing, add the sending Gmail account as a Test user. |
| Gmail node does not appear in an execution | Check whether the alert condition's true branch was taken. |
| Warning appears in Unity but no email arrives | Inspect the input to Check_Email_Alert_Level. Confirm `{{ $json.alert }}` resolves to `WARNING`, then inspect the Gmail node execution. |
| Workflow succeeds but no email is sent | A workflow can succeed when the Gmail node is skipped. Confirm the Gmail node itself ran and succeeded. |
| Unity does not reach n8n | Confirm n8n is running, the Production URL is correct in the Inspector, and the workflow is Published. |
| Unity logs a webhook error | Check the URL, n8n availability, and the Unity Console error message. |

## 10. Tested configuration and limitations

- Unity version: **Unity 6.3 LTS**.
- n8n: local instance running at `http://localhost:5678`.
- Unity sends simulated telemetry using HTTP POST and JSON.
- Committed telemetry interval: **10 seconds**. A 30-second interval was used temporarily during the Gmail email test.
- n8n workflow: Webhook → alert conditions and Edit Fields branches → Merge (Append) → response preparation → Respond to Webhook.
- Gmail: OAuth2 credential connected through Google Cloud; warning-level email successfully tested.
- Unity logs the webhook response.
- The email test was successful for a WARNING alert.

The temperature/alert rules are prototype demonstration logic. The project does not currently read physical sensors, control data-center equipment, or run a trained predictive-maintenance model.
