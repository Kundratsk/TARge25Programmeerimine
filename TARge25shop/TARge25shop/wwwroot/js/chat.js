const connection = new signalR.HubConnectionBuilder()
   .withUrl("/chatHub")
   .build();

function ReceiveMessage(user, message) {
    const paragraph = document.createElement("p");
    paragraph.classList.add("message");

    const userName = document.createElement("strong");
    userName.textContent = user + ": ";

    paragraph.appendChild(userName);
    paragraph.appendChild(document.createTextNode(message));

    document.getElementById("messageList").appendChild(paragraph);
}

async function SendMessage() {
    const userInput = document.getElementById("userInput");
    const messageInput = document.getElementById("messageInput");

    const user = userInput.value;
    const message = messageInput.value;

    if (!user.trim() || !message.trim()) {
        return;
    }

    await connection.invoke("SendMessage", user, message);

    messageInput.value = "";
}

connection.on("ReceiveMessage", ReceiveMessage);

connection.start()
    .catch(error => console.error(error));

document.getElementById("sendButton")
    .addEventListener("click", SendMessage);