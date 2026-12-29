"""Anonymous synthetic local test. Requires a running local build and Playwright Chromium."""
import os
from playwright.sync_api import sync_playwright, expect

base = os.environ.get("PRICING_TEST_URL", "http://127.0.0.1:5199")
assert base == "http://127.0.0.1:5199", "Local-only smoke test"
with sync_playwright() as p:
    browser = p.chromium.launch(executable_path=os.environ.get("PRICING_CHROME"), args=["--no-sandbox"])
    page = browser.new_page()
    errors=[]
    page.on("pageerror", lambda error: errors.append(str(error)))
    page.goto(base + "/PersonalImport")
    expect(page.locator("#destination")).to_have_value("DO")
    page.locator("#fx-lookup").click()
    expect(page.locator("#fx-use")).to_be_visible(timeout=15000)
    expect(page.locator("#exchange")).to_have_value("")
    page.locator("#fx-use").click()
    expect(page.locator("#exchange")).to_have_value("61.514")
    page.locator("#price").fill("100")
    page.locator("#origin").select_option("US")
    page.locator("#courier-quote").fill("500")
    page.locator("#courier-fees").fill("100")
    page.locator("#rd-cif").fill("200")
    for field in ("personal","licensed","exclusions","fees"):
        page.locator("#rd-"+field).check()
    expect(page.locator("#rd-use")).to_be_enabled()
    expect(page.locator("#courier-tax")).to_have_value("")
    page.locator("#rd-use").click()
    expect(page.locator("#courier-tax")).to_have_value("0")
    assert "*" not in page.locator("#courier-total").inner_text()
    page.locator("#price").fill("101")
    expect(page.locator("#courier-tax")).to_have_value("")
    expect(page.locator("#rd-use")).to_be_disabled()
    assert "*" in page.locator("#courier-total").inner_text()
    page.locator("#destination").select_option("CR")
    expect(page.locator("#destination-currency")).to_have_value("CRC")
    expect(page.locator("#rd-rule")).to_be_hidden()
    expect(page.locator("#courier-source")).to_contain_text("Box Correos")
    page.locator("#fx-lookup").click()
    expect(page.locator("#fx-status")).to_contain_text("No hay una referencia",timeout=15000)
    page.locator("#exchange").fill("510")
    page.locator("#courier-tax").fill("2000")
    assert "*" not in page.locator("#courier-total").inner_text()
    page.locator("#destination").select_option("US")
    expect(page.locator("#exchange")).to_have_value("1")
    expect(page.locator("#country-guidance")).to_contain_text("suspensión")
    assert not errors, errors
    browser.close()
print("PASS anonymous UI: source confirmation, RD eligible explicit apply and invalidation, CRC manual fallback, US same currency")
