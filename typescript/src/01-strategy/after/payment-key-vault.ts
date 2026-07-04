// Same vault, same missing PhonePe key as the Before demo. The difference is WHEN and
// WHERE it's called: each After strategy calls this from its own constructor (runtime),
// not at module-load time. The simulated failure is enabled only by the Strategy demo,
// so Factory can reuse these strategy classes without inheriting the demo failure.
let strategyDemoSimulation = false;

export function withStrategyBlastRadiusSimulation<T>(run: () => T): T {
  const previous = strategyDemoSimulation;
  strategyDemoSimulation = true;
  try {
    return run();
  } finally {
    strategyDemoSimulation = previous;
  }
}

export function loadKey(method: string): string {
  if (strategyDemoSimulation && process.env.SIMULATE_BLAST_RADIUS === '1' && method === 'PhonePe')
    throw new Error(`Missing vault credential: ${method} (prod deploy forgot to add key)`);

  return `sk-${method.toLowerCase()}-demo-key`;
}
