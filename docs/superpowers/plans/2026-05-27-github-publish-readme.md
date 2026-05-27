# GitHub Publish and README Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Publish the ASP.NET Core MVC assignment project to the provided GitHub repository with professional repository documentation and clean version control setup.

**Architecture:** Keep the application code unchanged and focus on repository packaging. Add a root `README.md` and `.gitignore`, verify the project still builds and tests successfully, then initialize git, commit only intended files, and push to the empty remote repository.

**Tech Stack:** Git, GitHub CLI, ASP.NET Core MVC, Entity Framework Core, SQLite, xUnit

---

### Task 1: Repository Documentation

**Files:**
- Create: `README.md`
- Create: `.gitignore`

- [ ] **Step 1: Write project overview and setup instructions**

Add a `README.md` that covers the project overview, feature set, architecture, data model, prerequisites, setup, run steps, tests, and repository structure.

- [ ] **Step 2: Add repository hygiene rules**

Create a `.gitignore` that excludes .NET build artifacts, editor files, macOS files, and local SQLite databases.

- [ ] **Step 3: Verify documentation reflects the actual project**

Confirm the README matches the existing controllers, models, views, and local run flow.

### Task 2: Technical Verification

**Files:**
- Modify: none
- Test: existing test suite

- [ ] **Step 1: Run automated tests**

Run: `dotnet test UniversityAssignment.slnx`

Expected: all tests pass.

- [ ] **Step 2: Confirm the application starts**

Run: `cd UniversityAssignment.Web && ASPNETCORE_URLS=http://localhost:5080 dotnet run`

Expected: application listens on `http://localhost:5080`.

### Task 3: Git Initialization and Publish

**Files:**
- Create: `.git/` metadata

- [ ] **Step 1: Initialize git repository**

Run: `git init -b main`

- [ ] **Step 2: Add remote**

Run: `git remote add origin git@github.com:yousefdiab611/Final_Practical_Project---Windows-Programming-2.git`

- [ ] **Step 3: Stage intended files only**

Stage the project source, docs, solution, and repository metadata while excluding ignored files.

- [ ] **Step 4: Commit**

Run: `git commit -m "Initial project publish"`

- [ ] **Step 5: Push**

Run: `git push -u origin main`

Expected: remote branch is created successfully.
