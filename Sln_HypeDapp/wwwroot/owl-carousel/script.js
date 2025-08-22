document.addEventListener("DOMContentLoaded", function() {
    const contentDiv = document.getElementById("content");
    const imageDiv = document.getElementById("image");

    const contentArray = [
        { text: "Content 1", color: "red" },
        { text: "Content 2", color: "blue" },
        { text: "Content 3", color: "green" },
        { text: "Content 4", color: "purple" }
    ];

    const imageArray = [
        'url("https://via.placeholder.com/200x200?text=Image+1")',
        'url("https://via.placeholder.com/200x200?text=Image+2")',
        'url("https://via.placeholder.com/200x200?text=Image+3")',
        'url("https://via.placeholder.com/200x200?text=Image+4")'
    ];

    let currentIndex = 0;

    function updateContent() {
        // Update text and color
        contentDiv.textContent = contentArray[currentIndex].text;
        contentDiv.style.color = contentArray[currentIndex].color;

        // Update image
        imageDiv.style.backgroundImage = imageArray[currentIndex];

        // Increment index and reset if necessary
        currentIndex = (currentIndex + 1) % contentArray.length;
    }

    // Initial update
    updateContent();

    // Set interval to update every 5 seconds
    setInterval(updateContent, 3000);
});
