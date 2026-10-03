{
  description = "SuperShopInvoicer";

  inputs = {
    nixpkgs.url = "https://channels.nixos.org/nixpkgs-unstable/nixexprs.tar.zst";
  };

  outputs = inputs: {
    devShells = builtins.mapAttrs (system: pkgs: {
      default = pkgs.mkShell {
        buildInputs = with pkgs; [
          dotnet-sdk_10
          omnisharp-roslyn
        ];
      };
    }) inputs.nixpkgs.legacyPackages;
  };
}
