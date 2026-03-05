# Flask-SocketIO Server Application

## Prerequisites

1. **Install Python Libraries**
    - **Option 1:** Replicate the entire Conda environment:

        ```bash
        conda env create -f environment.yml
        ```

    - **Option 2:** Install required packages via pip:

        ```bash
        pip install -r requirements.txt
        ```

2. **Voice Input (Web Speech API)**
    - To use voice input in the web app, an SSL connection (HTTPS) is required.
    - **Option:** Provide a self-signed root certificate and update the Flask app’s `ssl_context` parameter in `server2.py`:

        ```python
        ssl_context=('certs/server/server.crt', 'certs/server/server.key')
        ```

    - **Alternative Option:** Omit SSL encryption (not recommended; disables voice input via mobile devices).
    If you choose this, update the webview URL in the Unity app to use `http` instead of `https`.

## Running the Server

1. **Set OpenAI Secret Key**
    - As an environment variable:

    ```powershell
    $env:OPENAI_API_KEY = "sk-...."
    ```

    - Or follow the [OpenAI Python library documentation](https://platform.openai.com/docs/libraries?language=python) for other methods.

2. **Configure Server Parameters**
Edit the following parameters in `server2.py` **before starting the server**:

    ```python
    USE_EYE_TRACKING = False   # Use eye-tracking data in the system prompt
    LECTURE_PART = 2           # 1 or 2 for first or second lecture
    USE_STREAMING = False      # Stream LLM output (buggy; reduces response time but typing effect is slower)
    ```

3. **Start the Server**

    ```bash
    python server.py
    ```

4. **Access the Application**
    - Flask will provide URLs such as:

    ```
    * Running on https://127.0.0.1:5000
    * Running on https://<your.local.ip>:5000 # For Local and Network Access
    ```

    - Any device on the network with the root CA installed can access the Tutor Chat via the network URL.

---

**Note:**

- For voice input in the VR app, SSL is not required.
- If you disable SSL, voice input will not work on the mobile clients, and you must update the webview URL in the Unity app accordingly.



5. **Sending data to AMSL**
```
pip install requests
```

```
$env:APP_SERVICE_POST_ENDPOINT_URL="https://your-app-service.com/api/metrics"
$env:APP_SERVICE_GET_ENDPOINT_URL="https://your-app-service.com/api/status"
$env:APP_SERVICE_BEARER_TOKEN="your_actual_long_bearer_token_here"
```