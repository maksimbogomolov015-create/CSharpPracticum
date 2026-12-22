# Git notes

## Task 15 — Basic git

### Commands
git init
git checkout -b feature/git-basics
git merge feature/git-basics
git checkout -b conflict-branch-2
git merge conflict-branch-2
git log --graph --oneline --all

### Output (git log --graph --oneline --all)
* eba7127 (HEAD -> main) fix: resolve conflict in README
|\
| * 88ce8b5 (conflict-branch-2) docs: change from conflict branch
* | 7f8bb11 docs: change from main
|/
* 2c8bcb3 (feature/git-basics) docs: update readme in feature branch
* 0905441 feat: tasks 01-14 level 1

### What I learned
- Как создавать ветки и переключаться между ними.
- Как делать merge и разрешать конфликты вручную.
- Как читать граф истории коммитов.

## Task 35 — Branches & PR

### PR link
https://github.com/maksimbogomolov015-create/CSharpPracticum/pull/1

### Rebase result
a80cb3d Merge pull request #1 from maksimbogomolov015-create/feature/task-35
e8c6a4d docs: task 35 - remove conflict readme artifact
3873bb8 docs: task 35 - add readme in repository root
e534607 feat: tasks 16-34 - level 2 implementations
aad63ae feat: task 35 - add git advanced task stub

### What I learned
- Как создать Pull Request и смержить его (squash).
- Как объединить несколько коммитов через git rebase -i (squash).
- Как работает .editorconfig для единого стиля кода.

## Task 46 — git stash

### Commands
git stash
git stash list
git checkout main
git checkout level-3
git stash pop

### Output (git stash list before pop)
stash@{0}: WIP on level-3: 4e22e9e feat: task 45 - add xUnit tests for library

### What I learned
- git stash прячет незакоммиченные изменения во временный стек
- git stash pop достаёт их обратно и удаляет запись из стека

## Task 47 — Git: rebase -i (squash)

### Commands
git checkout -b feature/squash-demo
git commit -m "docs: squash 1"
git commit -m "docs: squash 2"
git commit -m "docs: squash 3"
git commit -m "docs: squash 4"
git log --oneline  # до
git rebase -i HEAD~4
git log --oneline  # после

### Output before squash
docs: squash 1
docs: squash 2
docs: squash 3
docs: squash 4

### Output after squash
docs: squash 1

### What I learned
- git rebase -i позволяет объединить несколько коммитов в один через squash
- сообщение итогового коммита берётся из первого (pick) и правок в редакторе

## Task 48 — Git: теги (v1.0.0)

### Commands
git tag -a v1.0.0 -m "Release v1.0.0"
git push origin v1.0.0
git tag
git show v1.0.0

### Output (git show v1.0.0)
tag v1.0.0
Tagger: maksimbogomolov015-create <maksimbogomolov015@gmail.com>
Date:   Mon Dec 21 20:36:09 2026 +0300

Release v1.0.0

commit a04c5bc4d558d2b92b2031a0fb646f9b1fd22d4b (HEAD -> main, tag: v1.0.0, ...)
Merge: dad6fa2 8bb001a
Author: maksimbogomolov015-create <maksimbogomolov015@gmail.com>
Date:   Mon Dec 21 20:06:48 2026 +0300

    chore: merge feature/rebase-demo into main

### What I learned
- Аннотированный тег (git tag -a) хранит автора, дату и сообщение
- Теги нужно пушить отдельно: git push origin v1.0.0
- git show v1.0.0 показывает аннотацию и коммит, на который указывает тег

## Task 49 — Git: восстановление через reflog

### Commands
git commit -m "docs: reflog demo"
git reset --hard HEAD~1
git reflog -n 10
git reset --hard 0e2316e
git log --oneline

### Output (git reflog)
4f274ab HEAD@{0}: reset: moving to HEAD~1
0e2316e HEAD@{1}: commit: docs: reflog demo
4f274ab HEAD@{2}: reset: moving to HEAD~1
2e30d1f HEAD@{3}: commit: docs: reflog demo
4f274ab HEAD@{4}: commit: docs: task 48 - add git notes for tags

### Output (git log --oneline)
0e2316e (HEAD -> main) docs: reflog demo
4f274ab docs: task 48 - add git notes for tags
a04c5bc (tag: v1.0.0) chore: merge feature/rebase-demo into main
dad6fa2 docs: task 35 - add rebase result to git notes
8bb001a docs: rebase demo combined

### What I learned
- git reflog хранит историю перемещений HEAD, даже после reset --hard
- удалённый коммит можно восстановить, найдя его хеш в reflog и сделав reset --hard

## Task 50 — Git: симуляция bisect

### Commands
git bisect start
git bisect bad
git bisect good 4590a94
git bisect good  (demo 5 — BUG ещё нет)
git bisect bad   (demo 7 — BUG уже есть)
git bisect bad   (demo 6 — первый плохой)
git bisect reset

### Output
31f0c52 is the first 'bad' commit
commit 31f0c52...
    docs: bisect demo 6

### What I learned
- git bisect — бинарный поиск плохого коммита
- На каждом шаге проверяем состояние и помечаем good/bad
- git bisect reset возвращает HEAD
