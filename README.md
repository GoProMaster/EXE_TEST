# Micio Lampo

Scarica **[MicioLampo.exe](./MicioLampo.exe)** con il pulsante Download raw file e aprilo su Windows con .NET Framework 4.5 o successivo. Non serve installazione. L'eseguibile è privo di firma digitale.

Clicca nella finestra o premi Spazio per iniziare. Quando il gatto apre gli occhi, ripeti il gesto il più velocemente possibile. Se anticipi, il micio torna a dormire. Batti il tuo record in millisecondi! Il record dura fino alla chiusura del gioco.

## Compilazione da PowerShell

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /optimize+ /codepage:65001 /out:MicioLampo.exe MicioLampo.cs
```

Gioco offline in C# e Windows Forms. Nessun dato salvato o trasmesso.
