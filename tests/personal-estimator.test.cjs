const test = require('node:test');
const assert = require('node:assert/strict');
const { weight, calculate, extractText, parseMoney, rdCategoryB } = require('../ImportCost-Pro.Web/wwwroot/js/personal-estimator-core');
test('courier uses heavier of actual and volumetric',()=>assert.deepEqual(weight(2,40,25,20,5000),{actual:2,volumetric:4,billable:4}));
test('incomplete dimensions not silently treated as zero',()=>assert.equal(weight(2,40,null,20,5000),null));
test('manual shipment can use real weight',()=>assert.deepEqual(weight(2,null,null,null,5000),{actual:2,volumetric:null,billable:2}));
test('final cost includes product conversion and quoted costs',()=>assert.deepEqual(calculate({price:100,rate:60,freight:500,fees:100,duties:900}),{product:6000,freight:500,fees:100,duties:900,subtotal:6600,total:7500}));
test('unknown duties never become zero or final total',()=>assert.equal(calculate({price:100,rate:60,freight:500,fees:100,duties:null}).total,null));
test('incomplete and negative fields rejected',()=>{assert.equal(calculate({price:100,rate:60,freight:null,fees:0,duties:0}),null);assert.equal(weight(-1,null,null,null,5000),null);});
test('explicit currency and unit extraction',()=>{const r=extractText('Mechanical keyboard\nUS$ 29.99\nWeight 2 lb\n30 x 25 x 10 cm');assert.equal(r.price,29.99);assert.equal(r.currency,'USD');assert.equal(r.weightKg,.9072);assert.equal(r.lengthCm,30);});
test('multiple prices require choice',()=>{const r=extractText('Old price USD 50.00\nUSD 35.00');assert.equal(r.candidates.length,2);assert.equal(r.price,undefined);});
test('ambiguous dollar symbol never assumes USD',()=>assert.equal(extractText('$27.50').currency,null));
test('locale-aware price parsing',()=>{assert.equal(parseMoney('1.234,56'),1234.56);assert.equal(parseMoney('1,234.56'),1234.56);assert.equal(parseMoney('1,000'),1000);assert.equal(parseMoney('1.2.3'),null);});

test("OCR misreads pound unit only with an explicit weight label",()=>{assert.equal(extractText("Weight 2 Ib").weightKg,.9072);assert.equal(extractText("SKU 2 Ib").weightKg,undefined);});

test("RD category B accepts only a confirmed eligible CIF through 200 USD", () => {
    const scenario={destination:"DO",origin:"US",cif:200,personal:true,licensed:true,exclusions:true,fees:true,reviewDate:"2026-12-29",now:"2026-12-29"};
    assert.equal(rdCategoryB(scenario).eligible,true);
    for(const patch of [{cif:200.01},{cif:null},{cif:-1},{origin:""},{origin:"DO"},{destination:"CR"},{destination:"US"},{personal:false},{licensed:false},{exclusions:false},{fees:false},{now:"2027-04-01"},{now:"2026-12-28"}])
        assert.equal(rdCategoryB({...scenario,...patch}).eligible,false,JSON.stringify(patch));
});
