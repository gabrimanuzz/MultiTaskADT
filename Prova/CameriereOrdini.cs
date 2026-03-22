using myQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova
{
    internal class CameriereOrdini
    {
        private myConcurrentQueue<Ordine> _queue;

        public CameriereOrdini(myConcurrentQueue<Ordine> mngQueue)
        {
            _queue = mngQueue;
        }

        public async Task Work(CancellationToken token)
        {
            try
            {
                while (true)
                {
                    await Task.Delay(Random.Shared.Next(300, 600), token);

                    Ordine ord = new Ordine(WordGenerator());
                    Console.WriteLine($"[CAM. ORD] inserito piatto ({ord.Prodotto})");
                    _queue.Enqueue(ord);
                }
            } catch (OperationCanceledException)
            {
                Console.WriteLine("[CAM. ORD] FINE");
            }
            
        }

        private string WordGenerator()
        {
            string[] generator = { "gay", "sexy", "loki", "murca" };
            int n = Random.Shared.Next(0, generator.Length);
            return generator[n];
        }


    }
}
