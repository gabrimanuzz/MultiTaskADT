using myQueue;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Prova
{
    internal class myConcurrentQueue<Ordine> : myQueue<Ordine>   
    {
        static private SemaphoreSlim _mutex;

        public myConcurrentQueue()
        {
            _mutex = new SemaphoreSlim(1, 1);
        }
        
        public override void Enqueue(Ordine ord)
        {
            _mutex.WaitAsync();

            try
            {
                base.Enqueue(ord);
            }
            finally
            {
                _mutex.Release();
            }
        }

        public override Ordine Dequeue()
        {
            _mutex.WaitAsync();

            try
            {
                return base.Dequeue();
            }
            finally
            {
                _mutex.Release();
            }
        }
    }
}
