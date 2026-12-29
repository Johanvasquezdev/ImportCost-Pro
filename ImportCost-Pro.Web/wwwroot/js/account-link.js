/* Keep email tokens out of URLs sent to the app, logs and referral headers. */
(() => {
  const form=document.querySelector('[data-account-link]');
  if(!form)return;
  const hash=new URLSearchParams(location.hash.slice(1));
  const id=form.querySelector('[name="Id"]'),token=form.querySelector('[name="Token"]');
  if(hash.has('id')&&hash.has('token')){
    id.value=hash.get('id');token.value=hash.get('token');
    history.replaceState(null,'',location.pathname);
  }
  const valid=/^[0-9a-f-]{36}$/i.test(id.value)&&id.value!=='00000000-0000-0000-0000-000000000000'&&/^[A-Za-z0-9_-]{1,2048}$/.test(token.value);
  form.querySelector('[type="submit"]').disabled=!valid;
  form.querySelector('[data-link-status]').textContent=valid?'Enlace preparado. Continúa para completar la solicitud.':'Abre el enlace enviado a tu correo o solicita uno nuevo.';
})();
