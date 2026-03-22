using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova
{
    internal class Cuoco
    {
        private myConcurrentQueue<Ordine> _ordersQueue;
        private myConcurrentQueue<Ordine> _dishesQueue;

        public Cuoco(myConcurrentQueue<Ordine> giovanni, myConcurrentQueue<Ordine> pretto)
        {
            _ordersQueue = giovanni;
            _dishesQueue = pretto;
        }

        public async Task Work(CancellationToken token)
        {
            try
            {
                while (true)
                {
                    await Task.Delay(Random.Shared.Next(200, 600), token);

                    if (_ordersQueue.Count == 0)
                        continue;

                    Ordine ord = _ordersQueue.Dequeue();
                    await Task.Delay(Random.Shared.Next(200, 600), token);
                    _dishesQueue.Enqueue(ord);
                    Console.WriteLine($"[CUOCO] prepara ({ord.Prodotto})");
                }
            } catch (OperationCanceledException)
            {
                Console.WriteLine("[CUOCO] FINE");
            }
            
        }
    }
}
