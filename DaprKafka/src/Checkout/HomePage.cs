internal static class HomePage
{
    public const string Html = """
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="utf-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1" />
          <title>Checkout — Dapr Kafka</title>
          <style>
            :root { color-scheme: light; }
            body { margin: 0; font-family: "Segoe UI", sans-serif; background: #f3f0e8; color: #1c1915; }
            main { max-width: 42rem; margin: 0 auto; padding: 2.5rem 1.25rem 4rem; }
            h1 { font-size: 1.8rem; margin-bottom: 0.25rem; }
            p { line-height: 1.5; }
            .path { background: #fff; border: 1px solid #ddd6c8; border-radius: 8px; padding: 0.75rem 1rem; }
            form { display: grid; gap: 0.75rem; margin-top: 1.5rem; background: #fff; border: 1px solid #ddd6c8; border-radius: 8px; padding: 1rem; }
            label { display: grid; gap: 0.25rem; font-size: 0.9rem; }
            input { font: inherit; padding: 0.45rem 0.55rem; border: 1px solid #c9c1b2; border-radius: 6px; }
            .actions { display: flex; flex-wrap: wrap; gap: 0.5rem; }
            button { font: inherit; padding: 0.5rem 0.8rem; border-radius: 6px; border: 1px solid #0f6e56; background: #0f6e56; color: #fff; cursor: pointer; }
            button.secondary { background: #fff; color: #0f6e56; }
            pre { white-space: pre-wrap; background: #1c1915; color: #f3f0e8; border-radius: 8px; padding: 1rem; min-height: 4rem; }
          </style>
        </head>
        <body>
          <main>
            <h1>Place an order</h1>
            <p>Checkout does not open a Kafka connection. It asks its Dapr sidecar to publish <code>OrderSubmitted</code> on the <code>orders</code> topic. The sidecar writes a CloudEvent to Kafka. Inventory, Notification, and Billing each receive a copy.</p>
            <p class="path">Browser → Checkout → Dapr sidecar → Kafka topic <code>orders</code> → subscriber sidecars → your C# handlers</p>
            <form id="order-form">
              <label>Customer id <input name="customerId" value="cust-42" required /></label>
              <label>SKU <input name="sku" value="WIDGET" required /></label>
              <label>Quantity <input name="quantity" type="number" min="1" value="1" required /></label>
              <label>Amount <input name="amount" type="number" min="0" step="0.01" value="19.99" required /></label>
              <div class="actions">
                <button type="submit">Publish order</button>
                <button type="button" class="secondary" id="poison">Publish SKU POISON</button>
              </div>
            </form>
            <h2>Sidecar response</h2>
            <pre id="result">Waiting for an order.</pre>
          </main>
          <script>
            const form = document.getElementById("order-form");
            const result = document.getElementById("result");
            document.getElementById("poison").addEventListener("click", () => {
              form.elements.sku.value = "POISON";
              form.requestSubmit();
            });
            form.addEventListener("submit", async (event) => {
              event.preventDefault();
              const data = Object.fromEntries(new FormData(form).entries());
              data.quantity = Number(data.quantity);
              data.amount = Number(data.amount);
              result.textContent = "Publishing...";
              const response = await fetch("/orders", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(data)
              });
              const text = await response.text();
              result.textContent = response.ok || response.status === 202
                ? text
                : response.status + " " + text;
            });
          </script>
        </body>
        </html>
        """;
}
