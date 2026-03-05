const socket = io(window.location.origin);

function sendPanicSignal() {
    console.log("Panic button pressed");
    socket.emit("panic_button_pressed");
}

socket.on("panic_acknowledged", () => {
    console.log("Panic button acknowledged by server");
});

socket.on("redirect_to_chat", () => {
    console.log("Lecture ended, redirecting to chat...");
    window.location.href = "/";  // Redirect to chat page
});
