"use strict";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:44386/pricehub", {
        accessTokenFactory: () => localStorage.getItem("jwtToken")
    })
    .withAutomaticReconnect()
    .build();

// Dictionary to store all symbols
let prices = {};

// Receive price updates
connection.on("ReceivePrice", function (priceData) {
    console.log(priceData);

    if (!priceData || !priceData.symbol) return;

    // Save/update symbol
    prices[priceData.symbol] = priceData;

    // Render UI
    renderPrices();
});

function renderPrices() {
    const priceDiv = document.getElementById("priceContainer");

    if (!priceDiv) return;

    priceDiv.innerHTML = "";

    Object.keys(prices).forEach(symbol => {
        const p = prices[symbol];

        const row = document.createElement("div");
        row.style.padding = "5px";
        row.innerHTML =
            `Symbol: <b>${p.symbol}</b> | 
             Price: <b>${p.price}</b> |
             Bid: ${p.bid ?? "-"} |
             Ask: ${p.ask ?? "-"} |
             
}`;

        priceDiv.appendChild(row);
    });
}

// Start connection
connection.start()
    .then(() => console.log("Connected to Forex Hub"))
    .catch(err => console.error(err.toString()));
