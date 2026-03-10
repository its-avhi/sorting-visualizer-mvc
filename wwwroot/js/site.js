document.addEventListener("DOMContentLoaded", function () {

    let array = [];
    let isSorting = false;
    let shouldReset = false;

    const arrayContainer = document.getElementById("arrayContainer");

    const lengthSlider = document.getElementById("lengthSlider");
    const speedSlider = document.getElementById("speedSlider");
    const sortBtn = document.getElementById("sortBtn");
    const newArrayBtn = document.getElementById("newArrayBtn");
    const algoSelect = document.getElementById("algoSelect");
    const legendSwap = document.getElementById("swapLegendText");
    const indicator = document.getElementById("scrollIndicator");

    const algoDescription = document.getElementById("algoDescription");
    const bestCase = document.getElementById("bestCase");
    const avgCase = document.getElementById("avgCase");
    const worstCase = document.getElementById("worstCase");
    const algoImage = document.getElementById("algoImage");


    /* delay helper */

    function sleep(ms) {
        return new Promise(resolve => setTimeout(resolve, ms));
    }


    /* convert slider speed to delay */

    function getSpeed() {

        const val = parseInt(speedSlider.value);

        return Math.floor(
            250 - ((val - 80) / (600 - 80)) * 245
        );
    }


    /* update bar */

    async function updateBar(bar, value, color = null) {

        bar.style.height = value * 5.5 + "px";

        const label = bar.querySelector(".bar-number");

        if (label) label.innerText = value;

        if (color) bar.style.backgroundColor = color;

        await sleep(getSpeed());
    }


    /* slider progress */

    document.querySelectorAll("input[type=range]").forEach(slider => {

        function updateProgress() {

            const percent =
                (slider.value - slider.min) /
                (slider.max - slider.min) * 100;

            slider.style.setProperty("--progress", percent + "%");
        }

        updateProgress();
        slider.addEventListener("input", updateProgress);
    });


    /* generate array */

    function generateArray() {

        arrayContainer.innerHTML = "";
        array = [];

        const length = parseInt(lengthSlider.value);

        for (let i = 0; i < length; i++) {

            const value = Math.floor(Math.random() * 96) + 4;

            array.push(value);

            const bar = document.createElement("div");
            bar.classList.add("bar");
            bar.id = `bar-${i}`;
            bar.style.height = value * 5.5 + "px";

            const number = document.createElement("div");
            number.classList.add("bar-number");
            number.innerText = value;

            if (length > 95) number.style.display = "none";

            bar.appendChild(number);
            arrayContainer.appendChild(bar);
        }

        updateSortedState();
    }


    /* check if sorted */

    function isArraySorted() {

        for (let i = 1; i < array.length; i++) {

            if (array[i] < array[i - 1]) {
                return false;
            }
        }

        return true;
    }


    function updateSortedState() {

        const sorted = isArraySorted();

        sortBtn.disabled = sorted;
        algoSelect.disabled = sorted;
        lengthSlider.disabled = sorted;
    }


    /* disable controls */

    function disableControls(disable) {

        lengthSlider.disabled = disable;
        sortBtn.disabled = disable;
        newArrayBtn.disabled = disable;
        algoSelect.disabled = disable;
    }


    /* legend */

    function updateLegend() {

        if (!legendSwap) return;

        if (algoSelect.value === "MergeSort")
            legendSwap.innerText = "Taking from Auxiliary Space";
        else
            legendSwap.innerText = "Swap";
    }


    /* request steps from backend */

    async function requestSteps() {

        const response = await fetch("/api/sort", {

            method: "POST",

            headers: { "Content-Type": "application/json" },

            body: JSON.stringify({
                algorithm: algoSelect.value,
                array: array
            })

        });

        return await response.json();
    }


    /* animate steps */

    async function animateSteps(steps) {

        for (let step of steps) {

            if (shouldReset) return;

            const bar1 = document.getElementById(`bar-${step.i}`);
            const bar2 = document.getElementById(`bar-${step.j}`);

            if (step.type === "compare") {

                bar1.style.backgroundColor = "yellow";
                bar2.style.backgroundColor = "yellow";

                await sleep(getSpeed());

                bar1.style.backgroundColor = "#87cefa";
                bar2.style.backgroundColor = "#87cefa";
            }

            if (step.type === "swap") {

                const val1 = array[step.i];
                const val2 = array[step.j];

                array[step.i] = val2;
                array[step.j] = val1;

                await updateBar(bar1, val2, "orange");
                await updateBar(bar2, val1, "orange");

                bar1.style.backgroundColor = "#87cefa";
                bar2.style.backgroundColor = "#87cefa";
            }

            /* merge sort overwrite support */

            if (step.type === "overwrite") {

                const bar = document.getElementById(`bar-${step.i}`);

                array[step.i] = step.value;

                await updateBar(bar, step.value, "orange");

                bar.style.backgroundColor = "#87cefa";
            }
        }
    }


    /* sort button */

    sortBtn.addEventListener("click", async () => {

        if (isSorting) return;

        isSorting = true;
        shouldReset = false;

        disableControls(true);

        const steps = await requestSteps();

        await animateSteps(steps);

        for (let i = 0; i < array.length; i++) {

            const bar = document.getElementById(`bar-${i}`);

            bar.style.backgroundColor = "#ffc0cb";

            await sleep(10);
        }

        isSorting = false;

        disableControls(false);
        updateSortedState();
    });

    /* warn user if refresh */
    window.addEventListener("beforeunload", function (e) {

        if (isSorting) {

            e.preventDefault();

            e.returnValue = "";

        }

    });

    /* new array */

    newArrayBtn.addEventListener("click", () => {

        shouldReset = true;

        generateArray();
    });


    lengthSlider.addEventListener("input", generateArray);


    /* load algorithm info and img */

    async function loadAlgorithmInfo(algo) {

        const response = await fetch(`/content/${algo}.html`);
        const html = await response.text();
        loadAlgorithmImage(algo);

        algoDescription.innerHTML = html;

        const complexityDiv = algoDescription.querySelector(".complexity-data");

        if (complexityDiv) {

            bestCase.innerText = complexityDiv.dataset.best;
            avgCase.innerText = complexityDiv.dataset.average;
            worstCase.innerText = complexityDiv.dataset.worst;

        }

        async function loadAlgorithmImage(algo) {

            const formats = ["png", "jpg", "jpeg", "webp", "gif"];

            for (let ext of formats) {

                const path = `/images/${algo}.${ext}`;

                try {

                    const res = await fetch(path, { method: "HEAD" });

                    if (res.ok) {
                        algoImage.src = path;
                        return;
                    }

                } catch { }
            }

            algoImage.src = "";
        }
    }


    algoSelect.addEventListener("change", () => {

        updateLegend();
        loadAlgorithmInfo(algoSelect.value);
    });


    /* scroll indicator */

    if (indicator) {

        indicator.addEventListener("click", function () {

            window.scrollTo({
                top: window.innerHeight,
                behavior: "smooth"
            });
        });

        window.addEventListener("scroll", function () {

            if (window.scrollY > 120)
                indicator.classList.add("scroll-hidden");
            else
                indicator.classList.remove("scroll-hidden");
        });
    }


    /* initialize */

    generateArray();
    updateLegend();
    loadAlgorithmInfo(algoSelect.value);

});