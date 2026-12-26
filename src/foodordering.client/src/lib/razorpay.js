const SCRIPT_URL = 'https://checkout.razorpay.com/v1/checkout.js'

let scriptPromise = null

// load the script only when someone is actually paying
function loadScript() {
  if (window.Razorpay) return Promise.resolve()

  scriptPromise ??= new Promise((resolve, reject) => {
    const script = document.createElement('script')
    script.src = SCRIPT_URL
    script.onload = resolve
    script.onerror = () => {
      scriptPromise = null
      script.remove()
      reject(new Error('Could not open Razorpay. Check your internet and try again.'))
    }
    document.body.appendChild(script)
  })

  return scriptPromise
}

// gives back the payment details, or null if the customer closed the popup without paying.
// if a payment fails, Razorpay itself lets them try again inside the popup
export async function openRazorpay(checkout, orderNumber) {
  await loadScript()

  return new Promise((resolve) => {
    const popup = new window.Razorpay({
      key: checkout.keyId,
      order_id: checkout.razorpayOrderId,
      amount: checkout.amountInPaise,
      currency: 'INR',
      name: 'FoodOrdering',
      description: `Order ${orderNumber}`,
      prefill: { name: checkout.customerName, email: checkout.customerEmail },
      theme: { color: '#e23744' },
      handler: (res) =>
        resolve({
          razorpayOrderId: res.razorpay_order_id,
          razorpayPaymentId: res.razorpay_payment_id,
          razorpaySignature: res.razorpay_signature,
        }),
      modal: { ondismiss: () => resolve(null) },
    })

    popup.open()
  })
}
