using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova
{
    internal class CamerierePiatti
    {
        private myConcurrentQueue<Ordine> _queue;

        public CamerierePiatti(myConcurrentQueue<Ordine> queue) 
        {
            _queue = queue;
        }

        public async Task Work(CancellationToken token)
        {
            try
            {
                while (true)
                {
                    await Task.Delay(Random.Shared.Next(200, 600), token);

                    if (_queue.Count == 0)
                        continue;

                    Ordine ord = _queue.Dequeue();
                    await Task.Delay(Random.Shared.Next(200, 600), token);
                    Console.WriteLine($"[CAM. PIA] Porta piatto ({ord.Prodotto})");
                }
            } catch (OperationCanceledException)
            {
                Console.WriteLine("[CAM. PIATTI] FINE");
            }
            
        }
    }
}
