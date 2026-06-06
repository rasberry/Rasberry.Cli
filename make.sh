#!/bin/bash
SCRIPT_DIR=$(dirname "$0")

# == list nuget sources
# dotnet nuget list source
# == add local sources
# mkdir "$HOME/.nuget/local" "$HOME/.nuget/symbols"
# dotnet nuget add source "$HOME/.nuget/local" --name "Local Nuget Packages"
# dotnet nuget add source "$HOME/.nuget/symbols" --name "Local Nuget Symbols"
# == report generator
# dotnet tool install -g dotnet-reportgenerator-globaltool

usage() {
	echo "Usage: $0 [command]"
	echo ""
	echo "Commands:"
	echo "$0 cover			 Run tests and generate coverage report."
	echo "$0 pack			  Create nuget package and register package locally."
	echo "$0 depack <version>  Unregister package from local repository (e.g., 1.0.0)."
	exit 1
}

cover() {
	echo "Running tests and generating coverage report..."

	# Navigate to the script directory to ensure relative paths work correctly
	cd "$SCRIPT_DIR" || exit 1

	TEST_RESULTS="TestResults" # don't know why this must not have test/ like the others
	REPORT_PATH="test/$TEST_RESULTS/coverage.cobertura.xml"
	REPORT_TARGET="test/$TEST_RESULTS/report"

	if [[ -d "test/$TEST_RESULTS" ]]; then
		echo "Cleaning old test results directory..."
		rm -rf "test/$TEST_RESULTS"
	fi

	dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Exclude="[xunit*]\*" /p:CoverletOutput="${TEST_RESULTS}/"
	dotnet tool run reportgenerator \
		"-reports:${REPORT_PATH}" \
		"-targetdir:${REPORT_TARGET}" \
		"-reporttypes:HtmlInline";

	echo "Coverage report successfully generated in $REPORT_TARGET"
}

pack() {
	echo "Building NuGet package and registering locally..."

	cd "$SCRIPT_DIR" || exit 1
	NUGETROOT="$HOME/.nuget"

	if ! dotnet pack -c Release; then
		echo "Error running dotnet pack. Aborting."
		exit 1
	fi

	NUPKG_PATTERN="src/bin/Release/*.nupkg"
	SNUPKG_PATTERN="src/bin/Release/*.snupkg"

	install_packages() {
		local pattern="$1"
		local source_dir="$2"
		for nupkg in $pattern; do
			echo "Installing $nupkg to $source_dir"
			dotnet nuget push "$nupkg" -s "$source_dir" || echo "Warning: Failed to install $nupkg."
		done
	}

	install_packages "$NUPKG_PATTERN" "${NUGETROOT}/local"
	install_packages "$SNUPKG_PATTERN" "${NUGETROOT}/symbols"

	echo "Package generation and installation complete."
}

depack() {
	local version="$1"

	if [[ -z "$version" ]]; then
		echo "Error: Missing package version. Usage: $0 depack <version>"
		usage
	fi

	echo "Uninstalling 'Rasberry.Cli' version '$version' from local nuget cache..."
	NUGETROOT="$HOME/.nuget"

	dotnet nuget delete "Rasberry.Cli" "$version" --non-interactive -s "${NUGETROOT}/local"
	dotnet nuget delete "Rasberry.Cli" "$version" --non-interactive -s "${NUGETROOT}/symbols"

	echo "Uninstallation attempt complete for version $version."
}

# ==== main ====

COMMAND=$1
shift # Consume the first argument ($1)

case "$COMMAND" in
	cover|coverage)
		cover
		;;
	pack)
		pack
		;;
	depack)
		depack "$@"
		;;
	*)
		# If no command is provided or an unknown command is given
		if [ -z "$COMMAND" ]; then
			usage
		else
			echo "Error: Unknown command '$COMMAND'"
			usage
		fi
esac
