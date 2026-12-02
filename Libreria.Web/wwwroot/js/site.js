const modal = document.getElementById("modal");
const contenidoModal = document.getElementById("modal-contenido");
const confirmacion = document.getElementById("confirmacion");
const formConfirmacion = document.getElementById("form-confirmacion");

const encabezados = { "X-Requested-With": "XMLHttpRequest" };

async function procesarRespuesta(respuesta) {
  if (respuesta.status === 401) {
    location.href = "/Cuenta/Login";
    return;
  }
  if (respuesta.redirected) {
    location.href = respuesta.url;
    return;
  }
  if ((respuesta.headers.get("Content-Type") || "").includes("application/json")) {
    location.reload();
    return;
  }
  if (!respuesta.ok) {
    contenidoModal.innerHTML = `<div class="formulario"><h2>Error</h2><p class="error">No se pudo completar la operación (${respuesta.status}).</p>
      <div class="acciones-form"><button type="button" data-cerrar>Cerrar</button></div></div>`;
  } else {
    contenidoModal.innerHTML = await respuesta.text();
  }
  if (!modal.open) modal.showModal();
  contenidoModal.querySelector(".input-validation-error, input:not([type=hidden]), select")?.focus();
}

async function abrirFormulario(url) {
  await procesarRespuesta(await fetch(url, { headers: encabezados }));
}

async function enviarFormulario(formulario) {
  const boton = formulario.querySelector("[type=submit]");
  if (boton) boton.disabled = true;
  try {
    await procesarRespuesta(await fetch(formulario.action, {
      method: "POST",
      headers: encabezados,
      body: new FormData(formulario)
    }));
  } finally {
    if (boton) boton.disabled = false;
  }
}

function abrirConfirmacion(elemento) {
  document.getElementById("texto-confirmacion").textContent = elemento.dataset.confirmar;
  document.getElementById("boton-confirmacion").textContent = elemento.dataset.boton || "Aceptar";
  formConfirmacion.action = elemento.dataset.url;
  confirmacion.showModal();
}

document.addEventListener("click", (evento) => {
  const abrir = evento.target.closest("[data-modal]");
  if (abrir) {
    evento.preventDefault();
    abrirFormulario(abrir.getAttribute("href"));
    return;
  }

  const confirmar = evento.target.closest("[data-confirmar]");
  if (confirmar) {
    evento.preventDefault();
    abrirConfirmacion(confirmar);
    return;
  }

  const cerrar = evento.target.closest("[data-cerrar]");
  if (cerrar) {
    cerrar.closest("dialog")?.close();
    return;
  }

  if (evento.target instanceof HTMLDialogElement) evento.target.close();
});

contenidoModal.addEventListener("submit", (evento) => {
  evento.preventDefault();
  enviarFormulario(evento.target);
});
