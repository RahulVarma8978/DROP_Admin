window.cagovTabsInit = () => {
    const allTabs = document.querySelectorAll(".tabs");
    allTabs.forEach(tabbed => {
        const tablist = tabbed.querySelector("ul");
        if (!tablist) return;
        const tabs = tablist.querySelectorAll("a");
        const panels = tabbed.querySelectorAll('[id^="section"]');

        const switchTab = (oldTab, newTab) => {
            newTab.focus();
            newTab.removeAttribute("tabindex");
            newTab.setAttribute("aria-selected", "true");
            oldTab.removeAttribute("aria-selected");
            oldTab.setAttribute("tabindex", "-1");
            const index = Array.prototype.indexOf.call(tabs, newTab);
            const oldIndex = Array.prototype.indexOf.call(tabs, oldTab);
            panels[oldIndex].hidden = true;
            panels[index].hidden = false;
        };

        tablist.setAttribute("role", "tablist");

        tabs.forEach((tab, i) => {
            tab.setAttribute("role", "tab");
            tab.setAttribute("tabindex", "-1");
            tab.parentNode.setAttribute("role", "presentation");

            tab.addEventListener("click", e => {
                e.preventDefault();
                const currentTab = tablist.querySelector("[aria-selected]");
                if (currentTab && e.currentTarget !== currentTab) {
                    switchTab(currentTab, e.currentTarget);
                }
            });

            tab.addEventListener("keydown", e => {
                const index = Array.prototype.indexOf.call(tabs, e.currentTarget);
                const dir = ["ArrowLeft", "Left"].includes(e.key) ? index - 1 :
                    (["ArrowRight", "Right"].includes(e.key) ? index + 1 :
                        (["ArrowDown", "Down"].includes(e.key) ? "down" : null));
                if (dir !== null) {
                    e.preventDefault();
                    dir === "down" ? panels[i].focus()
                        : tabs[dir] ? switchTab(e.currentTarget, tabs[dir]) : void 0;
                }
            });
        });

        panels.forEach((panel, i) => {
            panel.setAttribute("role", "tabpanel");
            panel.setAttribute("tabindex", "-1");
            panel.setAttribute("aria-label", tabs[i].innerText);
            panel.hidden = true;
        });

        tabs[0].removeAttribute("tabindex");
        tabs[0].setAttribute("aria-selected", "true");
        panels[0].hidden = false;
    });
};
