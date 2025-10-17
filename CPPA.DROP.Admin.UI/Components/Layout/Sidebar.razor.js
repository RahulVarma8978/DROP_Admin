/**
 * Makes all other main layout elements (header, main content, footer) inert, disabling interaction for accessibility purposes.
 * Elements affected:
 *  - Header: class "utility-header"
 *  - Main Content: class "main-content"
 *  - Footer: class "global-footer"
 */
export function makeAllOtherElementsInert() {
    const header = document.querySelector('.utility-header');
    const mainContent = document.querySelector('.main-content');
    const footer = document.querySelector('.global-footer');

    if (header) header.inert = true;
    if (mainContent) mainContent.inert = true;
    if (footer) footer.inert = true;
}

/**
 * Removes inert attribute from all other main layout elements, restoring their interactivity.
 * Elements affected:
 *  - Header: class "utility-header"
 *  - Main Content: class "main-content"
 *  - Footer: class "global-footer"
 */
export function makeAllOtherElementsNonInert() {
    const header = document.querySelector('.utility-header');
    const mainContent = document.querySelector('.main-content');
    const footer = document.querySelector('.global-footer');

    if (header) header.removeAttribute('inert');
    if (mainContent) mainContent.removeAttribute('inert');
    if (footer) footer.removeAttribute('inert');
}

/**
 * Handles closing the navigation menu when the screen is resized above a certain breakpoint.
 * Registers a media query listener for min-width: 991px.
 * If triggered, invokes the .NET method 'CloseNavMenu' via the provided reference.
 * @param {any} inDotNetRef - Reference to the .NET object for invoking methods.
 */
export function handleResize(inDotNetRef) {

    var dotNetRef = inDotNetRef;    

    const mediaQuery = window.matchMedia('(min-width: 991px)'); // Adjust the width as needed, using 991px to match the ca template
    function handleMediaQueryChange(e) {
        if (e.matches) {
            // For simplicity I'll change the class here and not invoke the function in the component
            const navScrollable = document.querySelector('.nav-scrollable');
            if (navScrollable) {
                dotNetRef.invokeMethodAsync('CloseNavMenu', true);
            }
        }
    }
    mediaQuery.addEventListener('change', handleMediaQueryChange);
}

/**
 * Detects clicks outside of the sidebar navigation.
 * If the sidebar is visible and a click occurs outside its boundaries, invokes the .NET method 'CloseNavMenu'.
 * @param {any} inDotNetRef - Reference to the .NET object for invoking methods.
 * @param {Event} event - The event object (not used in this implementation).
 */
export function handleClicksOutside(inDotNetRef, event) {

    var dotNetRef = inDotNetRef;
    const target = document.querySelector('.nav-scrollable')

    function handleClick(event) {

        if (!target) return

        if (target.classList.contains('nav-visible')) {

            const withinBoundaries = event.composedPath().includes(target)

            if (!withinBoundaries) {
                dotNetRef.invokeMethodAsync('CloseNavMenu', true);
            } 
        }
    }

    document.addEventListener('click', handleClick)
}

/**
 * Handles closing the navigation menu when tabbing out of the last navigation link in the sidebar.
 * Tracks Tab key presses and listens for focusout events on the last navigation link.
 * If Tab is pressed and focus leaves the last link, invokes the .NET method 'CloseNavMenu'.
 * @param {any} inDotNetRef - Reference to the .NET object for invoking methods.
 * @param {Event} event - The event object (not used in this implementation).
 */
export function handleTabbingOut(inDotNetRef, event) {
    var dotNetRef = inDotNetRef;

    const parent = document.querySelector('.nav-list');
    // just to be safe, but this is being called after render from blazor so these elements should be there
    if (!parent) return;

    const lastNavItem = parent.lastElementChild;
    if (!lastNavItem) return;

    const openButton = document.querySelector('.navbar-toggler');
    if (!openButton) return;


    // tracking if Tab key is pressed
    var tabPressed = false;

    // Listen for keydown to detect if Tab key is pressed
    document.addEventListener('keydown', (event) => {
        if (event.key === 'Tab') {
            tabPressed = true;

            if (window.outerWidth <= 991 && document.activeElement.isSameNode(lastNavItem.lastElementChild)) {
                event.preventDefault();
                openButton.focus();
            }
        }
    });

    // Reset tabPressed on keyup
    document.addEventListener('keyup', (event) => {
        if (event.key === 'Tab') {
            tabPressed = false;
        }
    });


    function handleFocusOut(event) {

        if (tabPressed) {
            dotNetRef.invokeMethodAsync('CloseNavMenu', true);
        }
    }

    lastNavItem.addEventListener('focusout', handleFocusOut);
}
