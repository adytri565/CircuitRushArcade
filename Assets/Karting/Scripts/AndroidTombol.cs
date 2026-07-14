using UnityEngine;
using KartGame.KartSystems; // Wajib dipanggil untuk sistem Karting

public class AndroidTombol : MonoBehaviour, IInput
{
    float gas;
    float belok;

    public InputData GenerateInput()
    {
        return new InputData
        {
            Accelerate = gas > 0,
            Brake = gas < 0,
            TurnInput = belok
        };
    }

    // Dipanggil saat tombol DITEKAN
    public void TekanGas() { gas = 1f; }
    public void TekanRem() { gas = -1f; }
    public void TekanKiri() { belok = -1f; }
    public void TekanKanan() { belok = 1f; }

    // Dipanggil saat tombol DILEPAS
    public void LepasGasRem() { gas = 0f; }
    public void LepasBelok() { belok = 0f; }
}