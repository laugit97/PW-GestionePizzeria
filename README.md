# Project Work - Gestionale Pizzeria

## Clonazione progetto (Visual Studio - Microsoft)
Per permettere al progetto di funzionare correttamente, dopo aver clonato il repository su VS occorre:

1. Pulire i vecchi artefatti di compilazione
    ```bash
    dotnet clean
    ```
    nella directory del progetto (.csproj)

2. Ripristinare i pacchetti NuGet:
    ```bash
    dotnet restore
    ``` 
    per scaricare e verificare i pacchetti necessari al progetto.
    
3. Compilare il progetto:
    ```bash
    dotnet build
    ```
    per generare i binari e copiare wwwroot nella cartella di output.

4. Avviare l'applicazione:
    ```bash
    dotnet run
    ```