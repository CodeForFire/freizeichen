# Agent instructions for workflows

Read the root `AGENTS.md` first; this adds the rules for `.github/`.

## GitHub Actions

- Third-party actions are pinned to a full commit SHA of their latest release:
  `uses: owner/action@<sha> # vX.Y.Z`, resolved with
  `gh api repos/<owner>/<action>/releases/latest --jq .tag_name` and
  `gh api repos/<owner>/<action>/git/refs/tags/<tag> --jq .object.sha`.
- `.github/dependabot.yml` keeps the pins and the NuGet packages current.
- `zizmor` audits every workflow (`pipx run zizmor .` locally). Values from `inputs`, `needs` or
  `github.event` reach a `run:` through `env:`, never as `${{ }}` inside the script. Checkouts
  set `persist-credentials: false` unless the job pushes.
