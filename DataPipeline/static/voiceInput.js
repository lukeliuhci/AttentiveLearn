document.addEventListener("DOMContentLoaded", function () {
    const recognition = new (window.SpeechRecognition || window.webkitSpeechRecognition)();
    const voiceButton = document.querySelector("button[onclick='startVoiceInput()']");

    recognition.continuous = true;
    recognition.lang = 'en-US'; // 'de-DE'
    recognition.interimResults = false;

    
    document.addEventListener("startVoiceInputFromVR", function() {
        console.log("Received event: startVoiceInputFromVR");
        // Here we only visualize That recording is happening, as WebSpeechAPI is not Supported on Meta Quest
        startVoiceInput();
    });

    function startVoiceInput() {
        messageInput.placeholder = "Listening...";
        messageInput.style.bold
        if (voiceButton) {
            voiceButton.style.backgroundColor = "red"; // Make button red while recording
        }
        recognition.start();
        console.log("Started Voice Recognition.")
    }

    recognition.onresult = function(event) {
        recognition.stop();
        if (voiceButton) {
            voiceButton.style.backgroundColor = ""; // Reset button color
        }
        const transcript = event.results[0][0].transcript;
        messageInput.value = transcript;
        setTimeout(sendMessage(), 1000);
        messageInput.placeholder = "Type a message...";
    };

    recognition.onerror = function(event) {
        recognition.stop();
        console.error("Speech recognition error:", event.error);
        if (voiceButton) {
            voiceButton.style.backgroundColor = ""; // Reset button color on error
            messageInput.placeholder = "Speech detection did not work properly.";
        }
    };

    recognition.onend = function() {
        if (voiceButton) {
            voiceButton.style.backgroundColor = ""; // Reset button color when speech ends
            messageInput.placeholder = "Type a message...";
        }
    };

    window.startVoiceInput = startVoiceInput; // Expose the function to global scope
});
