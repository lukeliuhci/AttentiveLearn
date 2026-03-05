// If not working via location.origin: Replace with "https://YOUR_PC_IP:5000"  (see Flask output).
const socket = io(window.location.origin); // For VoiceInput we need a Secure connection (https)
const chatMessages = document.getElementById("chat-messages");
const messageInput = document.getElementById("messageInput");

const TYPING_SPEED = 3;


//*WEBSOCKET EVENTS*//

// Load chat history when connected
socket.on("load_messages", (msgs) => {
    msgs.forEach(msg => displayMessage(msg));
  });

// Listen for messages from the backend
socket.on("display_message", (msgObj) => {
  // Remove thinking bubble if it exists and this is an assistant message
  if (window.currentThinkingBubble && msgObj.type === "assistant") {
      window.currentThinkingBubble.remove();
      window.currentThinkingBubble = null;
  }
  
  displayMessage(msgObj);
});


socket.on("connect", () => {
  message = "Connected.";
  displayMessage({ text: message, type: "assistant" });
  console.log("Connected to WebSocket: " + window.location.origin);
});


// Streaming Implementation with Typewriter effect //
// ---- 

let currentAIBubble = null;  //reference to the in-progress AI message bubble
let partialQueue = "";        // Will hold the pending text to display
let typingInterval = null;    // Reference to our interval timer for the "typewriter" effect
let finalText = "";         //How the message finaly should be displayed.


// Listen for new partial text chunks from the server
// Used when USE_STREAMING is True in server2.py
socket.on("partial_message", (chunkText) => {
  
  // If we haven't created a bubble for the current AI message yet, do so now
  if (!currentAIBubble) {
    currentAIBubble = document.createElement("div");
    currentAIBubble.classList.add("message", "assistant");

    const bubbleDiv = document.createElement("div");
    bubbleDiv.classList.add("bubble");
    bubbleDiv.textContent = ""; // Initially empty

    currentAIBubble.appendChild(bubbleDiv);

    // Append this new bubble to your chat window
    const chatMessages = document.getElementById("chat-messages");
    chatMessages.appendChild(currentAIBubble);

    // Optional: auto-scroll
    chatMessages.scrollTop = chatMessages.scrollHeight;
  }

  // // INSTANT: Append the partial text to the bubble's content
  // const bubbleDiv = currentAIBubble.querySelector(".bubble");
  // bubbleDiv.textContent += chunkText;

  // // Auto-scroll again if needed
  // const chatMessages = document.getElementById("chat-messages");
  // chatMessages.scrollTop = chatMessages.scrollHeight;

  // Add this chunk to our queue
  partialQueue += chunkText;
  finalText += chunkText;

  // If we're not already typing, start the interval
  if (!typingInterval) {
    typingInterval = setInterval(typeWriter, 30);  // 30ms per character (about 33 chars/sec)
  }

  
});

// Listen for an event that signals the AI message stream is done
socket.on("end_of_stream", () => {
  // Once streaming is done, we can still have leftover characters to type
  // We'll keep typing until partialQueue is empty, then stop

  //"finalize" the bubble, just clear the reference
  // currentAIBubble = null;
});







//*FUNCTIONS*//

// Function to send a message
function sendMessage() {
  const message = messageInput.value.trim();
  if (message) {
    // Create a message object with type "user"
    const msgObj = { text: message, type: "user", platform: "Web" };
    socket.emit("send_message", msgObj);
    displayMessage(msgObj);
    console.log(msgObj)

    // Show thinking bubble after sending user message
    const thinkingBubble = showThinkingBubble();
        
    // Store the reference to remove it later
    window.currentThinkingBubble = thinkingBubble;

    messageInput.value = "";
  }
}

// Only difference between sendMessage() and sendMessageFromVR() is the platform
function sendMessageFromVR() {
  const message = messageInput.value.trim();
  if (message) {
    // Create a message object with type "user"
    const msgObj = { text: message, type: "user", platform: "VR" };
    socket.emit("send_message", msgObj);
    displayMessage(msgObj);
    console.log(msgObj)

    // Show thinking bubble after sending user message
    const thinkingBubble = showThinkingBubble();
        
    // Store the reference to remove it later
    window.currentThinkingBubble = thinkingBubble;

    messageInput.value = "";
  }
}

// Append a new message bubble to the chat
function displayMessage(msgObj) {

   // Don't display system messages
   if (msgObj.type === "system") return;

  // Create outer container for a message
  const messageDiv = document.createElement("div");
  messageDiv.classList.add("message", msgObj.type);
  
  // create a bubble
  const bubbleDiv = document.createElement("div");
  bubbleDiv.classList.add("bubble");

  // If it's AI content, parse as Markdown
  if (msgObj.type === "assistant") {
    /*
      Marked parses the string into HTML. 
      
    */
    const htmlContent = marked.parse(msgObj.text);
    bubbleDiv.innerHTML = htmlContent;
  } else {
    // For user messages, just display as plain text
    bubbleDiv.textContent = msgObj.text;
  }
  
  messageDiv.appendChild(bubbleDiv);
  chatMessages.appendChild(messageDiv);
  
  // Auto-scroll to the latest message
  chatMessages.scrollTop = chatMessages.scrollHeight;
}

function showThinkingBubble() {
  // Create a temporary thinking message
  const thinkingDiv = document.createElement("div");
  thinkingDiv.classList.add("message", "assistant", "thinking-bubble");
  
  const bubbleDiv = document.createElement("div");
  bubbleDiv.classList.add("bubble");
  bubbleDiv.textContent = "Thinking...";
  
  thinkingDiv.appendChild(bubbleDiv);
  chatMessages.appendChild(thinkingDiv);
  
  // Auto-scroll to the latest message
  chatMessages.scrollTop = chatMessages.scrollHeight;
  
  return thinkingDiv;
}


// The "typewriter" function: takes one character from partialQueue at a time
function typeWriter() {
  if (partialQueue.length > 0) {
    // Take the first character
    const nextChars = partialQueue.slice(0,TYPING_SPEED);
    partialQueue = partialQueue.slice(TYPING_SPEED);

    // Append it to the bubble
    const bubbleDiv = currentAIBubble.querySelector(".bubble");
    bubbleDiv.textContent += nextChars;

    // Scroll down
    const chatMessages = document.getElementById("chat-messages");
    chatMessages.scrollTop = chatMessages.scrollHeight;
  } else {
    // No more chars to type
    clearInterval(typingInterval);
    typingInterval = null;

    //After typewriting display parsed with Markdown
    const bubbleDiv = currentAIBubble.querySelector(".bubble");
    bubbleDiv.textContent = "";
    bubbleDiv.innerHTML = marked.parse(finalText);
    
    // finalize the bubble by clearing the reference
    currentAIBubble = null;

  }
}


// Allow sending message with the Enter key
messageInput.addEventListener("keypress", function(event) {
  if (event.key === "Enter") {
    event.preventDefault();
    sendMessage();
  }
});