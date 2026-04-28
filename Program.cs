
public class program
{
    private static void main(string[] args)
    {
        BankTransferConfig config = new BankTransferConfig();
        if (config.config.lang == "en")
        {
            Console.WriteLine("Please insert the amount of money to transfer:");
        }
        else
        {
            Console.WriteLine("Masukkan jumlah uang yang akan di transfer:");
        }

        double amountTf = Convert.ToInt32(Console.ReadLine());
        double biayaTf = 0;

        if (amountTf <= config.config.transfer.threshold)
        {
            biayaTf = config.config.transfer.low_fee;
        }
        else
        {
            biayaTf += config.config.transfer.high_fee;
        }

        if (config.config.lang == "en")
        {
            Console.WriteLine("Transfer Fee = " + biayaTf);
            Console.WriteLine("Amount = " + amountTf);
            Console.WriteLine("Select Transfer MEthod: ");
        } else
        {
            Console.WriteLine("Biaya Transfer = " + biayaTf);
            Console.WriteLine("Total Biaya = " + amountTf);
            Console.WriteLine("Pilih metode transfer: ");
        }

        Console.WriteLine("1. " + config.config.methods[0]);
        Console.WriteLine("2. " + config.config.methods[1]);
        Console.WriteLine("3. " + config.config.methods[2]);
        Console.WriteLine("4. " + config.config.methods[3]);
        int pil_method = Convert.ToInt32(Console.ReadLine());

        if (config.config.lang == "en")
        {
            Console.WriteLine("please type "+config.config.confirmation.en+"to confirm the transaction:");
        }
        else
        {
            Console.WriteLine(" Ketik "+config.config.confirmation.id+ " untuk mengkonfirmasi transaksi:");
        }
    }
}


