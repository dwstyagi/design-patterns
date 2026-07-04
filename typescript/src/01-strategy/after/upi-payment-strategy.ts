import type { IPaymentStrategy } from './payment-strategy.js';
import type { PaymentResult } from '../../shared/models.js';
import { loadKey } from './payment-key-vault.js';

export class UpiPaymentStrategy implements IPaymentStrategy {
  // Loads only the UPI key, at construction time - isolated from the other strategies.
  private readonly apiKey = loadKey('UPI');

  pay(amount: number): PaymentResult {
    console.log(`  [After] Charging ₹${amount} via UPI strategy | key ${this.apiKey.slice(0, 8)}...`);
    return { success: true, message: 'UPI payment processed' };
  }
}
