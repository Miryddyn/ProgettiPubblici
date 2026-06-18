using System.Numerics;
using System.Text;
using System;

namespace ProgettoOfficina.Models
{
    class Funzioni
    {
        public string CstCryptDecrypt = Environment.GetEnvironmentVariable("JWT_SECRET");
        public Funzioni()
        {

        }
        public string FncStrCrypt(string sString, string sCryptCode = null)
        {
            // Se la stringa è vuota o nulla, ritorna una stringa vuota
            if (string.IsNullOrEmpty(sString))
            {
                return string.Empty;
            }

            try
            {
                // Determina la chiave da usare
                string activeCode = !string.IsNullOrEmpty(sCryptCode) ? sCryptCode : CstCryptDecrypt;
                int iLenCode = activeCode.Length;
                int iLenString = sString.Length;

                // Calcola quante volte ripetere la chiave
                int iTemp = iLenString / iLenCode;
                if (iLenString % iLenCode > 0)
                {
                    iTemp++;
                }

                // Costruisce la stringa di codice totale ripetuta
                StringBuilder sTotalCodeBuilder = new StringBuilder();
                for (int iLoop = 1; iLoop <= iTemp; iLoop++)
                {
                    sTotalCodeBuilder.Append(activeCode);
                }
                string sTotalCode = sTotalCodeBuilder.ToString();

                StringBuilder strRetVal = new StringBuilder();

                // Ciclo attraverso tutti i caratteri della stringa da criptare
                for (int iLoop = 0; iLoop < iLenString; iLoop++)
                {
                    // Somma il valore ASCII del carattere a quello della chiave corrispondente
                    int sumAscii = sString[iLoop] + sTotalCode[iLoop];

                    // Formatta il numero risultante a 3 cifre stabili (con zeri iniziali se necessario)
                    // Questo sostituisce la logica VBA: Right("000" & iTemp, 3)
                    strRetVal.Append(sumAscii.ToString("D3"));
                }

                return strRetVal.ToString();
            }
            catch (Exception)
            {
                // In caso di errore, ritorna la stringa originale
                return sString;
            }
        }// Fine Function FncStrCrypt

        public string FncStrDecrypt(string sString, string sCryptCode = null)
        {
            // Se la stringa è vuota, ritorna una stringa vuota
            if (string.IsNullOrEmpty(sString))
            {
                return string.Empty;
            }

            try
            {
                // Determina la chiave da usare
                string activeCode = !string.IsNullOrEmpty(sCryptCode) ? sCryptCode : CstCryptDecrypt;
                int iLenCode = activeCode.Length;
                int iLenString = sString.Length;

                // Calcola quante volte ripetere la chiave
                int iTemp = iLenString / iLenCode;
                if (iLenString % iLenCode > 0)
                {
                    iTemp++;
                }

                // Costruisce la stringa di codice totale ripetuta
                StringBuilder sTotalCodeBuilder = new StringBuilder();
                for (int iLoop = 1; iLoop <= iTemp; iLoop++)
                {
                    sTotalCodeBuilder.Append(activeCode);
                }
                string sTotalCode = sTotalCodeBuilder.ToString();

                StringBuilder sRetVal = new StringBuilder();
                int byCharCounter = 0;

                // Ciclo a blocchi di 3 caratteri (corrispondente a Step 3 in VBA)
                for (int iLoop = 0; iLoop < iLenString; iLoop += 3)
                {
                    // Verifica di non andare oltre la lunghezza della stringa
                    if (iLoop + 3 > iLenString) break;

                    // Estrae il blocco di 3 caratteri numerici
                    string chunk = sString.Substring(iLoop, 3);
                    int numericValue = int.Parse(chunk);

                    // Sottrae il valore ASCII del carattere corrispondente nella chiave
                    int asciiDiff = numericValue - sTotalCode[byCharCounter];

                    // Converte il valore ASCII risultante in carattere e lo aggiunge
                    sRetVal.Append((char)asciiDiff);

                    byCharCounter++;
                }

                return sRetVal.ToString();
            }
            catch (Exception)
            {
                // In caso di errore (es. stringa non numerica), ritorna la stringa originale
                return sString;
            }
        }
    }
}