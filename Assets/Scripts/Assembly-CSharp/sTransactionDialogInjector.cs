using UnityEngine;

public class sTransactionDialogInjector : MonoBehaviour
{
	private sNPCAppearence appearence;

	private sTransactionNPC transaction;

	private sNPCInformation info;

	private string dialog;

	public int lineIndex;

	public string suffix;

	private bool started;

	private void Start()
	{
		appearence = GetComponent<sNPCAppearence>();
		transaction = GetComponent<sTransactionNPC>();
		info = Object.FindObjectOfType<sNPCInformation>();
		started = true;
	}

	private void OnEnable()
	{
		if (started)
		{
			dialog = info.GetLine(appearence.npcIndex, hasGreeting: false) + " " + suffix;
			transaction.dialog[lineIndex].text = dialog;
		}
	}

	public void MakePayment()
	{
		info.StepLine(appearence.npcIndex);
	}
}
