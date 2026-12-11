// This is a JavaScript module that is loaded on demand. It can export any number of
// functions, and may import other JavaScript modules if required.

export function showPrompt(message) {
  return prompt(message, 'Type anything here');
}

export function throwError() {
    throw new Error("An error occurred in the JavaScript module");
}

export function getBrowserInfo() {
    return `Browser: ${navigator.userAgent}`;
}
