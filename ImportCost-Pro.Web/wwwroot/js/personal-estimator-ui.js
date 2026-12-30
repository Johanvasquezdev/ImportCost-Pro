(function () {
    "use strict";
    const root = document.querySelector('.personal-import');
    if (!root) return;
    const core = window.PersonalEstimator;
    const $ = id => document.getElementById(id);
    const num = id => $(id).value.trim() === "" ? null : Number($(id).value);
    const status = text => $("source-status").textContent = text;
    const codes = "AD AE AF AG AI AL AM AO AQ AR AS AT AU AW AX AZ BA BB BD BE BF BG BH BI BJ BL BM BN BO BQ BR BS BT BV BW BY BZ CA CC CD CF CG CH CI CK CL CM CN CO CR CU CV CW CX CY CZ DE DJ DK DM DO DZ EC EE EG EH ER ES ET FI FJ FK FM FO FR GA GB GD GE GF GG GH GI GL GM GN GP GQ GR GS GT GU GW GY HK HM HN HR HT HU ID IE IL IM IN IO IQ IR IS IT JE JM JO JP KE KG KH KI KM KN KP KR KW KY KZ LA LB LC LI LK LR LS LT LU LV LY MA MC MD ME MF MG MH MK ML MM MN MO MP MQ MR MS MT MU MV MW MX MY MZ NA NC NE NF NG NI NL NO NP NR NU NZ OM PA PE PF PG PH PK PL PM PN PR PS PT PW PY QA RE RO RS RU RW SA SB SC SD SE SG SH SI SJ SK SL SM SN SO SR SS ST SV SX SY SZ TC TD TF TG TH TJ TK TL TM TN TO TR TT TV TW TZ UA UG UM US UY UZ VA VC VE VG VI VN VU WF WS YE YT ZA ZM ZW".split(" ");
    const display = new Intl.DisplayNames(["es"], {type:"region"});
    for (const code of codes.sort((a,b)=>display.of(a).localeCompare(display.of(b),"es"))) {
        for (const id of ["origin","destination"]) $(id).append(new Option(display.of(code),code));
    }
    $("destination").value = "DO";
    const currencies = typeof Intl.supportedValuesOf === "function" ? Intl.supportedValuesOf("currency") : ["USD","DOP","CRC","EUR","GBP","MXN","CAD"];
    const currencyNames = new Intl.DisplayNames(["es"], {type:"currency"});
    for (const id of ["purchase-currency","destination-currency"]) {
        $(id).append(new Option("Confirmar moneda",""));
        for (const code of currencies) $(id).append(new Option(code+" · "+currencyNames.of(code),code));
    }
    $("purchase-currency").value = "USD";
    $("destination-currency").value = "DOP";
    const commonLocal = {DO:"DOP",CR:"CRC",US:"USD",MX:"MXN",CA:"CAD",GB:"GBP",ES:"EUR",DE:"EUR",FR:"EUR",JP:"JPY",BR:"BRL",CO:"COP",AR:"ARS",CL:"CLP",PE:"PEN"};
    const sourceLinks = {
        DO:{url:"https://www.bancentral.gov.do/a/CustomView/2538-mercado-cambiario",label:"Banco Central de la República Dominicana"},
        CR:{url:"https://sdd.bccr.fi.cr/es/IndicadoresEconomicos/Inicio/Submenu/5",label:"Banco Central de Costa Rica"}
    };
    let fxCandidate=null, fxRequest=0, fxBusy=false, rdApplied=false;
    function fxLink(source) {
        const link=$("fx-source");
        link.hidden=!source;
        if(source){link.href=source.url;link.textContent=source.label;}
    }
    function fxReset() {
        fxCandidate=null;fxRequest++;
        $("fx-use").hidden=true;
        const codes=[$("purchase-currency").value,$("destination-currency").value];
        fxLink(codes.includes("DOP")?sourceLinks.DO:codes.includes("CRC")?sourceLinks.CR:null);
        $("fx-status").textContent="Consulta una referencia fechada o confirma la tasa real de tu banco.";
    }
    $("fx-lookup").addEventListener("click",async()=>{
        const from=$("purchase-currency").value,to=$("destination-currency").value;
        fxReset();const request=fxRequest;
        if(!from||!to||from===to||fxBusy)return;
        fxBusy=true;$("fx-lookup").disabled=true;$("fx-status").textContent="Consultando referencia oficial…";
        try {
            const query=new URLSearchParams({from,to});
            const res=await fetch(root.dataset.fxUrl+"?"+query,{credentials:"same-origin",cache:"no-store"});
            const data=await res.json();
            if(request!==fxRequest)return;
            if(!res.ok){$("fx-status").textContent=data.message||"No hay referencia; introduce la tasa manualmente.";return;}
            if(data.from!==from||data.to!==to||!Number.isFinite(data.rate)||data.rate<=0||!/^\d{4}-\d{2}-\d{2}$/.test(data.date))throw Error("Invalid reference");
            const allowedSources=[sourceLinks.DO.url,sourceLinks.CR.url,"https://www.ecb.europa.eu/stats/policy_and_exchange_rates/euro_reference_exchange_rates/html/index.en.html"];
            if(!allowedSources.includes(data.source))throw Error("Unrecognized source");
            fxCandidate=data;
            fxLink({url:data.source,label:data.authority+" · fuente oficial"});
            $("fx-status").textContent=data.rate+" "+to+" por 1 "+from+" · "+data.date+". Referencia informativa; no es cotización de tu banco ni tipo de cambio aduanero.";
            $("fx-use").hidden=false;
        }catch{if(request===fxRequest)$("fx-status").textContent="No se pudo consultar una referencia; usa la tasa cotizada por tu banco.";}
        finally{fxBusy=false;refresh();}
    });
    $("fx-use").addEventListener("click",()=>{
        if(!fxCandidate||fxCandidate.from!==$("purchase-currency").value||fxCandidate.to!==$("destination-currency").value)return;
        $("exchange").value=fxCandidate.rate;
        $("fx-status").textContent="Referencia del "+fxCandidate.date+" aplicada a tu estimación. Puedes reemplazarla por tu tasa real.";
        $("fx-use").hidden=true;invalidateRd();refresh();
    });
    function invalidateRd(){
        if(rdApplied){$("courier-tax").value="";rdApplied=false;}
        for(const id of ["rd-personal","rd-licensed","rd-exclusions","rd-fees"])$(id).checked=false;
        $("rd-cif").value="";
    }
    function guidance(){
        const info = $("country-guidance");
        info.replaceChildren();
        const dest = $("destination").value;
        const sources = {
            DO:["DGA: las compras personales por courier pueden tener un régimen de bajo valor sujeto a condiciones. Verifica el valor en aduana, registro, restricciones y finalidad; no se aplica una exención automática.", "https://www.aduanas.gob.do/preguntas-frecuentes/"],
            CR:["Costa Rica: verifica impuestos por clasificación arancelaria, origen, valor aduanero y permisos; no se presume una exención.", "https://www.hacienda.go.cr/docs/MH-DGA-RES-0943-2026.pdf#page=12"],
            US:["EE. UU.: CBP informa la suspensión del trato de minimis de US$800 desde el 29/08/2025 con excepciones. Confirma reglas vigentes, clasificación, origen y cargos; no se calcula una exención.", "https://www.help.cbp.gov/s/article/Article-1919?language=en_US"]
        };
        const source = sources[dest];
        info.append(document.createTextNode(source ? source[0]+" " : "No hay reglas aduaneras automáticas verificadas para este destino. Introduce una cotización de tributos de la autoridad o del transportista."));
        if (source) {
            const a = document.createElement("a"); a.href=source[1]; a.target="_blank"; a.rel="noopener noreferrer"; a.textContent="Fuente oficial (consultada 29/12/2026)"; info.append(a);
        }
        const provider=dest==="DO"?{url:"https://www.bmcargo.com/preguntas-frecuentes/como-puedo-solicitar-una-cotizacion-de-importacion-incluyendo-los-cargos-de-aduanas",name:"BMCargo (RD)",note:"Cotiza flete con peso, medidas, valor y servicio; no incluye impuestos ni gastos aduanales."}:dest==="CR"?{url:"https://www.boxcorreos.com/calcula.aspx",name:"Box Correos (Miami → Costa Rica)",note:"Cotizador de Correos de Costa Rica. Flete por peso real, incrementos de 0.5 kg; tarifas dependen de localidad y excluyen impuestos y manejo aduanal. Usa el flete cotizado, no la tarifa genérica por kg."}:null;
        $("courier-source-text").textContent=provider?provider.name+" · "+provider.note+" Fuente consultada 29/12/2026.":"Introduce una cotización manual del transportista para tu ruta.";
        const link=$("courier-source");link.hidden=!provider;
        if(provider){link.href=provider.url;link.textContent="Consultar "+provider.name;}
        const tariffLink=$("courier-tariffs");tariffLink.hidden=!provider;
        if(provider) tariffLink.href=dest==="DO"?"https://www.bmcargo.com/personal":"https://boxcorreos.com/tarifas.aspx";
        $("rd-rule").hidden=dest!=="DO";
    }
    $("destination").addEventListener("change",()=>{
        $("destination-currency").value = commonLocal[$("destination").value] || "";
        $("exchange").value = ""; fxReset(); guidance(); refresh();
    });
    for (const id of ["purchase-currency","destination-currency"]) $(id).addEventListener("change",()=>{$("exchange").value="";fxReset();refresh()});
    function format(amount) {
        try { return new Intl.NumberFormat("es",{style:"currency",currency:$("destination-currency").value,maximumFractionDigits:2}).format(amount); }
        catch { return amount.toFixed(2); }
    }
    function refresh(){
        const same = $("purchase-currency").value && $("purchase-currency").value === $("destination-currency").value;
        if (same) $("exchange").value = "1";
        $("exchange").readOnly = Boolean(same);
        $("fx-lookup").disabled=fxBusy||Boolean(same)||!$("purchase-currency").value||!$("destination-currency").value;
        if(fxCandidate&&(fxCandidate.from!==$("purchase-currency").value||fxCandidate.to!==$("destination-currency").value))fxReset();
        const rate = $("purchase-currency").value && $("destination-currency").value ? num("exchange") : null;
        const weights = core.weight(num("weight"),num("length"),num("width"),num("height"),num("divisor"));
        $("billable-weight").textContent = weights ? ("Peso a facturar estimado: "+weights.billable.toFixed(2)+" kg"+(weights.volumetric===null?" (sin dimensiones confirmadas)":" · volumétrico "+weights.volumetric.toFixed(2)+" kg")+". Consulta redondeo y divisor del courier.") : "Introduce peso y, si conoces las dimensiones, las tres medidas del empaque.";
        const quote = num("courier-quote"), perKg=num("courier-rate");
        const courierFreight = quote !== null ? quote : weights && perKg!==null ? weights.billable*perKg : null;
        const direct=core.calculate({price:num("price"),rate,freight:num("direct-freight"),fees:num("direct-fees"),duties:num("direct-tax")});
        const rule=core.rdCategoryB({destination:$("destination").value,origin:$("origin").value,cif:num("rd-cif"),
            personal:$("rd-personal").checked,licensed:$("rd-licensed").checked,exclusions:$("rd-exclusions").checked,fees:$("rd-fees").checked,
            reviewDate:"2026-12-29",now:new Date().toISOString().slice(0,10)});
        $("rd-state").textContent=rule.reason;
        $("rd-use").disabled=!rule.eligible||!core.calculate({price:num("price"),rate,freight:courierFreight,fees:num("courier-fees"),duties:0});
        const courier=core.calculate({price:num("price"),rate,freight:courierFreight,fees:num("courier-fees"),duties:num("courier-tax")});
        function render(prefix,result){
            $(prefix+"-total").textContent=result ? format(result.total ?? result.subtotal)+(result.total===null?"*":"") : "—";
            $(prefix+"-breakdown").textContent=result ? "Producto "+format(result.product)+" · Envío "+format(result.freight)+" · Otros "+format(result.fees)+(result.duties===null?" · * subtotal sin tributos": " · Tributos "+format(result.duties)) : "Completa precio, tasa, envío y comisiones.";
        }
        render("direct",direct);render("courier",courier);
        $("comparison").textContent = direct?.total!=null && courier?.total!=null ?
            (Math.abs(direct.total-courier.total)<.005?"Los escenarios tienen un costo equivalente.":(direct.total<courier.total?"Envío directo":"Courier")+" resulta "+format(Math.abs(direct.total-courier.total))+" más económico según tus datos.") :
            "La comparación final requiere ambos escenarios con tributos introducidos.";
    }
    function applyResult(data){
        const fields={name:"product-name",category:"product-category",price:"price",weightKg:"weight",lengthCm:"length",widthCm:"width",heightCm:"height"};
        let count=0;
        for(const [field,id] of Object.entries(fields)) {
            if(data[field]!==null&&data[field]!==undefined&&data[field]!==""){ $(id).value=data[field];count++;}
        }
        if(data.currency && currencies.includes(data.currency)){
            if($("purchase-currency").value!==data.currency) $("exchange").value="";
            $("purchase-currency").value=data.currency;
            count++;
        } else if(data.price!=null) {$("purchase-currency").value="";$("exchange").value="";}
        if(count){invalidateRd();fxReset();}
        refresh();
        return count;
    }
    let catalogCandidate=null;
    $("catalog-confirm").addEventListener("click",()=>{
        if(!catalogCandidate)return;applyResult(catalogCandidate);catalogCandidate=null;$("catalog-confirm").hidden=true;
        status("Datos del catálogo confirmados. Comprueba la variante y el precio en la ficha original.");
    });
    $("lookup-form").addEventListener("submit",async event=>{
        event.preventDefault();
        const button=event.currentTarget.querySelector("button");
        const url=$("product-url").value.trim();
        if(!url){status("Introduce el enlace de un producto.");return;}
        button.disabled=true;catalogCandidate=null;$("catalog-provenance").hidden=true;$("catalog-confirm").hidden=true;status("Consultando catálogo autorizado o metadatos públicos…");
        try{
            const response=await fetch(event.currentTarget.action,{method:"POST",body:new URLSearchParams(new FormData(event.currentTarget)),credentials:"same-origin"});
            if(response.status===429){status("Demasiadas consultas. Intenta más tarde o usa una captura.");return;}
            const data=await response.json();
            if(!response.ok){status(data.message||"No se pudo leer el enlace.");return;}
            $("candidate-wrap").hidden=true;
            if(data.metadata){
                const url=new URL(data.sourceUrl);
                if(url.protocol!=="https:"||!["www.amazon.com","www.ebay.com","www.aliexpress.com"].includes(url.hostname))throw Error("invalid catalog source");
                $("catalog-source").textContent=data.source+" · "+new Date(data.observedAtUtc).toLocaleString()+" · "+(data.currencyProvenance||"moneda no confirmada");
                $("catalog-link").href=url.href;
                const product=data.metadata;
                $("catalog-values").textContent=[product.name,product.price!=null?product.price+" "+(product.currency||""):"Precio no disponible",product.weightKg!=null?"Peso: "+product.weightKg+" kg":""].filter(Boolean).join(" · ");
                $("catalog-provenance").hidden=false;
                if(!data.displayOnly){catalogCandidate=product;$("catalog-confirm").hidden=false;}
                status(data.displayOnly?"Datos del catálogo para consulta; no se guardan ni se envían a IA.":"Confirma la ficha y sus datos antes de aplicarlos.");
                return;
            }
            const n=applyResult(data);
            status(n ? "Se sugirieron "+n+" campos. Confirma la variante, precio, moneda y peso del empaque." : "No se encontraron datos fiables.");
        }catch {status("No se pudo consultar la tienda. Usa una captura o introduce la información manualmente.");}
        finally{button.disabled=false;}
    });
    function parseLocal(text){
        const result=core.extractText(text), n=applyResult(result);
        $("candidate-wrap").hidden=true;
        if(result.candidates.length>1){
            const select=$("price-candidate");select.replaceChildren(new Option("Selecciona precio y moneda",""));
            result.candidates.forEach((p,i)=>select.append(new Option(p.price+" "+(p.currency||"(moneda sin confirmar)"),String(i))));
            select.onchange=()=>{if(select.value!=="")applyResult(result.candidates[Number(select.value)]);};
            $("candidate-wrap").hidden=false;
        }
        status(n||result.candidates.length?"Datos sugeridos por texto local. Verifica el precio, moneda y medidas.":"No encontré datos suficientes; completa los campos manualmente.");
    }
    $("parse-text").addEventListener("click",()=>parseLocal($("product-text").value));
    if($("ai-form")){
        let suggestions=[],busy=false;
        const labels={name:"Nombre",price:"Precio",currency:"Moneda",weightKg:"Peso del empaque (kg)",lengthCm:"Largo del empaque (cm)",widthCm:"Ancho del empaque (cm)",heightCm:"Alto del empaque (cm)"};
        async function analyze(image){
            if(busy)return;
            if(!$("ai-consent").checked){status("Confirma explícitamente el envío al proveedor de IA.");return;}
            const text=$("product-text").value.trim();
            if(image&&!$("photo").files[0]||!image&&!text){status("Selecciona una captura o pega un texto primero.");return;}
            busy=true;$("ai-text").disabled=$("ai-image").disabled=true;
            $("ai-result").hidden=$("ai-apply").hidden=true;suggestions=[];
            const data=new FormData($("ai-form"));data.set("consent","true");
            let bitmap;
            try{
                if(image){
                    const file=$("photo").files[0];
                    if(!["image/jpeg","image/png","image/webp"].includes(file.type)||file.size>8*1024*1024)throw Error("bad image");
                    bitmap=await createImageBitmap(file);
                    if(bitmap.width*bitmap.height>25e6)throw Error("bad image");
                    const canvas=document.createElement("canvas");const scale=Math.min(1,1536/Math.max(bitmap.width,bitmap.height));
                    canvas.width=Math.max(1,Math.round(bitmap.width*scale));canvas.height=Math.max(1,Math.round(bitmap.height*scale));
                    const ctx=canvas.getContext("2d",{alpha:false});ctx.fillStyle="white";ctx.fillRect(0,0,canvas.width,canvas.height);ctx.drawImage(bitmap,0,0,canvas.width,canvas.height);
                    const blob=await new Promise(resolve=>canvas.toBlob(resolve,"image/png"));
                    if(!blob||blob.size>2*1024*1024)throw Error("image too large");
                    data.set("image",blob,"product.png");
                }else data.set("text",text);
                status("Analizando datos visibles...");
                const response=await fetch($("ai-form").action,{method:"POST",body:data,credentials:"same-origin",cache:"no-store"});
                const result=await response.json().catch(()=>({}));
                if(!response.ok){status(result.message||"Extracción asistida no disponible. Usa OCR local.");return;}
                const panel=$("ai-result");panel.replaceChildren();panel.hidden=false;
                suggestions=Array.isArray(result.fields)?result.fields.filter(f=>Object.hasOwn(labels,f.field)):[];
                for(const f of suggestions){
                    const label=document.createElement("label");label.className="pi-check";
                    const input=document.createElement("input");input.type="checkbox";input.dataset.field=f.field;
                    label.append(input,document.createTextNode(labels[f.field]+": "+f.value+" · confianza "+(f.confidence==="high"?"alta":"baja")+" · evidencia: "+f.evidence));
                    panel.append(label);
                }
                $("ai-apply").hidden=!suggestions.length;
                status(suggestions.length?"Confirma las sugerencias que coincidan con la ficha. No se aplican automáticamente.":"La IA no encontró datos explícitos fiables.");
            }catch{status("No se pudo analizar. Prueba una captura más pequeña, OCR local o texto.");}
            finally{if(bitmap)bitmap.close();$("ai-consent").checked=false;busy=false;$("ai-text").disabled=$("ai-image").disabled=false;}
        }
        $("ai-image").addEventListener("click",()=>analyze(true));
        $("ai-text").addEventListener("click",()=>analyze(false));
        $("ai-apply").addEventListener("click",()=>{
            const selected={};
            for(const box of $("ai-result").querySelectorAll("input:checked")){
                const f=suggestions.find(s=>s.field===box.dataset.field);if(f)selected[f.field]=f.value;
            }
            applyResult(selected);$("ai-apply").hidden=true;status("Sugerencias confirmadas. Revisa los datos antes de guardar o cotizar.");
        });
    }
    $("photo").addEventListener("change",async () => {
        const file=$("photo").files[0]; if(!file)return;
        if(!["image/jpeg","image/png","image/webp"].includes(file.type)||file.size>8*1024*1024){status("Usa una imagen JPG, PNG o WebP de hasta 8 MB.");return;}
        if(!window.Tesseract){status("El lector OCR no está disponible. Puedes completar los campos manualmente.");return;}
        let worker,bitmap;
        $("photo").disabled=true;$("candidate-wrap").hidden=true;status("Preparando reconocimiento local…");
        try{
            bitmap=await createImageBitmap(file);
            if(bitmap.width*bitmap.height>25e6)throw Error("Image too large");
            const scale=Math.min(1,2200/Math.max(bitmap.width,bitmap.height));
            const canvas=document.createElement("canvas");canvas.width=Math.max(1,Math.round(bitmap.width*scale));canvas.height=Math.max(1,Math.round(bitmap.height*scale));
            canvas.getContext("2d").drawImage(bitmap,0,0,canvas.width,canvas.height);bitmap.close();bitmap=null;
            worker=await window.Tesseract.createWorker(["eng","spa"],1,{workerPath:"/ocr/worker.min.js",corePath:"/ocr/core",langPath:"/ocr/lang",workerBlobURL:false,logger:x=>{if(x.status==="recognizing text")status("Leyendo imagen: "+Math.round(x.progress*100)+" %");}});
            const {data}=await worker.recognize(canvas);
            const result=core.extractText(data.text);
            const n=applyResult(result);
            if(result.candidates.length>1){
                const select=$("price-candidate");select.replaceChildren(new Option("Selecciona precio y moneda",""));
                result.candidates.forEach((p,index)=>select.append(new Option(p.price+" "+(p.currency||"(moneda sin confirmar)"),String(index))));
                select.onchange=()=>{if(select.value!=="")applyResult(result.candidates[Number(select.value)]);};
                $("candidate-wrap").hidden=false;
            }
            status(n||result.candidates.length?"Datos sugeridos por OCR. Revisa precio, moneda y medidas; el texto de la imagen puede ser imperfecto.":"No encontré texto suficiente. Introduce el producto manualmente.");
        }catch{status("No se pudo leer esta imagen. Intenta una captura más clara o rellena los campos.");}
        finally{if(bitmap)bitmap.close();if(worker)await worker.terminate().catch(()=>{});$("photo").disabled=false;}
    });
    $("rd-use").addEventListener("click",()=>{
        if($("rd-use").disabled)return;
        $("courier-tax").value="0";rdApplied=true;refresh();
    });
    function onInput(event){
        const id=event.target.id;
        if(id==="courier-tax")rdApplied=false;
        if(["price","purchase-currency","destination-currency","exchange","origin","destination","weight","length","width","height","divisor","courier-rate","courier-quote","courier-fees","product-category","product-name"].includes(id))invalidateRd();
        if(id.startsWith("rd-")&&rdApplied){$("courier-tax").value="";rdApplied=false;}
        if(id==="exchange"&&fxCandidate){fxCandidate=null;$("fx-use").hidden=true;$("fx-status").textContent="Tasa manual introducida por ti. Verifica con tu banco.";}
        refresh();
    }
    root.addEventListener("input",onInput);root.addEventListener("change",onInput);
    // Restore preferences and a saved quote only from server-authorized, HTML-encoded state.
    try {
        const pref=JSON.parse(root.dataset.preferences||"null");
        if(pref?.country && codes.includes(pref.country)) $("destination").value=pref.country;
        if(pref?.currency && currencies.includes(pref.currency)) $("destination-currency").value=pref.currency;
        if(pref?.courier) $("courier-rate").placeholder="Tarifa de "+pref.courier;
        const map={name:"product-name",category:"product-category",price:"price",purchaseCurrency:"purchase-currency",destinationCurrency:"destination-currency",destination:"destination",origin:"origin",exchange:"exchange",directFreight:"direct-freight",directFees:"direct-fees",directTax:"direct-tax",weight:"weight",divisor:"divisor",length:"length",width:"width",height:"height",courierRate:"courier-rate",courierQuote:"courier-quote",courierFees:"courier-fees",courierTax:"courier-tax"};
        const saved=JSON.parse(root.dataset.savedQuote||"null");
        if(saved) for(const [field,id] of Object.entries(map)) if(saved[field]!==null&&saved[field]!==undefined) $(id).value=saved[field];
        const form=$("save-quote-form");
        if(form) form.addEventListener("submit",async e=>{
            e.preventDefault();const button=form.querySelector("button"),label=$("save-quote-status");
            button.disabled=true;label.textContent="Guardando…";
            try{
                if(window.QuoteThumbnail?.pending) {label.textContent="Espera a que termine de preparar la foto.";return;}
                const body=new FormData(form);
                if(window.QuoteThumbnail?.blob)body.set("thumbnail",window.QuoteThumbnail.blob,"thumbnail.png");
                for(const [field,id] of Object.entries(map)) body.set(field,$(id).value);
                const response=await fetch(form.action,{method:"POST",body,credentials:"same-origin"});
                if(response.redirected){label.textContent="La sesión terminó. Inicia sesión de nuevo.";return;}
                const data=await response.json();
                label.textContent=data.message||"No se pudo guardar.";
            }catch{label.textContent="No se pudo guardar. Vuelve a intentar."}
            finally{button.disabled=false}
        });
    }catch{}
    fxReset();guidance();refresh();
})();
