from flask import Flask, render_template, request, jsonify
from flask_socketio import SocketIO
import os
import pandas as pd
import json
import requests
from datetime import datetime
from werkzeug.utils import secure_filename

from openai import OpenAI

from V3computeMetricsFromSingleFile import analyze_eye_tracking_data, generate_visualizations
from flowUtils import format_system_prompt
from ChatLogger import ChatLogger


## Important: Set before Server start
USE_EYE_TRACKING = True  # If the eye-tracking data will be used in the system prompt
LECTURE_PART = 1 # 1 or 2 for first or second lecture, 3 for prototype AMSL
USE_STREAMING = False  # Stream Output of LLM, buggy (reduces response time but typing effect takes longer in the end)

UPLOAD_FOLDER = 'uploads'
os.makedirs(UPLOAD_FOLDER, exist_ok=True)

app = Flask(__name__)
app.config['MAX_CONTENT_LENGTH'] = 1600 * 1024 * 1024
socketio = SocketIO(app, cors_allowed_origins="*")

# loads from environment variable:
# "OPENAI_API_KEY"
client = OpenAI()

messages = []  # Store messages in memory as python dictionaries Keys: "text", "type"

## App Routings

chatLogger = None
receivedCSValready = False

# --- NEW FUNCTIONS FOR SENDING METRICS ---
def send_metrics_to_app_service(metrics_data: dict, endpoint_url: str, bearer_token: str):
    """
    Sends eye-tracking metrics as JSON to an external app service endpoint
    using a PUT request with a Bearer token.

    Args:
        metrics_data (dict): A dictionary containing the metrics to be sent.
                             This will typically be the 'section_metrics' DataFrame
                             converted to a list of dictionaries.
        endpoint_url (str): The URL of the app service's put endpoint.
        bearer_token (str): The Bearer token for authentication.

    Returns:
        bool: True if the data was sent successfully (2xx status code), False otherwise.
        requests.Response: The response object from the PUT request.
    """
    headers = {
        "Content-Type": "application/json",
        "Authorization": f"Bearer {bearer_token}"
    }

    try:
        # Convert metrics_data (which might be a DataFrame) to a JSON string
        if isinstance(metrics_data, pd.DataFrame):
            json_payload = metrics_data.to_json(orient='records')
        else: # Assume it's already a dict or list of dicts suitable for JSON
            json_payload = json.dumps(metrics_data)

        print(f"Sending JSON payload to {endpoint_url}: {json_payload[:200]}...") # Print first 200 chars
        response = requests.put(endpoint_url, data=json_payload, headers=headers)
        response.raise_for_status() # Raise an HTTPError for bad responses (4xx or 5xx)

        print(f"Metrics successfully sent! Status Code: {response.status_code}")
        print(f"App Service Response: {response.text}")
        return True, response
    except requests.exceptions.HTTPError as http_err:
        print(f"HTTP error occurred: {http_err} - Response: {http_err.response.text if http_err.response is not None else 'No response body'}")
        return False, http_err.response if http_err.response else None
    except requests.exceptions.ConnectionError as conn_err:
        print(f"Connection error occurred: {conn_err} - The service might be down or unreachable.")
        return False, None
    except requests.exceptions.Timeout as timeout_err:
        print(f"Timeout error occurred: {timeout_err} - Request took too long.")
        return False, None
    except requests.exceptions.RequestException as req_err:
        print(f"An unexpected error occurred: {req_err}")
        return False, None
    except Exception as e:
        print(f"An error occurred during JSON conversion or sending: {e}")
        return False, None

