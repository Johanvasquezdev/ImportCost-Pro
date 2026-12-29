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
    function guidance(){
        const info = $("country-guidance");
        info.replaceChildren();
        const dest = $("destination").value;
        const sources = {
            DO:["DGA: las compras personales por courier pueden tener un régimen de bajo valor sujeto a condiciones. Verifica el valor en aduana, registro, restricciones y finalidad; no se aplica una exención automática.", "https://www.aduanas.gob.do/preguntas-frecuentes/"],
            CR:["Costa Rica: confirma los impuestos y permisos aplicables según la mercancía.", "https://www.hacienda.go.cr/docs/CP1022024.pdf"],
            US:["EE. UU.: comprueba el régimen de derechos e impuestos vigente para el envío y el origen del producto.", "https://www.help.cbp.gov/s/article/Article-1919?language=en_US"]
        };
        const source = sources[dest];
        info.append(document.createTextNode(source ? source[0]+" " : "No hay reglas aduaneras automáticas verificadas para este destino. Introduce una cotización de tributos de la autoridad o del transportista."));
        if (source) {
            const a = document.createElement("a"); a.href=source[1]; a.target="_blank"; a.rel="noopener noreferrer"; a.textContent="Fuente oficial (consultada 29/12/2026)"; info.append(a);
        }
    }
    $("destination").addEventListener("change",()=>{
        $("destination-currency").value = commonLocal[$("destination").value] || "";
        $("exchange").value = ""; guidance(); refresh();
    });
    for (const id of ["purchase-currency","destination-currency"]) $(id).addEventListener("change",()=>{$("exchange").value="";refresh()});
    function format(amount) {
        try { return new Intl.NumberFormat("es",{style:"currency",currency:$("destination-currency").value,maximumFractionDigits:2}).format(amount); }
        catch { return amount.toFixed(2); }
    }
    function refresh(){
        const same = $("purchase-currency").value && $("purchase-currency").value === $("destination-currency").value;
        if (same) $("exchange").value = "1";
        $("exchange").readOnly = Boolean(same);
        const rate = $("purchase-currency").value && $("destination-currency").value ? num("exchange") : null;
        const weights = core.weight(num("weight"),num("length"),num("width"),num("height"),num("divisor"));
        $("billable-weight").textContent = weights ? ("Peso a facturar estimado: "+weights.billable.toFixed(2)+" kg"+(weights.volumetric===null?" (sin dimensiones confirmadas)":" · volumétrico "+weights.volumetric.toFixed(2)+" kg")+". Consulta redondeo y divisor del courier.") : "Introduce peso y, si conoces las dimensiones, las tres medidas del empaque.";
        const quote = num("courier-quote"), perKg=num("courier-rate");
        const courierFreight = quote !== null ? quote : weights && perKg!==null ? weights.billable*perKg : null;
        const direct=core.calculate({price:num("price"),rate,freight:num("direct-freight"),fees:num("direct-fees"),duties:num("direct-tax")});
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
        refresh();
        return count;
    }
    $("lookup-form").addEventListener("submit",async event=>{
        event.preventDefault();
        const button=event.currentTarget.querySelector("button");
        const url=$("product-url").value.trim();
        if(!url){status("Introduce el enlace de un producto.");return;}
        button.disabled=true;status("Leyendo metadatos públicos…");
        try{
            const response=await fetch(event.currentTarget.action,{method:"POST",body:new URLSearchParams(new FormData(event.currentTarget)),credentials:"same-origin"});
            if(response.status===429){status("Demasiadas consultas. Intenta más tarde o usa una captura.");return;}
            const data=await response.json();
            if(!response.ok){status(data.message||"No se pudo leer el enlace.");return;}
            $("candidate-wrap").hidden=true;
            const n=applyResult(data);
            status(n ? "Se sugirieron "+n+" campos. Confirma la variante, precio, moneda y peso del empaque." : "No se encontraron datos fiables.");
        }catch {status("No se pudo consultar la tienda. Usa una captura o introduce la información manualmente.");}
        finally{button.disabled=false;}
    });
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
    root.addEventListener("input",refresh);root.addEventListener("change",refresh);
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
    guidance();refresh();
})();
