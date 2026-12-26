const footer = document.querySelector(".footer-content");
const footerCredit = footer.querySelector(".footer-credit");
const footerCopyright = footer.querySelector(".footer-copyright");

function updateFooterSeparator() {
    const creditTop = footerCredit.getBoundingClientRect().top;
    const copyrightTop = footerCopyright.getBoundingClientRect().top;
    footer.classList.toggle("single-line", Math.abs(creditTop - copyrightTop) < 1);
}

updateFooterSeparator();
if (typeof ResizeObserver !== "undefined") {
    const footerObserver = new ResizeObserver(updateFooterSeparator);
    footerObserver.observe(footer);
    footerObserver.observe(footerCredit);
    footerObserver.observe(footerCopyright);
} else {
    window.addEventListener("resize", updateFooterSeparator);
}
