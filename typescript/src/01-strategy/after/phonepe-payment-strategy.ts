import type { IPaymentStrategy } from './payment-strategy.js';
import type { PaymentResult } from '../../shared/models.js';
import { loadKey } from './payment-key-vault.js';

// New provider: add a class without changing existing checkout code.
export class PhonePePaymentStrategy implements IPaymentStrategy {
  // Loads only the PhonePe key. Under SIMULATE_BLAST_RADIUS=1 this throws here - and ONLY
  // here. UPI and Razorpay never load this key, so the failure can't spread to them.
  private readonly apiKey = loadKey('PhonePe');

  pay(amount: number): PaymentResult {
    console.log(`  [After] Charging ₹${amount} via PhonePe strategy | key ${this.apiKey.slice(0, 8)}...`);
    return { success: true, message: 'PhonePe payment processed' };
  }
}
