// Saves the content of a text area as a file in the browser.
function downloadText(textareaId, fileName, mimeType) {
  const text = document.getElementById(textareaId).value;
  const blob = new Blob([text], { type: mimeType || "text/plain" });
  const a = document.createElement("a");
  a.href = URL.createObjectURL(blob);
  a.download = fileName;
  a.click();
  URL.revokeObjectURL(a.href);
}

// Keep the Download button disabled while the text area is empty.
document.querySelectorAll("button[data-download-for]").forEach(button => {
  const textarea = document.getElementById(button.dataset.downloadFor);
  button.disabled = textarea.value.trim() === "";
});
