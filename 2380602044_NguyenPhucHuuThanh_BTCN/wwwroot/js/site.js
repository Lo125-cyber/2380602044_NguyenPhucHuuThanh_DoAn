// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

(function () {
    let searchableId = 0;

    function normalizeText(value) {
        return (value || "")
            .toString()
            .trim()
            .toLowerCase();
    }

    function escapeHtmlAttribute(value) {
        return (value || "")
            .toString()
            .replace(/&/g, "&amp;")
            .replace(/"/g, "&quot;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;");
    }

    function fillSuggestions(datalist, items, labelFn, keyword) {
        const normalizedKeyword = normalizeText(keyword);
        const filtered = normalizedKeyword
            ? items.filter(item => normalizeText(labelFn(item)).includes(normalizedKeyword))
            : items;

        datalist.innerHTML = filtered
            .slice(0, 20)
            .map(item => `<option value="${escapeHtmlAttribute(labelFn(item))}"></option>`)
            .join("");
    }

    function bindSearchable(hiddenInput, textInput, datalist, items, options) {
        if (!hiddenInput || !textInput || !datalist || !Array.isArray(items) || hiddenInput.dataset.searchableBound === "true") {
            return;
        }

        const settings = options || {};
        const valueFn = settings.valueFn || (item => item.value ?? item.id ?? "");
        const labelFn = settings.labelFn || (item => item.text ?? item.label ?? item.name ?? "");
        const onSelect = settings.onSelect || null;

        function setValueByItem(item) {
            hiddenInput.value = valueFn(item);
            textInput.value = labelFn(item);
            hiddenInput.dispatchEvent(new Event("change", { bubbles: true }));

            if (typeof onSelect === "function") {
                onSelect(item);
            }
        }

        function findByLabel(label) {
            const normalizedLabel = normalizeText(label);
            return items.find(item => normalizeText(labelFn(item)) === normalizedLabel) || null;
        }

        function findByValue(value) {
            return items.find(item => String(valueFn(item)) === String(value)) || null;
        }

        function syncFromText() {
            const rawText = textInput.value.trim();

            if (!rawText) {
                hiddenInput.value = "";
                return;
            }

            const matchedItem = findByLabel(rawText);
            if (matchedItem) {
                setValueByItem(matchedItem);
            } else {
                hiddenInput.value = "";
            }
        }

        const selectedItem = hiddenInput.value ? findByValue(hiddenInput.value) : null;
        if (selectedItem && !textInput.value) {
            textInput.value = labelFn(selectedItem);
        }

        fillSuggestions(datalist, items, labelFn, textInput.value);

        textInput.addEventListener("input", function () {
            fillSuggestions(datalist, items, labelFn, textInput.value);

            const matchedItem = findByLabel(textInput.value);
            if (matchedItem) {
                hiddenInput.value = valueFn(matchedItem);
                if (typeof onSelect === "function") {
                    onSelect(matchedItem);
                }
            } else if (!textInput.value.trim()) {
                hiddenInput.value = "";
            }
        });

        textInput.addEventListener("change", syncFromText);
        textInput.addEventListener("blur", syncFromText);

        hiddenInput.dataset.searchableBound = "true";
    }

    function enhanceSelect(select) {
        if (!select || select.dataset.searchableEnhanced === "true") {
            return;
        }

        const items = Array.from(select.options)
            .filter(option => option.value)
            .map(option => ({
                value: option.value,
                text: option.textContent.trim()
            }));

        if (!items.length) {
            return;
        }

        searchableId += 1;

        const wrapper = document.createElement("div");
        wrapper.className = "searchable-select-shell";

        const input = document.createElement("input");
        input.type = "text";
        input.className = "form-control searchable-select-input";
        input.setAttribute("list", `searchable-list-${searchableId}`);
        input.setAttribute("autocomplete", "off");
        input.placeholder = select.dataset.placeholder || "-- Gõ để chọn --";

        const datalist = document.createElement("datalist");
        datalist.id = `searchable-list-${searchableId}`;

        select.classList.add("searchable-select-hidden");
        select.after(wrapper);
        wrapper.appendChild(input);
        wrapper.appendChild(datalist);

        bindSearchable(select, input, datalist, items);
        select.dataset.searchableEnhanced = "true";
    }

    function enhanceSelects(root) {
        (root || document)
            .querySelectorAll(".js-searchable-select")
            .forEach(enhanceSelect);
    }

    window.WmsSearchable = {
        bindSearchable,
        enhanceSelect,
        enhanceSelects
    };

    document.addEventListener("DOMContentLoaded", function () {
        enhanceSelects(document);
    });
})();
