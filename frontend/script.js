const sendButton = document.getElementById("send-button");
const messageInput = document.getElementById("message-input");
const chatContainer = document.getElementById("chat-container");

sendButton.addEventListener("click", async function () {

    const question = messageInput.value.trim();

    if (question === "") return;

    addMessage("You", question);

    messageInput.value = "";

    const answer = await askBackend(question);

    addMessage("AI", answer);

});

messageInput.addEventListener("keydown", function (event) {

    if (event.key === "Enter") {
        event.preventDefault();
        sendButton.click();
    }

});

function addMessage(sender, text) {

    const message = document.createElement("div");
    message.classList.add("message");

    if (sender === "You") {
        message.classList.add("user");
    }
    else {
        message.classList.add("ai");
    }

    const bubble = document.createElement("div");
    bubble.classList.add("bubble");

    bubble.innerHTML = marked.parse(text);

    message.appendChild(bubble);

    chatContainer.appendChild(message);

    chatContainer.scrollTop = chatContainer.scrollHeight;

}

async function askBackend(question) {

    try {

        const response = await fetch("http://localhost:5211/ask", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                text: question
            })
        });

        const text = await response.text();

        console.log("Status:", response.status);
        console.log("Response:", text);

        if (!response.ok) {
            return text;
        }

        return JSON.parse(text);

    } catch (error) {

        console.error(error);

        return error.toString();
    }
}