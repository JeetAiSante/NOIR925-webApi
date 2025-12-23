document.addEventListener("DOMContentLoaded", function() {
    // Lazy load images
    const lazyImages = document.querySelectorAll(".lazy");
    const observer = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if(entry.isIntersecting){
                const img = entry.target;
                img.src = img.dataset.src;
                img.classList.add("lazy-loaded");
                observer.unobserve(img);
            }
        });
    });
    lazyImages.forEach(img => observer.observe(img));

    // Collection filter (Shop Page)
    const filterBtns = document.querySelectorAll('.filter-btn');
    filterBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            const filter = btn.dataset.filter;
            document.querySelectorAll('.product-card').forEach(card => {
                if(filter === 'all' || card.dataset.collection === filter){
                    card.style.display = 'block';
                } else {
                    card.style.display = 'none';
                }
            });
        });
    });

    // Thumbnail image click (Product Page)
    document.querySelectorAll('.thumb-img').forEach(thumb => {
        thumb.addEventListener('click', () => {
            const mainImg = document.getElementById('zoomImg');
            if(mainImg) mainImg.src = thumb.src;
        });
    });
});
