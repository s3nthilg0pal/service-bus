{
  pkgs,
  lib,
  config,
  ...
}:
{
  # https://devenv.sh/languages/
  languages = {
    python = {
      enable = true;
      # Enable venv to allow pip to install packages locally
      venv.enable = true;
    };
  };

  # https://devenv.sh/packages/
  packages = [
    # Ensure standard build tools are available for pip
    pkgs.stdenv.cc.cc.lib
  ];

  enterShell = ''
    echo "Python and pip environment is ready."
    python --version
    pip --version
  '';

  # See full reference at https://devenv.sh/reference/options/
}