


// Other parent elements are the Header, Main Content, and Footer
// Header class: "utlity-header"
// Main Content class: "main-content"
// Footer class: "global-footer"

export function makeAllOtherElementsInert() {
    const header = document.querySelector('.utility-header');
    const mainContent = document.querySelector('.main-content');
    const footer = document.querySelector('.global-footer');

    if (header) header.inert = true;
    if (mainContent) mainContent.inert = true;
    if (footer) footer.inert = true;
}

export function makeAllOtherElementsNonInert() {
    const header = document.querySelector('.utility-header');
    const mainContent = document.querySelector('.main-content');
    const footer = document.querySelector('.global-footer');

    if (header) header.removeAttribute('inert');
    if (mainContent) mainContent.removeAttribute('inert');
    if (footer) footer.removeAttribute('inert');
}

// Close the nav menu when resizing the screen
export function handleResize(inDotNetRef) {

    var dotNetRef = inDotNetRef;    

    const mediaQuery = window.matchMedia('(min-width: 991px)'); // Adjust the width as needed, using 991px to match the ca template
    function handleMediaQueryChange(e) {
        if (e.matches) {
            // For simplicity I'll change the class here and not invoke the function in the component
            const navScrollable = document.querySelector('.nav-scrollable');
            if (navScrollable) {
                dotNetRef.invokeMethodAsync('CloseNavMenu');
            }
        }
    }
    mediaQuery.addEventListener('change', handleMediaQueryChange);
    // Cleanup function to remove the event listener when not needed
    return () => {
        mediaQuery.removeEventListener('change', handleMediaQueryChange);
    };
}



// method to detect clicks outside of the sidebar

export function handleClicksOutside(inDotNetRef, event) {

    var dotNetRef = inDotNetRef;
    const target = document.querySelector('.nav-scrollable')


    function handleClick(event) {

        if (!target) return

        if (target.classList.contains('nav-visible')) {

            const withinBoundaries = event.composedPath().includes(target)

            if (!withinBoundaries) {
                dotNetRef.invokeMethodAsync('CloseNavMenu');
            } 
        }
    }

    document.addEventListener('click', handleClick)
}



export function handleTabbingOut(inDotNetRef, event) {
    var dotNetRef = inDotNetRef;


    // tracking if Tab key is pressed
    var tabPressed = false;

    // Listen for keydown to detect if Tab key is pressed
    document.addEventListener('keydown', (event) => {
        if (event.key === 'Tab') {
            tabPressed = true;
        }
    });

    // Reset tabPressed on keyup
    document.addEventListener('keyup', (event) => {
        if (event.key === 'Tab') {
            tabPressed = false;
        }
    });


    const parent = document.querySelector('.nav-scrollable');
    // just to be safe, but this is being called after render from blazor so these elements should be there
    if (!parent) return;

    const lastNavItem = parent.lastElementChild;
    if (!lastNavItem) return;

    const lastNavLink = lastNavItem.querySelector('a');
    if (!lastNavLink) return;

    function handleFocusOut(event) {

        if (tabPressed) {
            dotNetRef.invokeMethodAsync('CloseNavMenu');
        }
    }

    lastNavLink.addEventListener('focusout', handleFocusOut);
}