def check_app_service_status(endpoint_url: str, bearer_token: str):
    """
    Attempts to perform a GET request to the app service endpoint
    to check its status or retrieve general information.

    Args:
        endpoint_url (str): The URL of the app service's GET endpoint (if different from PUT).
                            Use the one provided by the developer for verification.
        bearer_token (str): The Bearer token for authentication.

    Returns:
        bool: True if the GET request was successful (2xx status code), False otherwise.
        requests.Response: The response object from the GET request.
    """
    headers = {
        "Authorization": f"Bearer {bearer_token}"
    }
    print(f"Attempting GET request to {endpoint_url} for status check...")
    try:
        response = requests.get(endpoint_url, headers=headers)
        response.raise_for_status() # Raise an HTTPError for bad responses (4xx or 5xx)

        print(f"App service status check successful! Status Code: {response.status_code}")
        print(f"GET Response: {response.text}")
        return True, response
    except requests.exceptions.HTTPError as http_err:
        print(f"HTTP error during GET request: {http_err} - Response: {http_err.response.text if http_err.response is not None else 'No response body'}")
        return False, http_err.response if http_err.response else None
    except requests.exceptions.ConnectionError as conn_err:
        print(f"Connection error during GET request: {conn_err} - The service might be down or unreachable.")
        return False, None
    except requests.exceptions.Timeout as timeout_err:
        print(f"Timeout error during GET request: {timeout_err} - Request took too long.")
        return False, None
    except requests.exceptions.RequestException as req_err:
        print(f"An unexpected error occurred during GET request: {req_err}")
        return False, None
# --- END NEW FUNCTIONS ---

@app.route("/")
def index():
    return render_template("index.html")

# --- Environment Variables for App Service ---
APP_SERVICE_ENDPOINT_URL = ""
APP_SERVICE_GET_ENDPOINT_URL = ""
BEARER_TOKEN = ""
# --- ---

@app.route('/upload', methods=['POST'])
def upload_csv():
    print("Request size (content-length):", request.content_length)
    global receivedCSValready
    if receivedCSValready:
        print("Received CSV already")

    if 'file' not in request.files:
        return jsonify({"error": "No file provided"}), 400

    file = request.files['file']
    if file.filename == '':
        return jsonify({"error": "Empty filename"}), 400

    # Secure the filename and create timestamped filename
    current_datetime = datetime.now()
    datetime_string = current_datetime.strftime("%Y-%m-%d_%H-%M-%S")
    eyetrack_label = "ET_" if USE_EYE_TRACKING else "noET_"
    treatment_label = f"treatment_{eyetrack_label}part_{LECTURE_PART}_"
    filename = f"eyetrack_data_{treatment_label}{datetime_string}.csv"
    file_path = os.path.join(UPLOAD_FOLDER, secure_filename(filename))

    # Save uploaded file to disk
    file.save(file_path)
    print(f"Saved file to {file_path}")

    global chatLogger
    if chatLogger is None:
        chatLogger = ChatLogger(file_path)

    try:
        if not receivedCSValready:
            # Analyze the data
            if USE_EYE_TRACKING:
                metrics = analyze_eye_tracking_data(file_path)
            else:
                metrics = None

            # --- Send metrics to app service ---
            put_attempted = False
            if USE_EYE_TRACKING and metrics and 'section_metrics' in metrics:
                put_attempted = True
                send_success, send_response = send_metrics_to_app_service(
                    metrics['section_metrics'][['Section', 'adi', 'aoi_coverage', 'avg_fixation_duration_ms', 'attention_switches_per_second']],
                    APP_SERVICE_ENDPOINT_URL,
                    BEARER_TOKEN
                )
                if send_success:
                    print("Metrics sent successfully to app service.")
                else:
                    print("Failed to send metrics to app service.")
            else:
                print("No eye-tracking data or section metrics available to send.")

            if put_attempted and APP_SERVICE_GET_ENDPOINT_URL != "YOUR_APP_SERVICE_GET_ENDPOINT_HERE":
                print("\nInitiating a GET request to check app service status after PUT attempt...")
                get_success, get_response = check_app_service_status(
                    APP_SERVICE_GET_ENDPOINT_URL,
                    BEARER_TOKEN
                )
                if get_success:
                    print("GET request to app service was successful.")
                    print(f"Response: {get_response.text}")
                else:
                    print("GET request to app service failed.")
            else:
                print("Skipping GET status check.")

            if not messages or messages[0].get("type") != "system":
                prompt = format_system_prompt(metrics, lecture_part=LECTURE_PART)
                messages.insert(0, {"text": prompt , "type": "system"})
                print("----Prompt ends with:--------------------\n", prompt[-200:])

            ai_text = get_openai_reply(messages)
            ai_response = {"text": ai_text, "type": "assistant"}
            print("Got AI response: ", ai_response)
            chatLogger.log_message(message=ai_response["text"], tag="system", platform="system")

            messages.append(ai_response)
            socketio.emit("display_message", ai_response)

            receivedCSValready = True

        return jsonify({
            "message": "CSV file uploaded and analyzed successfully",
            "size": os.path.getsize(file_path),
        }), 200

    except Exception as e:
        return jsonify({
            "message": "CSV uploaded but analysis failed",
            "error": str(e)
        }), 200


