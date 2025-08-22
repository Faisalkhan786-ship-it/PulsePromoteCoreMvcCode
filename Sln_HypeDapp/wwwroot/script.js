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

    document.addEventListener('DOMContentLoaded', () => {
        const tabButtons = document.querySelectorAll('.tab-button-faq');
        const tabContents = document.querySelectorAll('.tab_faq');

        // Function to hide all tab contents and remove 'active' class from all buttons
        const hideAllTabs = () => {
            tabContents.forEach(content => content.classList.remove('active'));
            tabButtons.forEach(button => button.classList.remove('active-button'));
        };

        // Show the first tab content by default
        if (tabButtons[0]) {
            tabButtons[0].classList.add('active-button');
            document.getElementById('tab-1').classList.add('active');
        }

        tabButtons.forEach(button => {
            button.addEventListener('click', () => {
                // Hide all tabs
                hideAllTabs();

                // Get the tab ID from the button's data-tab attribute
                const tabId = button.getAttribute('data-tab');
                const tabContent = document.getElementById(`tab-${tabId}`);

                // Show the related tab content and add 'active' class to the clicked button
                tabContent.classList.add('active');
                button.classList.add('active-button');
            });
        });
    });


    document.addEventListener('DOMContentLoaded', () => {
        const faqItems = document.querySelectorAll('.faq-item');

        faqItems.forEach(item => {
            const faq_que = item.querySelector('.faq_que');
            const faq_ans = item.querySelector('.faq_ans');

            faq_que.addEventListener('click', () => {
                // Hide all other faq_anss
                faqItems.forEach(otherItem => {
                    if (otherItem !== item) {
                        otherItem.querySelector('.faq_ans').style.transition = 'all 0.5s';
                        otherItem.querySelector('.faq_ans').style.display = 'none';
                        otherItem.querySelector('.faq_que').classList.remove('active-faq_que');
                    }
                });

                // Toggle the clicked faq_ans
                if (faq_ans.style.display === 'block') {
                    faq_ans.style.display = 'none';
                    faq_que.classList.remove('active-faq_que');
                } else {
                    faq_ans.style.display = 'block';
                    faq_que.classList.add('active-faq_que');
                }
            });
        });
    });

