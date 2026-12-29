const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '..');
const target = path.join(root,'ImportCost-Pro.Web','wwwroot','ocr');
fs.mkdirSync(target,{recursive:true});
function copy(source,dest) {
    const out = path.join(target,dest);
    fs.mkdirSync(path.dirname(out),{recursive:true});
    fs.copyFileSync(path.join(root,'node_modules',source),out);
}
for (const file of ['tesseract.min.js','worker.min.js','tesseract.min.js.LICENSE.txt','worker.min.js.LICENSE.txt'])
    copy('tesseract.js/dist/'+file,file);
const core = path.join(root,'node_modules/tesseract.js-core');
for (const file of fs.readdirSync(core).filter(x=>/^tesseract-core.*\.(js|wasm)$/.test(x)))
    copy('tesseract.js-core/'+file,'core/'+file);
copy('tesseract.js-core/LICENSE','core/LICENSE');
for (const lang of ['eng','spa'])
    copy('@tesseract.js-data/'+lang+'/4.0.0_best_int/'+lang+'.traineddata.gz','lang/'+lang+'.traineddata.gz');
console.log('Local OCR assets copied.');
