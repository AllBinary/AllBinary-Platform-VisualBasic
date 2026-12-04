#!/usr/bin/env bash

# Compiles the Visual Basic .NET files the VB converter generated with the .NET SDK VB compiler (dotnet vbc.dll) to a
# library. Every converted file is Namespace AllBinary, so the files of a project are compiled together (the classes
# can use each other in any order, like Java). The hand written runtime is compiled the same way to AllBinaryJava.dll
# (cached by its content). The project library references the runtime and the libraries of the dependencies
# (META-INF/vb/lib of their jars, like F#).
# This project's sources are written to <output>/src and its library to <output>/lib/<artifactId>.dll.
# Arguments: source_dir output_dir object_dir dependency_dir runtime_dir compiler "flags" artifactId fail_on_error

set -uo pipefail

export PATH="/usr/local/bin:/usr/bin:/bin:$PATH"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1

source_dir="$(cygpath -u "$1")"
output_dir="$(cygpath -u "$2")"
object_dir="$(cygpath -u "$3")"
dependency_dir="$(cygpath -u "$4")"
runtime_dir="$(cygpath -u "$5")"
compiler="$(cygpath -u "$6")"
read -r -a compiler_flags <<< "$7"
artifact="$8"
fail_on_error="${9:-true}"

if [ ! -d "$source_dir" ]; then
    echo "No VB sources: $source_dir"
    exit 0
fi

rm -rf "$output_dir" "$object_dir"
mkdir -p "$output_dir/src" "$output_dir/lib" "$object_dir"
cp -R "$source_dir/." "$output_dir/src/"

# The VB compiler of the .NET SDK next to dotnet.exe (8.0 first) and the reference assemblies of its runtime
dotnet_root="$(dirname "$compiler")"
vbc=""
for sdk in "$dotnet_root"/sdk/8.0.* "$dotnet_root"/sdk/9.0.*; do
    if [ -f "$sdk/Roslyn/bincore/vbc.dll" ] && [ -z "$vbc" ]; then vbc="$sdk/Roslyn/bincore/vbc.dll"; fi
done
if [ -z "$vbc" ]; then
    echo "No VB compiler (sdk/*/Roslyn/bincore/vbc.dll) under $dotnet_root" >&2
    exit 1
fi
reference_dir="$(ls -d "$dotnet_root"/packs/Microsoft.NETCore.App.Ref/8.0.*/ref/net8.0 2>/dev/null | tail -1)"

