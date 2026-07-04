// Same vault, same missing PhonePe key as the Before demo. The difference is WHEN and
// WHERE it's called: each After strategy calls this from its own constructor (runtime),
// not at module-load time. Set SIMULATE_BLAST_RADIUS=1 to replay the Friday incident:
// only `new PhonePePaymentStrategy()` throws. Importing the module and constructing UPI
// or Razorpay never touch that key, so they stay up - the blast radius is contained.
export function loadKey(method: string): string {
  if (process.env.SIMULATE_BLAST_RADIUS === '1' && method === 'PhonePe')
    throw new Error(`Missing vault credential: ${method} (prod deploy forgot to add key)`);

  return `sk-${method.toLowerCase()}-demo-key`;
}
