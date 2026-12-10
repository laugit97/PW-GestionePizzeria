# Project Work - Gestionale Pizzeria

## Clonazione progetto (Visual Studio - Microsoft)
Per permettere al progetto di funzionare correttamente su Visual Studio (Microsoft), dopo aver clonato il repository su VS occorre salvarne la soluzione (autogenerata) e aprire il progetto tramite soluzione a ogni avvio.

In alternativa, dopo aver clonato il progetto e aperto su VS, da terminale (`cd` percorso del progetto, dove è presente il `.csproj`):

1. Pulire i vecchi artefatti di compilazione
    ```bash
    dotnet clean
    ```

2. Ripristinare i pacchetti NuGet:
    ```bash
    dotnet restore
    ``` 
    (per scaricare e verificare i pacchetti necessari al progetto)
    
3. Compilare il progetto:
    ```bash
    dotnet build
    ```
    (per generare i binari e copiare wwwroot nella cartella di output)

4. Avviare l'applicazione:
    ```bash
    dotnet run
    ```

#