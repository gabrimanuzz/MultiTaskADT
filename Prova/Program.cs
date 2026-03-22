using myStack;
using myQueue;
using myDoubleLinkList;
using myList;
using System.Threading.Tasks;

namespace Prova
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            myConcurrentQueue<Ordine> ordersQueue = new();
            myConcurrentQueue<Ordine> dishesQueue = new();

            Cuoco c = new(ordersQueue, dishesQueue);
            CameriereOrdini co = new(ordersQueue);
            CamerierePiatti cp = new(dishesQueue);

            CancellationTokenSource cts = new CancellationTokenSource();

            myList<Task> tasks = new();
            tasks.Add(c.Work(cts.Token));
            tasks.Add(co.Work(cts.Token));
            tasks.Add(cp.Work(cts.Token));

            Console.ReadLine();
            cts.Cancel();

            await Task.WhenAll(tasks);
        }
    }
}
