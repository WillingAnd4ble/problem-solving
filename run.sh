#!/usr/bin/env bash
# ./run.sh        -> run once (reads input.txt)
# ./run.sh watch  -> auto re-run on every save of Program.cs or input.txt
# ./run.sh bigo   -> estimate Big-O of Algorithm() (Release build for accurate timing)
cd "$(dirname "$0")"
case "$1" in
  watch) dotnet watch run --no-hot-reload ;;
  bigo)  dotnet run -c Release -- bigo ;;
  *)     dotnet run ;;
esac
