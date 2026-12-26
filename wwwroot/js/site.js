document.addEventListener("DOMContentLoaded", function () {

    const operation = Object.freeze({
        compare: "compare",
        swap: "swap",
        overwrite: "overwrite"
    });

    let array = [];
    let isSorting = false;
    let isPaused = false;
    let resumeSorting = null;
    let sortController = null;
    let sortTask = null;

    const arrayContainer = document.getElementById("arrayContainer");
    const navbar = document.querySelector(".navbar");
    const legend = document.querySelector(".legend");

    function updateLayoutHeights() {
        document.body.style.setProperty("--navbar-height", `${navbar.offsetHeight}px`);
        document.body.style.setProperty("--legend-height", `${legend.offsetHeight}px`);
    }

    updateLayoutHeights();
    if (typeof ResizeObserver !== "undefined") {
        const layoutObserver = new ResizeObserver(updateLayoutHeights);
        layoutObserver.observe(navbar);
        layoutObserver.observe(legend);
    } else {
        window.addEventListener("resize", updateLayoutHeights);
    }

    const lengthSlider = document.getElementById("lengthSlider");
    const speedSlider = document.getElementById("speedSlider");
    const sortBtn = document.getElementById("sortBtn");
    const newArrayBtn = document.getElementById("newArrayBtn");
    const algoSelect = document.getElementById("algoSelect");
    const sortError = document.getElementById("sortError");
    const legendSwap = document.getElementById("swapLegendText");
    const indicator = document.getElementById("scrollIndicator");

    const algoDescription = document.getElementById("algoDescription");
    const bestCase = document.getElementById("bestCase");
    const avgCase = document.getElementById("avgCase");
    const worstCase = document.getElementById("worstCase");
    const algoImage = document.getElementById("algoImage");
    const algoImageError = document.getElementById("algoImageError");

    function sleep(ms) {
        return new Promise(resolve => setTimeout(resolve, ms));
    }

    async function waitWhilePaused(signal) {
        while (isPaused && !signal.aborted) {
            await new Promise(resolve => { resumeSorting = resolve; });
        }
        signal.throwIfAborted();
    }

    function updatePlaybackControls() {
        sortBtn.textContent = isSorting ? (isPaused ? "RESUME" : "PAUSE") : "SORT";
        sortBtn.disabled = false;
        newArrayBtn.disabled = isSorting && !isPaused;
        lengthSlider.disabled = isSorting;
        algoSelect.disabled = isSorting;
        if (!isSorting) updateSortedState();
    }

    function getSpeed() {

        const val = parseInt(speedSlider.value);

        return Math.floor(
            250 - ((val - 80) / (600 - 80)) * 245
        );
    }

    function setBarHeight(bar, value) {
        bar.style.height = `min(${value * 5.5}px, ${value / 99 * 100}%)`;
    }

    async function updateBar(bar, value, color = null) {

        setBarHeight(bar, value);

        const label = bar.querySelector(".bar-number");

        if (label) label.innerText = value;

        if (color) bar.style.backgroundColor = color;

        await sleep(getSpeed());
    }

    function updateSliderProgress(slider) {
        const percent = (slider.value - slider.min) / (slider.max - slider.min) * 100;
        slider.style.setProperty("--progress", percent + "%");
    }

    document.querySelectorAll("input[type=range]").forEach(slider => {
        updateSliderProgress(slider);
        slider.addEventListener("input", () => updateSliderProgress(slider));
    });

    function updateBarLabels() {
        const bars = arrayContainer.querySelectorAll(".bar");
        if (!bars.length) return;
        const showLabels = bars[0].getBoundingClientRect().width >= 18;
        bars.forEach(bar => {
            bar.querySelector(".bar-number").style.display = showLabels ? "" : "none";
        });
    }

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
            setBarHeight(bar, value);

            const number = document.createElement("div");
            number.classList.add("bar-number");
            number.innerText = value;

            bar.appendChild(number);
            arrayContainer.appendChild(bar);
        }

        updateBarLabels();
        updateSortedState();
    }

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

    function updateLegend() {

        if (!legendSwap) return;

        if (algoSelect.value === "MergeSort")
            legendSwap.innerText = "Taking from Auxiliary Space";
        else
            legendSwap.innerText = "Swap";

        updateLayoutHeights();
    }

    async function* requestSteps(signal) {

        const response = await fetch("/api/sort", {

            method: "POST",
            signal: signal,

            headers: { "Content-Type": "application/json" },

            body: JSON.stringify({
                algorithm: algoSelect.value,
                array: array
            })

        });

        if (!response.ok) {
            throw new Error("Unable to start sorting.");
        }

        if (!response.body) throw new Error("Streaming is unavailable.");

        const reader = response.body.getReader();
        const decoder = new TextDecoder();
        let buffer = "";
        let complete = false;
        try {
            while (true) {
                const { value, done } = await reader.read();
                buffer += decoder.decode(value, { stream: !done });
                let newline;
                while ((newline = buffer.indexOf("\n")) !== -1) {
                    const line = buffer.slice(0, newline);
                    buffer = buffer.slice(newline + 1);
                    if (!line.trim()) continue;
                    const item = JSON.parse(line);
                    if (item.complete === true) {
                        complete = true;
                    } else {
                        if (complete) throw new Error("Invalid sorting stream.");
                        yield item;
                    }
                }
                if (done) break;
            }
            if (!complete || buffer.trim()) throw new Error("Sorting stream was interrupted.");
        } finally {
            await reader.cancel();
            reader.releaseLock();
        }
    }

    async function animateSteps(steps, signal) {

        for await (const step of steps) {

            await waitWhilePaused(signal);

            const bar1 = document.getElementById(`bar-${step.i}`);
            const bar2 = document.getElementById(`bar-${step.j}`);

            if (step.type === operation.compare) {

                bar1.style.backgroundColor = "yellow";
                bar2.style.backgroundColor = "yellow";

                await sleep(getSpeed());

                bar1.style.backgroundColor = "#87cefa";
                bar2.style.backgroundColor = "#87cefa";
            }

            if (step.type === operation.swap) {

                const val1 = array[step.i];
                const val2 = array[step.j];

                array[step.i] = val2;
                array[step.j] = val1;

                await updateBar(bar1, val2, "orange");
                await updateBar(bar2, val1, "orange");

                bar1.style.backgroundColor = "#87cefa";
                bar2.style.backgroundColor = "#87cefa";
            }

            if (step.type === operation.overwrite) {

                const bar = document.getElementById(`bar-${step.i}`);

                array[step.i] = step.value;

                await updateBar(bar, step.value, "orange");

                bar.style.backgroundColor = "#87cefa";
            }
        }
    }

    async function runSort(controller) {
        isSorting = true;
        isPaused = false;
        sortError.hidden = true;
        sortError.textContent = "";
        updatePlaybackControls();

        try {
            await animateSteps(requestSteps(controller.signal), controller.signal);

            for (let i = 0; i < array.length; i++) {
                await waitWhilePaused(controller.signal);

                const bar = document.getElementById(`bar-${i}`);

                bar.style.backgroundColor = "#ffc0cb";

                await sleep(10);
            }

        } catch {
            if (!controller.signal.aborted) {
                generateArray();
                sortError.textContent = "Sorting was interrupted. A new array is ready; please try again.";
                sortError.hidden = false;
            }
        } finally {
            isSorting = false;
            isPaused = false;
            resumeSorting = null;
            sortController = null;
            updatePlaybackControls();
        }
    }

    sortBtn.addEventListener("click", async () => {
        if (isSorting) {
            isPaused = !isPaused;
            updatePlaybackControls();
            if (!isPaused && resumeSorting) {
                const resume = resumeSorting;
                resumeSorting = null;
                resume();
            }
            return;
        }

        sortController = new AbortController();
        sortTask = runSort(sortController);
        await sortTask;
        sortTask = null;
    });

    window.addEventListener("beforeunload", function (e) {

        if (isSorting) {

            e.preventDefault();

            e.returnValue = "";

        }

    });

    async function cancelSort() {
        if (isSorting) {
            newArrayBtn.disabled = true;
            sortBtn.disabled = true;
            sortController.abort();
            if (resumeSorting) {
                const resume = resumeSorting;
                resumeSorting = null;
                resume();
            }
            await sortTask;
        }
    }

    newArrayBtn.addEventListener("click", async () => {
        await cancelSort();
        sortError.hidden = true;

        generateArray();
    });

    lengthSlider.addEventListener("input", generateArray);

    async function updateArrayLimit() {
        const min = window.innerWidth <= 600 ? 5 : window.innerWidth <= 1024 ? 8 : 10;
        const max = window.innerWidth <= 600 ? 30 : window.innerWidth <= 1024 ? 60 : 100;
        lengthSlider.min = min;
        lengthSlider.max = max;
        if (Number(lengthSlider.value) < min) lengthSlider.value = min;
        if (Number(lengthSlider.value) > max) lengthSlider.value = max;
        updateSliderProgress(lengthSlider);

        if (array.length && (array.length < min || array.length > max)) {
            await cancelSort();
            generateArray();
        } else {
            updateBarLabels();
        }
    }

    window.addEventListener("resize", updateArrayLimit);

    const algorithmImages = {
        QuickSort: "QuickSort.jpg",
        BubbleSort: "BubbleSort.jpg",
        MergeSort: "MergeSort.png",
        SelectionSort: "SelectionSort.png",
        InsertionSort: "InsertionSort.png"
    };
    let infoRequestId = 0;

    algoImage.addEventListener("load", () => {
        algoImage.hidden = false;
        algoImageError.hidden = true;
    });
    algoImage.addEventListener("error", () => {
        algoImage.hidden = true;
        algoImageError.hidden = false;
    });

    async function loadAlgorithmInfo(algo) {
        const requestId = ++infoRequestId;
        algoImage.hidden = true;
        algoImageError.hidden = true;
        algoImage.src = `/images/${algorithmImages[algo]}`;
        algoDescription.textContent = "Loading algorithm information...";
        bestCase.textContent = avgCase.textContent = worstCase.textContent = "—";

        try {
            const response = await fetch(`/content/${algo}.html`);
            if (!response.ok) throw new Error("Algorithm information unavailable.");
            const html = await response.text();
            if (requestId !== infoRequestId) return;

            algoDescription.innerHTML = html;
            const complexityDiv = algoDescription.querySelector(".complexity-data");
            if (complexityDiv) {
                bestCase.textContent = complexityDiv.dataset.best || "—";
                avgCase.textContent = complexityDiv.dataset.average || "—";
                worstCase.textContent = complexityDiv.dataset.worst || "—";
            }
        } catch {
            if (requestId === infoRequestId) {
                algoDescription.textContent = "Algorithm information is unavailable. Please try again later.";
            }
        }
    }

    algoSelect.addEventListener("change", () => {

        updateLegend();
        loadAlgorithmInfo(algoSelect.value);
    });

    if (indicator) {

        indicator.addEventListener("click", function () {

            document.querySelector(".extra-section").scrollIntoView({
                behavior: "smooth",
                block: "start"
            });
        });

        window.addEventListener("scroll", function () {

            if (window.scrollY > 120)
                indicator.classList.add("scroll-hidden");
            else
                indicator.classList.remove("scroll-hidden");
        });
    }

    updateArrayLimit();
    const initialProgress = 0.2;
    const minLength = Number(lengthSlider.min);
    lengthSlider.value = Math.round(minLength + (Number(lengthSlider.max) - minLength) * initialProgress);
    updateSliderProgress(lengthSlider);
    generateArray();
    updateLegend();
    loadAlgorithmInfo(algoSelect.value);

});
