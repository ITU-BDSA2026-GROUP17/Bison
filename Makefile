.PHONY: all build clean zip ci dafny run coverage-report

NET_VERSION := net8.0
BUILD_PROJECT := Bison.Razor
BASE_PATH := src/$(BUILD_PROJECT)/
OS := linux win osx
ARCH := x64 arm64
PLATFORMS := $(foreach os,$(OS),$(foreach arch,$(ARCH),$(os)-$(arch)))

get_ext = $(if $(filter win-%,$(1)),.exe)

TARGETS := $(foreach platform,$(PLATFORMS),$(BASE_PATH)bin/Release/$(NET_VERSION)/$(platform)/publish/$(BUILD_PROJECT)$(call get_ext,$(platform)))

ifdef BISON_VERSION
version := $(BISON_VERSION:v%=%)
else
version := 0.0.0
endif

run:
	BISONDBPATH="$$(pwd)/bison.db" dotnet run --project ${BASE_PATH}${BUILD_PROJECT}.csproj --launch-profile https

all: build

${BASE_PATH}bin/Release/${NET_VERSION}/%/publish/$(BUILD_PROJECT): ${BASE_PATH}Program.cs ${BASE_PATH}${BUILD_PROJECT}.csproj
	@echo "Publishing for $*..."
	dotnet publish ${BASE_PATH} -c Release -r $* -p:FileVersion=${version}

${BASE_PATH}bin/Release/${NET_VERSION}/win-%/publish/$(BUILD_PROJECT).exe: ${BASE_PATH}Program.cs ${BASE_PATH}${BUILD_PROJECT}.csproj
	@echo "Publishing for win-$*..."
	dotnet publish ${BASE_PATH} -c Release -r win-$* -p:FileVersion=${version}

dafny:
	dotnet dafny translate cs --include-runtime src/Bison.Verified/*.dfy --output src/Bison.Verified/Generated.cs

coverage-report: $(wildcard test/**/coverage.cobertura.xml)
	@dotnet tool restore
	dotnet reportgenerator -reports:"test/**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html

build: $(TARGETS)
	@echo $(TARGETS)

zip:
	rm -rf dist/*.zip
	@mkdir -p dist
	$(foreach platform,$(PLATFORMS),\
		(ext="$(call get_ext,$(platform))"; CURRENT="$$(pwd)"; \
		cd ${BASE_PATH}bin/Release/$(NET_VERSION)/$(platform)/publish && zip -r -9 -J $$CURRENT/dist/bison-$(platform).zip ./*); \
	)

ci: build zip

clean:
	rm -rf ./src/**/bin/ ./src/**/obj/ ./test/**/bin/ ./test/**/obj/ ./test/**/coverage/ ./coverage-report/ ./StrykerOutput/ ./dist/*.zip
