document.addEventListener("DOMContentLoaded", function () {
    loadTours();
});

function loadTours() {
    fetch("/api/tours")
        .then(function (response) {
            console.log("Status:", response.status);
            console.log("OK:", response.ok);

            if (!response.ok) {
                return response.text().then(function (text) {
                    throw new Error("API error " + response.status + ": " + text);
                });
            }

            return response.json();
        })
        .then(function (tours) {
            console.log("Tours from API:", tours);

            const container = document.getElementById("tours-container");

            if (!container) {
                console.error("Element #tours-container not found");
                return;
            }

            container.innerHTML = "";

            if (!tours || tours.length === 0) {
                container.innerHTML = "<p>Тури відсутні.</p>";
                return;
            }

            tours.forEach(function (tour) {
                const title = tour.title || tour.Title;
                const country = tour.country || tour.Country;
                const region = tour.region || tour.Region;
                const type = tour.type || tour.Type;
                const price = tour.price || tour.Price;
                const seats = tour.availableSeats || tour.AvailableSeats;
                const transportType = tour.transportType || tour.TransportType;
                const hotelName = tour.hotelName || tour.HotelName;
                const imageUrl = tour.imageUrl || tour.ImageUrl;

                const tourBox = document.createElement("div");

                tourBox.innerHTML = `
                    <div style="border: 1px solid #ccc; padding: 15px; margin-bottom: 15px; border-radius: 8px; max-width: 500px;">
                        
                        ${imageUrl ? `
                            <img src="${imageUrl}" 
                                 alt="${title}" 
                                 style="width: 100%; height: 250px; object-fit: cover; border-radius: 8px; margin-bottom: 15px;">
                        ` : ""}

                        <h3>${title}</h3>

                        <p><strong>Країна:</strong> ${country}</p>
                        <p><strong>Регіон:</strong> ${region}</p>
                        <p><strong>Тип туру:</strong> ${type}</p>
                        <p><strong>Ціна:</strong> ${price} грн</p>
                        <p><strong>Вільні місця:</strong> ${seats}</p>
                        <p><strong>Транспорт:</strong> ${transportType}</p>
                        <p><strong>Готель:</strong> ${hotelName}</p>
                    </div>
                `;

                container.appendChild(tourBox);
            });
        })
        .catch(function (error) {
            console.error("Error:", error);

            const container = document.getElementById("tours-container");

            if (container) {
                container.innerHTML = `
                    <p style="color: red;">
                        Не вдалося завантажити тури.
                    </p>
                    <pre>${error.message}</pre>
                `;
            }
        });
}