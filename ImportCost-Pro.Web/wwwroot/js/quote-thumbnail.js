/* Product photo selection is distinct from OCR. Only a user-selected, re-encoded raster is sent on save. */
(() => {
  const input = document.querySelector('#thumbnail-file');
  if (!input) return;
  const preview = document.querySelector('#thumbnail-preview');
  const placeholder = document.querySelector('#thumbnail-placeholder');
  const status = document.querySelector('#thumbnail-status');
  const clear = document.querySelector('#thumbnail-clear');
  const reuse = document.querySelector('#thumbnail-reuse');
  const shared = window.QuoteThumbnail = {blob:null,pending:false};
  let revision=0, objectUrl=null;
  function reset() {
    shared.blob=null;
    if(objectUrl)URL.revokeObjectURL(objectUrl);
    objectUrl=null;preview.removeAttribute('src');preview.hidden=true;placeholder.removeAttribute("hidden");clear.hidden=true;
  }
  function show(blob,message) {
    reset();shared.blob=blob;objectUrl=URL.createObjectURL(blob);
    preview.src=objectUrl;preview.hidden=false;placeholder.setAttribute("hidden","");clear.hidden=false;status.textContent=message;
  }
  async function prepare(file) {
    const seq=++revision;reset();shared.pending=true;
    status.textContent='Preparando foto localmente…';
    try {
      if(!file || !['image/jpeg','image/png','image/webp'].includes(file.type) || file.size>8*1024*1024 || !file.size)throw Error();
      const image=await createImageBitmap(file);
      let blob;
      try {
        if(!image.width || !image.height || image.width>8192 || image.height>8192 || image.width*image.height>24000000)throw Error();
        const scale=Math.min(1,240/Math.max(image.width,image.height));
        const canvas=document.createElement('canvas');
        canvas.width=Math.max(1,Math.round(image.width*scale));canvas.height=Math.max(1,Math.round(image.height*scale));
        const ctx=canvas.getContext('2d',{alpha:false});
        ctx.fillStyle='#ffffff';ctx.fillRect(0,0,canvas.width,canvas.height);ctx.drawImage(image,0,0,canvas.width,canvas.height);
        blob=await new Promise(resolve=>canvas.toBlob(resolve,'image/png'));
      } finally {image.close();}
      if(!blob || blob.size>256*1024)throw Error();
      if(seq===revision)show(blob,'Foto preparada. Puedes quitarla antes de guardar.');
    } catch {
      if(seq===revision){reset();input.value='';status.textContent='No se pudo preparar la foto. Prueba con una imagen JPG, PNG o WebP más pequeña.';}
    } finally {if(seq===revision)shared.pending=false;}
  }
  input.addEventListener('change',()=>{if(input.files?.[0])prepare(input.files[0]);});
  clear.addEventListener('click',()=>{revision++;shared.pending=false;reset();input.value='';status.textContent='Foto eliminada de esta cotización.';});
  reuse?.addEventListener('click',async()=>{
    const seq=++revision;reset();shared.pending=true;input.value='';status.textContent='Recuperando tu foto privada…';
    try {
      const response=await fetch(reuse.dataset.source,{credentials:'same-origin',cache:'no-store',redirect:'error'});
      if(!response.ok || response.headers.get('content-type')!=='image/png')throw Error();
      const blob=await response.blob();if(blob.size>256*1024||!blob.size)throw Error();
      if(seq===revision)show(blob,'Foto guardada seleccionada. Puedes quitarla antes de guardar.');
    }catch{if(seq===revision)status.textContent='No se pudo recuperar la foto. Puedes elegir otra.';}
    finally{if(seq===revision)shared.pending=false;}
  });
})();
