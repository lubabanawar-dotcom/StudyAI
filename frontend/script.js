const sendButton = document.getElementById("send-button");
const messageInput = document.getElementById("message-input");
const chatContainer = document.getElementById("chat-container");

sendButton.addEventListener("click", function () {

    if (messageInput.value === "") {
        return;
    }

    const message = document.createElement("p");

    message.textContent = "You: " + messageInput.value;

    chatContainer.appendChild(message);

    messageInput.value = "";

});