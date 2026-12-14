
function ReceiveMessage(user, message) {
    const paragraph = document.createElement("p");
    paragraph.classList.add("message");

    const userName = document.createElement("strong");
    userName.textContent = user;

    paragraph.appendChild(userName);
    paragraph.appendChild(document.createTextNode(message));

    document.getElementById("messageList").appendChild(paragraph);
}

function SendMessage() {
    const userInput = document.getElementById("userInput");
    const messageInput = document.getElementById("messageInput");

    const user = userInput.value;
    const message = messageInput.value;

    ReceiveMessage(user, message);

    messageInput.value = "";
}
    document.getElementById("sendButton").addEventListener("click", SendMessage);