import type { IPaymentStrategy } from './payment-strategy.js';
import type { PaymentResult } from '../../shared/models.js';
import { loadKey } from './payment-key-vault.js';

export class RazorpayPaymentStrategy implements IPaymentStrategy {
  // Loads only the Razorpay key, at construction time - isolated from the other strategies.
  private readonly apiKey = loadKey('Razorpay');

  pay(amount: number): PaymentResult {
    console.log(`  [After] Charging ₹${amount} via Razorpay strategy | key ${this.apiKey.slice(0, 8)}...`);
    return { success: true, message: 'Razorpay payment processed' };
  }
}
