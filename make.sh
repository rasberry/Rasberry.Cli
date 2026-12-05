#!/usr/bin/env bash

function cover {
	# Coverage: https://github.com/jke94/NetCoreCoverage
	# Report generator: https://github.com/danielpalme/ReportGenerator

	# Change to script directory
	cd "$(dirname "$0")" || exit 1

	# Remove previous test results if they exist
	if [[ -d "test/TestResults" ]]; then
		rm -rf "test/TestResults"
	fi

	# Run tests with coverage
	dotnet test \
		-p:CollectCoverage=true \
		-p:CoverletOutputFormat=cobertura \
		-p:Exclude="[xunit*]*" \
		-p:CoverletOutput="TestResults/" \
		-p:ExcludeByAttribute="GeneratedCodeAttribute"

	# Generate HTML report
	dotnet reportgenerator \
		-reports:"test/TestResults/coverage.cobertura.xml" \
		-targetdir:"test/TestResults/report" \
		-reporttypes:HtmlInline
}

function publish {
	dotnet msbuild /t:PublishAll /p:Configuration=Release
	# dotnet publish -c Release --framework "net8.0"
}

function pack {
	dotnet pack -c Release

	# put packages in existing .nuget folder
	for i in ./src/bin/Release/*.nupkg; do
		[ -f "$i" ] || break
		echo "Installing $i"
		dotnet nuget push "$i" -s "/home/rasberry/.nuget/local"
		trash "$i"
	done

	# doesn't work.. don't know why
	for i in ./src/bin/Release/*.snupkg; do
		[ -f "$i" ] || break
		# echo "Installing $i"
		# dotnet nuget push "$i" -s "/home/rasberry/.nuget/symbols"
		trash "$i"
	done
}

# main =========================================================================
if [[ -z "$1" ]]; then
	echo "Usage:"
	echo "$(basename "$0") cover             run coverage"
	echo "$(basename "$0") publish           compile release version"
	echo "$(basename "$0") pack              make and install nuget package"
else
	"$1" "${@:2}"
fi