short_tree="$(mktemp -d /tmp/vbcheckXXXXXX)"
trap 'rm -rf "$short_tree"' EXIT
# Option Strict Off (the files say it too), unchecked integer arithmetic like Java (-removeintchecks+), no My namespace,
# warnings off (Java code shadows and hides members on purpose)
{
    echo "-nologo"
    echo "-nostdlib"
    echo "-target:library"
    echo "-optimize+"
    echo "-removeintchecks+"
    echo "-optionstrict-"
    echo "-optioninfer-"
    echo "-nowarn"
    echo "-utf8output"
    echo '-define:_MYTYPE="Empty"'
    echo "\"-vbruntime:$(cygpath -m "$reference_dir/Microsoft.VisualBasic.Core.dll")\""
    for reference in "$reference_dir"/*.dll; do echo "\"-r:$(cygpath -m "$reference")\""; done
} > "$short_tree/references.rsp"

# The response file lines of the .vb files of a folder
source_lines() {
    find "$1" -type f -name '*.vb' | sort | while read -r file; do echo "\"$(cygpath -m "$file")\""; done
}

compile() {
    local output="$1"
    local sources="$2"
    shift 2
    "$compiler" "$(cygpath -m "$vbc")" -noconfig @"$(cygpath -m "$short_tree/references.rsp")" ${project_flags:+"${compiler_flags[@]}"} -out:"$(cygpath -m "$output")" "$@" @"$(cygpath -m "$sources")" 2>&1 | tr -d '\r'
    return "${PIPESTATUS[0]}"
}

# The error lines of the compiler (vbc writes a source line and a marker line after each)
show_errors() {
    echo "$1" | grep -E ': error ' | head -${VB_ERROR_LINES:-60}
}

# The runtime library, compiled once for each runtime content
source_lines "$runtime_dir" > "$short_tree/runtime.rsp"
runtime_hash="$(find "$runtime_dir" -type f -name '*.vb' | sort | xargs cat | md5sum | cut -d' ' -f1)"
runtime_cache="/tmp/vb_runtime_cache/$runtime_hash"
runtime_dll="$runtime_cache/AllBinaryJava.dll"
if [ ! -f "$runtime_dll" ]; then
    mkdir -p "$runtime_cache"
    runtime_output="$(compile "$short_tree/AllBinaryJava.dll" "$short_tree/runtime.rsp")"
    if [ ! -f "$short_tree/AllBinaryJava.dll" ]; then
        show_errors "$runtime_output"
        echo "VB runtime build failed: $runtime_dir" >&2
        exit 1
    fi
    cp "$short_tree/AllBinaryJava.dll" "$runtime_dll"
fi
cp "$runtime_dll" "$output_dir/lib/"

# The libraries of the dependencies: lib/ has the library of each dependency jar (fresh from the reactor or the local
# repository), closure/ the libraries each one was compiled with (a dependency of an optional dependency is not unpacked
# by Maven; a copy can be older). A library of lib/ wins over a copy of closure/.
dep_libs="$short_tree/dependency_libraries"
mkdir -p "$dep_libs"
[ -d "$dependency_dir/closure" ] && cp "$dependency_dir"/closure/*.dll "$dep_libs/" 2>/dev/null
# The unpack folder keeps the files of earlier builds: a library of lib/ is used only when its jar was unpacked by this
# build (a marker of the dependency plugin for its artifactId), else a closure/ copy is used.
markers_dir="$(cd "$dependency_dir/../../.." 2>/dev/null && pwd)/dependency-maven-plugin-markers"
if [ -d "$dependency_dir/lib" ]; then
    for library in "$dependency_dir"/lib/*.dll; do
        [ -f "$library" ] || continue
        name="$(basename "$library" .dll)"
        if [ "$name" = "AllBinaryJava" ] || [ ! -d "$markers_dir" ] || ls "$markers_dir" | grep -q -- "-$name-jar-"; then
            cp "$library" "$dep_libs/"
        fi
    done
fi

own_count="$(find "$source_dir" -type f -name '*.vb' | wc -l)"
echo "VB files: $own_count"
if [ "$own_count" = "0" ]; then
    echo "VB checked: $artifact"
    exit 0
fi

# Platform variants are projects with the same classes for different platforms (LogJ2ME, LogJ2SE, LogNoPlatform...);
# Java uses the one on the class path. In .NET a class is its assembly name plus its name, so every project of a variant
# group is compiled to one assembly name (the group) and a project references only one library of a group: its direct
# dependency when it has one (the F# rules). The library file keeps the artifactId name.
variant_group() {
    case "$1" in
        LogJ2MEJavaLibraryVB|LogJ2SEJavaLibraryVB|LogNoPlatformJavaLibraryVB|LogAndroidJavaLibraryVB|LogiOSJavaLibraryVB|LogPlayNJavaLibraryVB|LogPlayN2JavaLibraryVB) echo "AllBinaryVariantLog" ;;
        J2MEForJ2MEJavaLibraryVB|J2SEForJ2MEJavaLibraryVB) echo "AllBinaryVariantForJ2ME" ;;
        OpenGLESBaseJ2MEJavaLibraryVB|OpenGLESBaseJavaLibraryVB|OpenGLNoneOther2JavaLibraryVB) echo "AllBinaryVariantOpenGLESBase" ;;
        OpenGLJ2MENoneJavaLibraryVB|OpenGLNoneJavaLibraryVB) echo "AllBinaryVariantOpenGLNone" ;;
        OpenGLESNullImageJ2MEJavaLibraryVB|OpenGLESNullImageJavaLibraryVB) echo "AllBinaryVariantOpenGLESNullImage" ;;
        NoTouchButtonJavaLibraryVB|TouchButtonJavaLibraryVB) echo "AllBinaryVariantTouchButton" ;;
        JSEGyroSensorJavaLibraryVB|NoSensorJavaLibraryVB) echo "AllBinaryVariantSensor" ;;
        BasicPlayerJavaLibraryVB|BasicPlayerMIDP2JavaLibraryVB) echo "AllBinaryVariantBasicPlayer" ;;
        GameInputPCKeyOnlyJavaLibraryVB|GameInputPCMotionJavaLibraryVB|GameInputMEKeyOnlyJavaLibraryVB|GameInputMEMotionJavaLibraryVB) echo "AllBinaryVariantGameInput" ;;
        FileLicenseInitInfoJavaLibraryVB|HardCodedLicenseInitInfoJavaLibraryVB) echo "AllBinaryVariantLicenseInitInfo" ;;
        # VB reports a class that two referenced libraries have as ambiguous (F# takes the last one), so these variants
        # are groups too
        LoggingNoneVB|LoggingJ2MEAllVB|LoggingJ2MEExceptionVB) echo "AllBinaryVariantLogging" ;;
        ExceptionHTMLJavaLibraryVB|J2MEExceptionLibraryVB|J2SEExceptionLibraryVB) echo "AllBinaryVariantException" ;;
        # TsUtil: TempBase and NoneOnly each have one (the direct dependency wins, like the Java class path)
        TempBaseJavaLibraryVB|NoneOnlyJavaLibraryVB) echo "AllBinaryVariantTsUtil" ;;
        *) echo "$1" ;;
    esac
}

references=("-r:$(cygpath -m "$runtime_dll")")
own_group="$(variant_group "$artifact")"
pom="$(cd "$source_dir/../../.." 2>/dev/null && pwd)/pom.xml"
direct=""
if [ -f "$pom" ]; then
    direct="$(perl -0ne 's/<!--.*?-->//gs; s/<build>.*//s; while (/<dependency>.*?<artifactId>([^<]+)<\/artifactId>.*?<\/dependency>/gs) { print "$1\n"; }' "$pom" | awk '!seen[$0]++')"
fi
# The library chosen for each variant group.
# Tier 3 (Beef/AngelScript precedent, Java class path order): the pom writes the Java class path of the dependencies
# (dependency:build-classpath, target/vb-classpath.txt); the library of a group whose jar (or reactor classes folder,
# META-INF/vb/lib/<artifactId>.dll) comes first in it is chosen, like Java where the first class path entry wins.
# Without that file (or for a group not on the class path: closure/ copies of optional dependencies) the Tier 4 rules:
# the direct dependency of the group (the first one of the pom), else the first library of the group, and J2SEForJ2ME
# wins the ForJ2ME group when it is there (F# rule).
chosen=" "
classpath_file="$(dirname "$object_dir")/vb-classpath.txt"
classpath_chosen=" "
if [ -f "$classpath_file" ]; then
    : > "$object_dir/classpath_libraries.txt"
    while IFS= read -r entry; do
        [ -z "$entry" ] && continue
        entry_u="$(cygpath -u "$entry")"
        if [ -f "$entry_u" ]; then
            unzip -Z1 "$entry_u" 'META-INF/vb/lib/*.dll' 2>/dev/null | tr -d '\r'
        elif [ -d "$entry_u/META-INF/vb/lib" ]; then
            (cd "$entry_u" && ls META-INF/vb/lib/*.dll 2>/dev/null)
        fi | sed -n 's#^META-INF/vb/lib/\([^/]*\)\.dll$#\1#p' | grep -v '^AllBinaryJava$' >> "$object_dir/classpath_libraries.txt"
    done < <(tr ';' '\n' < "$classpath_file" | tr -d '\r')
    while IFS= read -r name; do
        [ -f "$dep_libs/$name.dll" ] || continue
        group="$(variant_group "$name")"
        [ "$group" = "$name" ] && continue
        case "$classpath_chosen" in *" $group="*) continue ;; esac
        classpath_chosen="$classpath_chosen$group=$name "
    done < "$object_dir/classpath_libraries.txt"
    echo "VB variant libraries in Java class path order:${classpath_chosen% }"
fi
for name in $(echo "$direct" | tac); do
    [ -f "$dep_libs/$name.dll" ] || continue
    group="$(variant_group "$name")"
    [ "$group" = "$name" ] && continue
    chosen="$(echo "$chosen" | sed "s/ $group=[^ ]* / /") $group=$name "
done
for library in "$dep_libs"/*.dll; do
    [ -f "$library" ] || continue
    name="$(basename "$library" .dll)"
    group="$(variant_group "$name")"
    [ "$group" = "$name" ] && continue
    echo "$chosen" | grep -q " $group=" || chosen="$chosen$group=$name "
done
if [ -f "$dep_libs/J2SEForJ2MEJavaLibraryVB.dll" ]; then
    chosen="$(echo "$chosen" | sed "s/ AllBinaryVariantForJ2ME=[^ ]* / /") AllBinaryVariantForJ2ME=J2SEForJ2MEJavaLibraryVB "
fi
# The Java class path order wins over the Tier 4 rules
for pair in $classpath_chosen; do
    chosen="$(echo "$chosen" | sed "s/ ${pair%%=*}=[^ ]* / /") $pair "
done
for library in "$dep_libs"/*.dll; do
    [ -f "$library" ] || continue
    name="$(basename "$library" .dll)"
    [ "$name" = "AllBinaryJava" ] && continue
    [ "$name" = "$artifact" ] && continue
    group="$(variant_group "$name")"
    [ "$group" = "$own_group" ] && continue
    [ "$group" != "$name" ] && ! echo "$chosen" | grep -q " $group=$name " && continue
    references+=("-r:$(cygpath -m "$library")")
done

source_lines "$source_dir" > "$short_tree/project.rsp"
project_flags=true
output="$(compile "$short_tree/$own_group.dll" "$short_tree/project.rsp" "${references[@]}")"
echo "$output" > "$object_dir/vbc.log"
[ -f "$short_tree/$own_group.dll" ] && [ "$own_group" != "$artifact" ] && mv "$short_tree/$own_group.dll" "$short_tree/$artifact.dll"
# Tier 3 hidden-error rule: vbc writes no library when it reports an error, and every error is counted here (-nowarn only
# drops warnings); a library next to an error line (never seen) is not trusted
error_count="$(echo "$output" | grep -c -E ': error |error BC[0-9]+')"
if [ -f "$short_tree/$artifact.dll" ] && [ "$error_count" != "0" ]; then
    echo "VB library written with $error_count error lines: not used"
    rm -f "$short_tree/$artifact.dll"
fi
if [ -f "$short_tree/$artifact.dll" ]; then
    # The libraries this one was compiled with go into the jar too: a project that uses this library needs the libraries
    # of the types in its signatures, also the ones of optional Maven dependencies (not transitive)
    for library in "$dep_libs"/*.dll; do
        [ -f "$library" ] && mkdir -p "$output_dir/closure" && cp "$library" "$output_dir/closure/"
    done
    cp "$short_tree/$artifact.dll" "$output_dir/lib/"
    echo "VB checked: $artifact"
    exit 0
fi
show_errors "$output"
echo "VB errors: $(echo "$output" | grep -c ': error ')"
echo "VB build failed: $artifact" >&2
if [ "$fail_on_error" = "true" ]; then
    exit 1
fi
exit 0
