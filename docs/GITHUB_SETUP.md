# GitHub setup (one time, about 15 minutes)
You already have a GitHub account. These steps create the repository and switch on the pipeline.

## 1. Install git and the GitHub tool (Ubuntu)
```bash
sudo apt-get update
sudo apt-get install -y git gh
git config --global user.name "Zaid Othman"
git config --global user.email "your-github-email@example.com"
```

## 2. Log in to GitHub from the terminal
```bash
gh auth login
```
Choose: **GitHub.com** -> **HTTPS** -> **Yes** (authenticate git) -> **Login with a web browser**.
Copy the one-time code, press Enter, paste the code in the browser page, and confirm.

## 3. Create the repository and upload the project
Run these from the project folder (the one that contains `Dockerfile` and `docker-compose.yml`):
```bash
cd ~/تدريب/5/TrainingApp_Project          # adjust to where you unzipped it
git init -b main
git add .
git status                                 # CHECK: .env and appsettings.Development.json must NOT be listed
git commit -m "Release 1.1.0 - DevOps: CI/CD, containers, observability, docs"
gh repo create trainingapp --public --source=. --push
```
`--public` is needed so that the approval step works on the free plan (see step 5).
**Before you push, check `git status`:** no `.env`, no `appsettings.Development.json`, no `bin/` or `obj/` folders.

## 4. Watch the pipeline run
```bash
gh run watch
```
or open the repository on github.com -> **Actions** tab. The first run takes about 5-10 minutes
(it downloads the SQL Server image). If a job turns red, open it, copy the error text and send it to Claude.

## 5. Switch on the approval control (for criterion P2)
On github.com: repository -> **Settings** -> **Environments** -> **New environment** -> name it `production` ->
tick **Required reviewers** -> add yourself (and your mentor if he has a GitHub account and you add him as a collaborator) -> **Save protection rules**.
From now on, the `release` job waits for **Review deployments -> Approve**.

## 6. Switch on Dependabot (patch management)
Repository -> **Settings** -> **Code security** -> enable **Dependabot alerts** and **Dependabot security updates**.
(The file `.github/dependabot.yml` already configures the weekly version updates.)

## 7. Evidence to capture
See `docs/EVIDENCE_CHECKLIST.md` (P2). Take screenshots of: the green workflow run, the "Waiting for approval" screen,
the approval, and the pushed package under **Packages**.

## If you prefer not to use GitHub
Everything except the pipeline still works locally: `./scripts/run_all_checks.sh` runs the same quality gates on your laptop.
