# How to Run ContractFlow — Step by Step

## What you need

- **.NET 9 SDK**  
  - Check: open a terminal and run `dotnet --version`. You should see `9.x.x`.  
  - If not: install from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) (choose .NET 9).

---

## Step 1: Open a terminal

- **macOS/Linux**: Terminal app, or in VS Code/Cursor: **Terminal → New Terminal**.
- **Windows**: Command Prompt, PowerShell, or **Terminal → New Terminal** in VS Code/Cursor.

---

## Step 2: Go to the ContractFlow folder

```bash
cd /Users/mohammedriyan/Projects/GitTime/ContractFlow
```

If you opened the terminal already inside `ContractFlow`, you can skip this or use:

```bash
cd ContractFlow
```

---

## Step 3: Restore packages

```bash
dotnet restore
```

Wait until it finishes (it downloads NuGet packages). If you see errors about “Unable to load the service index”, check your internet connection and try again.

---

## Step 4: Run the app

```bash
dotnet run --project src/ContractFlow.Web
```

Wait until you see something like:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
      Now listening on: http://localhost:5000
```

---

## Step 5: Open the app in your browser

- **HTTPS**: open **https://localhost:5001**
- **HTTP**: open **http://localhost:5000**

If your browser warns about the certificate (e.g. “Your connection is not private”), choose **Advanced** → **Proceed to localhost** (wording may vary). This is normal for local development.

You should see the **ContractFlow** home page.

---

## Step 6: Try it out

1. Click **Upload Document** (or go to **Upload** in the menu).
2. Optionally enter a title (e.g. “Test contract”).
3. Click **Choose File** and pick a **PDF** or a **.txt** file.
4. Click **Upload**.
5. On the document detail page, click **Run AI analysis**.
   - Without an OpenAI key you’ll see a short placeholder message.
   - With a key in `appsettings.Development.json` you’ll get a real summary and risk.
6. Use **View Documents** to see the list; you can **Download** and change status (Draft → In Review → Approve/Reject).

---

## Run from Visual Studio or Rider

1. Open **`ContractFlow.slnx`** (or the solution file) in Visual Studio or Rider.
2. Set **ContractFlow.Web** as the startup project (right‑click → **Set as Startup Project** if needed).
3. Press **F5** (or **Run**). The app will start and the browser should open automatically.

---

## Run from VS Code / Cursor

1. Open the **ContractFlow** folder in VS Code/Cursor.
2. Open the terminal (e.g. **Terminal → New Terminal**).
3. Run:

   ```bash
   dotnet run --project src/ContractFlow.Web
   ```

4. Open **https://localhost:5001** (or **http://localhost:5000**) in your browser.

---

## Optional: OpenAI key for real AI analysis

1. Get an API key from [https://platform.openai.com/api-keys](https://platform.openai.com/api-keys).
2. Open **`src/ContractFlow.Web/appsettings.Development.json`**.
3. Add (or merge) this, with your real key:

   ```json
   {
     "OpenAI": {
       "ApiKey": "sk-your-actual-key-here",
       "Model": "gpt-4o-mini"
     }
   }
   ```

4. Restart the app (stop with **Ctrl+C**, then run `dotnet run --project src/ContractFlow.Web` again).  
   “Run AI analysis” will then use OpenAI for summary and risk.

---

## Stop the app

In the terminal where it’s running, press **Ctrl+C**.

---

## If something goes wrong

| Problem | What to try |
|--------|----------------------|
| `dotnet: command not found` | Install .NET 9 SDK and restart the terminal. |
| `NU1301` / “Unable to load the service index” | Check internet; run `dotnet restore` again. |
| Port already in use | Close other apps using 5000/5001, or change the ports in `src/ContractFlow.Web/Properties/launchSettings.json`. |
| Browser won’t open HTTPS | Use **http://localhost:5000** instead. |
| Database errors on first run | Delete `src/ContractFlow.Web/ContractFlow.db` (if it exists) and run the app again so it can recreate the DB. |

If you’re stuck, say what step you’re on and the exact error message (or a screenshot), and we can fix it step by step.
