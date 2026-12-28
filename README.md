# EXE per Windows

[Blocco IA](#blocco-ia) · [Micio Lampo](#micio-lampo)

## Blocco IA

**Scarica entrambi i programmi prima di attivare il filtro.** Conserva il programma di ripristino sul PC. Il blocco può interrompere anche ChatGPT e Codex.

1. Scarica [BloccaIA.exe](./BloccaIA.exe) e [RipristinaIA.exe](./RipristinaIA.exe) con il pulsante **Download raw file** di GitHub.
2. Apri **BloccaIA.exe** e autorizza la richiesta di amministratore. Chiudi e riapri le app per interrompere eventuali connessioni già attive.
3. Per disattivare il filtro, apri **RipristinaIA.exe** e conferma la richiesta. Il programma rimuove solo le regole contrassegnate da Blocco IA.

I due eseguibili richiedono Windows a 64 bit, .NET Framework e Windows PowerShell con il modulo DnsClient. Sono privi di firma digitale. Al termine si chiudono senza mostrare conferme. In caso di errore appare un messaggio.

### Copertura e limiti

Il filtro aggiunge regole DNS locali di Windows (NRPT) per [133 domini](./Domini.txt) e i relativi sottodomini. Inoltra le richieste DNS a `127.0.0.1` e svuota la cache DNS. Le regole valgono per tutto il PC e restano attive dopo il riavvio, senza un processo in esecuzione.

Il filtro può rendere inaccessibili anche funzioni diverse dall’IA sui domini inclusi. Non copre i servizi fuori elenco o i modelli offline. DNS indipendenti, un server DNS locale, VPN o criteri aziendali possono limitarne l’efficacia.

Attivazione ripetuta e ripristino sono stati verificati con regole simulate. Il funzionamento su una configurazione DNS reale resta da verificare.

---

## Micio Lampo

Scarica **[MicioLampo.exe](./MicioLampo.exe)** con il pulsante Download raw file e aprilo su Windows con .NET Framework 4.5 o successivo. Non serve installazione. L'eseguibile è privo di firma digitale.

Clicca nella finestra o premi Spazio per iniziare. Quando il gatto apre gli occhi, ripeti il gesto il più velocemente possibile. Se anticipi, il micio torna a dormire. Batti il tuo record in millisecondi! Il record dura fino alla chiusura del gioco.

### Compilazione da PowerShell

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /optimize+ /codepage:65001 /out:MicioLampo.exe MicioLampo.cs
```

Gioco offline in C# e Windows Forms. Nessun dato salvato o trasmesso.
