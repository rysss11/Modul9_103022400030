using System;

public class Confirmation
{
	public string en { get; set; }
    public string id { get; set; }

    public class Confirmation(string en, string id)
    {
        this.en = en;
		this.id = id; 
    }
    public Confirmation()
	{
	}
}
