using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;

public class BankTransferConfig
{
	public config config;
	private const string filePath = @"bank_transfer_config.json";
	public BankTransferConfig()
	{
		try
		{
			readConfig();
		}
		catch(Exception)
		{
			setDefault();
			writeConfig();
		}
	}

	public void readConfig() 
	{ 
		string json = File.ReadAllText(filePath);
		config = JsonSerializer.Deserialize<config>(json);
	}

	public void writeConfig()
    { 
		JsonSerializerOptions options = new JsonSerializerOptions()
		{
			WriteIndented = true,
		};
		string json = JsonSerializer.Serialize(config, options);
		File.WriteAllText(filePath, json);
		

    }

    public void setDefault()
    {
        config = new config();
		config.lang = "en";
		Transfer transfer = new transfer(25000000, 6500, 15000);
		config.Transfer = transfer;
		List<string> list = new List<string>();
		list.Add("RTO (real-time)");
        list.Add("SKN");
        list.Add("RTGS");
        list.Add("BI FAST");
		Confirmation confirmation = new Confirmation();
		confirmation.en = "yes";
		confirmation.id = "ya";
		config.confirmation = confirmation;
    }
}
