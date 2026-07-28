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

function addMessage(sender, text) {

    const message = document.createElement("p");

    message.innerHTML = `<strong>${sender}:</strong> ${text}`;

    chatContainer.appendChild(message);

}

async function askBackend(question) {

    try {

        const response = await fetch(
            "http://localhost:5211/ask",
            {
                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

               body: JSON.stringify({
                     text: question
                })

            }
        );

        const data = await response.text();

        return data;

    } catch (error) {

        console.error(error);

        return "Something went wrong.";

    }

}