/* Financial scenarios: every amount except product price is in destination currency. */
(function (root, factory) {
    const api = factory();
    if (typeof module === "object" && module.exports) module.exports = api;
    else root.PersonalEstimator = api;
})(typeof globalThis !== "undefined" ? globalThis : this, function () {
    const finite = (value, min = 0, max = 1e9) => typeof value === "number" && Number.isFinite(value) && value >= min && value <= max;
    function weight(kg, length, width, height, divisor) {
        if (!finite(kg, .000001) || !finite(divisor, 1)) return null;
        const dims = [length, width, height];
        if (dims.every(d => d === null)) return { actual: kg, volumetric: null, billable: kg };
        if (!dims.every(d => finite(d, .01, 10000))) return null;
        const volumetric = length * width * height / divisor;
        if (!finite(volumetric)) return null;
        return { actual: kg, volumetric, billable: Math.max(kg, volumetric) };
    }
    function calculate({ price, rate, freight, fees, duties }) {
        if (!finite(price) || !finite(rate, .000000001) || !finite(freight) || !finite(fees)) return null;
        if (duties !== null && !finite(duties)) return null;
        const product = price * rate;
        const subtotal = product + freight + fees;
        if (!Number.isFinite(subtotal) || subtotal > 1e12) return null;
        return { product, freight, fees, duties, subtotal, total: duties === null ? null : subtotal + duties };
    }
    function parseMoney(text) {
        const raw = text.replace(/\s/g, "");
        if (!/^\d[\d.,]*$/.test(raw)) return null;
        let s = raw;
        if (raw.includes(",") && raw.includes(".")) {
            const mark = raw.lastIndexOf(",") > raw.lastIndexOf(".") ? "," : ".";
            s = raw.replaceAll(mark === "," ? "." : ",", "").replace(mark, ".");
        } else if (raw.includes(",") || raw.includes(".")) {
            const sep = raw.includes(",") ? "," : ".";
            const parts = raw.split(sep);
            if (parts.length === 2 && parts[1].length <= 2) s = parts.join(".");
            else if (parts.slice(1).every(p => p.length === 3)) s = parts.join("");
            else return null;
        }
        const value = Number(s);
        return finite(value, 0, 1e8) ? value : null;
    }
    function extractText(text) {
        const lines = text.split(/\r?\n/).map(s => s.trim()).filter(Boolean);
        const prices = [];
        const currencyMap = { "US$": "USD", "RD$": "DOP", "€": "EUR", "₡": "CRC", "£": "GBP" };
        const pattern = /\b(USD|DOP|CRC|EUR|GBP|CAD|MXN)\s*([0-9][0-9.,]*)|(?:^|\s)(US\$|RD\$|\$|€|₡|£)\s*([0-9][0-9.,]*)/gi;
        for (const match of text.matchAll(pattern)) {
            const symbol = (match[1] || match[3]).toUpperCase();
            const price = parseMoney(match[2] || match[4]);
            if (price !== null) prices.push({ price, currency: currencyMap[symbol] || (/^[A-Z]{3}$/.test(symbol) ? symbol : null) });
        }
        const unique = [...new Map(prices.map(p => [JSON.stringify(p), p])).values()];
        const result = { name: lines.find(s => s.length >= 5 && s.length <= 150 && /[a-záéíóú]/i.test(s) && !/\d+[.,]\d{2}|\b(price|precio|shipping|envío|total|peso|weight|dimensions|dimensiones)\b|[$€₡£]/i.test(s)) || null, candidates: unique };
        if (unique.length === 1) Object.assign(result, unique[0]);
        // Common OCR confusion ("Ib" for "lb") is accepted only next to an explicit weight label.
        const normalized = text.replace(/(\b(?:weight|peso)\s*[:]?\s*\d+(?:[.,]\d+)?\s*)[I1]b\b/gi, "$1lb");
        const w = normalized.match(/\b(\d+(?:[.,]\d+)?)\s*(kg|lbs?|oz|g)\b/i);
        if (w) {
            const n = Number(w[1].replace(",", "."));
            const f = {kg:1,lb:.45359237,lbs:.45359237,oz:.028349523125,g:.001};
            if (finite(n,.001,100000)) result.weightKg = +(n * f[w[2].toLowerCase()]).toFixed(4);
        }
        const dims = text.match(/\b(\d+(?:[.,]\d+)?)\s*[x×]\s*(\d+(?:[.,]\d+)?)\s*[x×]\s*(\d+(?:[.,]\d+)?)\s*(cm|in|inches)\b/i);
        if (dims) {
            const f = dims[4].toLowerCase() === "cm" ? 1 : 2.54;
            [result.lengthCm, result.widthCm, result.heightCm] = dims.slice(1,4).map(n => +(Number(n.replace(",", ".")) * f).toFixed(2));
        }
        return result;
    }
    function rdCategoryB({destination,origin,cif,personal,licensed,exclusions,fees,reviewDate,now}) {
        // Eligibility guidance only; the CIF is supplied by the user and never inferred from retail price.
        const validDate = date => typeof date==="string" && /^\d{4}-\d{2}-\d{2}$/.test(date);
        const days = validDate(reviewDate)&&validDate(now) ? (Date.parse(now)-Date.parse(reviewDate))/86400000 : NaN;
        if (!Number.isFinite(days)||days<0||days>90) return {eligible:false,reason:"Revisa la vigencia de la norma con Aduanas."};
        if(destination!=="DO" || !/^[A-Z]{2}$/.test(origin||"") || origin==="DO")return {eligible:false,reason:"Confirma el origen extranjero y que República Dominicana sea el destino."};
        if(!finite(cif,.01)||cif>200)return {eligible:false,reason:"CIF confirmado mayor de US$0 y no superior a US$200 requerido."};
        if(!(personal===true&&licensed===true&&exclusions===true&&fees===true))return {eligible:false,reason:"Confirma todas las condiciones y cargos antes de aplicar el escenario."};
        return {eligible:true,reason:"Escenario posible de derechos e impuestos 0; otros cargos siguen aplicando. No es una liquidación oficial."};
    }
    return { weight, calculate, parseMoney, extractText, rdCategoryB };
});
