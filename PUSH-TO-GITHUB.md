# Push ContractFlow to GitHub

## 1. Create the repo on GitHub

1. Go to [github.com/new](https://github.com/new).
2. **Repository name:** `ContractFlow` (or `ContractFlow-AI` if you prefer).
3. **Description (optional):** `AI-powered contract & document intelligence — ASP.NET Core MVC, .NET 9, OpenAI`.
4. Choose **Public**.
5. **Do not** add a README, .gitignore, or license (we already have them).
6. Click **Create repository**.

## 2. Open terminal in the ContractFlow folder

```bash
cd /Users/mohammedriyan/Projects/GitTime/ContractFlow
```

## 3. One commit today, then push (main + develop)

Use **one commit** for the first push. We use two branches: **main** (stable) and **develop** (day-to-day work).

```bash
git init
git add .
git status
git commit -m "Initial commit: ContractFlow — AI contract & document intelligence"
git branch -M main
git remote add origin https://github.com/riyanmohmmeed-dev/ContractFlow.git
git push -u origin main

git checkout -b develop
git push -u origin develop
```

- **main** — stable; use for releases or when something is ready to show.
- **develop** — do your daily work here; merge into `main` when a feature is done.

That’s it for today. On another day, work on `develop`, commit, push; then merge to `main` when you’re ready.

If GitHub asks for auth, use a **Personal Access Token** (Settings → Developer settings → Personal access tokens) as the password when prompted.

## 4. Done

Your repo will be at: **https://github.com/YOUR_USERNAME/ContractFlow**
