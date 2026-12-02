# YA-MS per Homebrew (Mac). Va nel repository ic8tem/homebrew-tap, in Casks/ya-ms.rb.
# Installazione: brew install --cask ic8tem/tap/ya-ms
# Il programma si aggiorna da solo (auto_updates): la cask scarica sempre l'ultima Release.
cask "ya-ms" do
  arch arm: "apple-silicon", intel: "intel"

  version :latest
  sha256 :no_check

  url "https://github.com/ic8tem/YA-MS/releases/latest/download/YA-MS-mac-#{arch}-app.zip"
  name "YA-MS"
  desc "Meteor shower efficiency for amateur radio meteor scatter"
  homepage "https://github.com/ic8tem/YA-MS"

  auto_updates true
  depends_on macos: ">= :big_sur"

  # in ~/YA-MS come con "Installa YA-MS.command": la cartella data nasce accanto a YA-MS.app
  app "YA-MS.app", target: "#{Dir.home}/YA-MS/YA-MS.app"

  postflight do
    system_command "/usr/bin/xattr", args: ["-dr", "com.apple.quarantine", "#{Dir.home}/YA-MS/YA-MS.app"]
  end

  caveats <<~EOS
    YA-MS is in ~/YA-MS (data folder next to YA-MS.app).
    YA-MS si trova in ~/YA-MS (con la cartella data accanto a YA-MS.app).
  EOS
end