## ChatWindow Websocket-Connections

@socketio.on("connect")
def handle_connect():
    # When a new client connects, send the entire chat history
       
    socketio.emit("load_messages", messages, to=request.sid)

@socketio.on("send_message")
def handle_message(msg):

    global chatLogger
    # 1) Store the incoming message
    print("Received message:", msg)
    messages.append(msg)

    # Log the user message
    platform = msg.get("platform")  # "VR" or "Web"
    if chatLogger is not None:
        chatLogger.log_message(message=msg["text"], tag=msg["type"], platform=platform)
   
    # 2) Broadcast to other clients so they see the new user message
    #    (but skip sending back to the same client, since they already see it)
    socketio.emit("display_message", msg, skip_sid=request.sid)

    # 3) If this is a user message, call the OpenAI API for an AI response
    #    Option to Stream the Response for a typing effect
    if msg.get("type") == "user":
        if USE_STREAMING:
            # Handle Streaming
            for partial_update in stream_openai_reply(messages):
                socketio.emit("partial_message", partial_update)
        else:    
            ai_text = get_openai_reply(messages)
            ai_response = {"text": ai_text, "type": "assistant"}

            # Log the AI response
            if chatLogger is not None:
                chatLogger.log_message(message=ai_text, tag="assistant", platform="system")  
            print("Got AI repsone: ", ai_response)

            # Store the AI message in chat history
            messages.append(ai_response)
            # Broadcast it to all clients, including the sender
            socketio.emit("display_message", ai_response)

def get_openai_reply(chat_messages):
    """
    Call OpenAI's API
    
    with messages in an openai accepted format.
    We usually provide the whole message history here, saved in the global messages[].

    Return answer
    """

    formatted_messages = transform_for_openai(chat_messages)
    print("Lenght of formatted messages: " + str(len(formatted_messages)))

    try:
        completion = client.chat.completions.create(
            model="gpt-4.1-mini",
            messages=formatted_messages
        )
        
        return completion.choices[0].message.content.strip()
        

    except Exception as e:
        print("OpenAI API call failed:", e)
        return "Sorry, I couldn't process your request."

def stream_openai_reply(chat_messages):
    conversation = transform_for_openai(chat_messages)
    stream = client.chat.completions.create(
        model="gpt-4o-mini",
        messages=conversation,
        stream=True
    )

    full_text = ""
    for chunk in stream:
        if chunk.choices[0].delta.content is not None:
            partial_text = chunk.choices[0].delta.content
            full_text += partial_text
            yield partial_text  # or yield full_text
    # store the final text in memory after the loop:
    messages.append({"text": full_text, "type": "assistant"})

    



def transform_for_openai(unformatted_messages):
    """
    Format the messages for OpenAI's API
    """
    conversation = []
    
    for msg in unformatted_messages:
        role = msg.get("type")
        text = msg.get("text")
        conversation.append({"role": role, "content": text})
        

    return conversation


if __name__ == "__main__":
    socketio.run(app, host="0.0.0.0", port=5001, use_reloader=False, debug=True, ssl_context=('certs/server/server.crt', 'certs/server/server.key'))