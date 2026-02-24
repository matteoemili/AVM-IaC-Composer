#!/usr/bin/env bash
# =============================================================================
# avm-sync.sh
# Performs (or updates) a sparse git checkout of the AVM module tree from
# https://github.com/Azure/bicep-registry-modules so the backend can parse
# module metadata offline without GitHub API rate-limiting.
#
# Usage:
#   ./avm-sync.sh [TARGET_DIR]
#
#   TARGET_DIR defaults to $HOME/.iac-composer/avm-repo
#
# After the first run, set AVM:RepoPath in appsettings.Development.json to
# the TARGET_DIR value printed at the end of this script.
# =============================================================================

set -euo pipefail

REPO_URL="https://github.com/Azure/bicep-registry-modules.git"
DEFAULT_TARGET="$HOME/.iac-composer/avm-repo"
TARGET_DIR="${1:-$DEFAULT_TARGET}"
SPARSE_PATH="avm/res"

echo "──────────────────────────────────────────────────────"
echo " IaCComposer – AVM sparse checkout helper"
echo "──────────────────────────────────────────────────────"
echo " Repo   : $REPO_URL"
echo " Target : $TARGET_DIR"
echo " Path   : $SPARSE_PATH"
echo "──────────────────────────────────────────────────────"

if [ -d "$TARGET_DIR/.git" ]; then
  echo ""
  echo "Existing checkout detected. Fetching latest changes…"
  cd "$TARGET_DIR"
  git fetch --depth=1 origin main
  git checkout FETCH_HEAD -- "$SPARSE_PATH" 2>/dev/null || git sparse-checkout reapply
  echo "Done. Catalog is up to date."
else
  echo ""
  echo "No checkout found. Performing sparse clone (this may take a moment)…"
  mkdir -p "$TARGET_DIR"
  cd "$TARGET_DIR"

  git init
  git remote add origin "$REPO_URL"
  git config core.sparseCheckout true

  # Configure sparse-checkout to pull only avm/res/**
  mkdir -p .git/info
  echo "$SPARSE_PATH/*" > .git/info/sparse-checkout

  # Use --depth=1 to fetch only the latest commit tree
  git fetch --depth=1 origin main
  git checkout FETCH_HEAD

  echo ""
  echo "Sparse checkout complete."
fi

echo ""
echo "──────────────────────────────────────────────────────"
echo " Add the following to backend/src/appsettings.Development.json:"
echo ""
echo '   "AVM": {'
echo "     \"RepoPath\": \"$TARGET_DIR\""
echo '   }'
echo "──────────────────────────────────────────────────────"
