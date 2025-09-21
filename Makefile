.PHONY: build
build:
	dotnet build
	cp bin/Debug/net461/NoSpidersUnderMine.dll .

.PHONY: install
install: build
	cp NoSpidersUnderMine.dll ${HOME}/.steam/debian-installation/steamapps/common/UnderMine/BepInEx/plugins
