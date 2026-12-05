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
    # Per class path entry (in order): its library, the entry (jar or classes folder) and its sources (META-INF/vb/src)
    : > "$object_dir/classpath_entries.txt"
    : > "$object_dir/classpath_sources.txt"
    while IFS= read -r entry; do
        [ -z "$entry" ] && continue
        entry_u="$(cygpath -u "$entry")"
        if [ -f "$entry_u" ]; then
            unzip -Z1 "$entry_u" 'META-INF/vb/lib/*.dll' 'META-INF/vb/src/*' 2>/dev/null | tr -d '\r' > "$short_tree/entry_files.txt"
        elif [ -d "$entry_u/META-INF/vb" ]; then
            (cd "$entry_u" && find META-INF/vb/lib META-INF/vb/src -type f 2>/dev/null) > "$short_tree/entry_files.txt"
        else
            continue
        fi
        library="$(sed -n 's#^META-INF/vb/lib/\([^/]*\)\.dll$#\1#p' "$short_tree/entry_files.txt" | grep -v '^AllBinaryJava$' | head -1)"
        [ -z "$library" ] && continue
        echo "$library" >> "$object_dir/classpath_libraries.txt"
        printf '%s\t%s\n' "$library" "$entry_u" >> "$object_dir/classpath_entries.txt"
        sed -n 's#^META-INF/vb/src/\(.*\.vb\)$#\1#p' "$short_tree/entry_files.txt" | sed "s#^#$library\t#" >> "$object_dir/classpath_sources.txt"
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
direct_groups=" "
for name in $(echo "$direct" | tac); do
    [ -f "$dep_libs/$name.dll" ] || continue
    group="$(variant_group "$name")"
    [ "$group" = "$name" ] && continue
    chosen="$(echo "$chosen" | sed "s/ $group=[^ ]* / /") $group=$name "
    direct_groups="$direct_groups$group "
done
for library in "$dep_libs"/*.dll; do
    [ -f "$library" ] || continue
    name="$(basename "$library" .dll)"
    group="$(variant_group "$name")"
    [ "$group" = "$name" ] && continue
    echo "$chosen" | grep -q " $group=" || chosen="$chosen$group=$name "
done
# The Java class path order chooses the group when no direct dependency does (Maven lists a transitive TouchButton before
# the direct NoTouchButton; Java keeps both jars, a VB.NET group references one library, so the direct one keeps the
# classes the project uses: F# precedent)
for pair in $classpath_chosen; do
    case "$direct_groups" in *" ${pair%%=*} "*) continue ;; esac
    chosen="$(echo "$chosen" | sed "s/ ${pair%%=*}=[^ ]* / /") $pair "
done
# F# rule: J2SEForJ2ME wins the ForJ2ME group whenever it is there (its TsUtil with gc; fields typed TsUtil in other
# libraries bind the AllBinaryVariantForJ2ME assembly)
if [ -f "$dep_libs/J2SEForJ2MEJavaLibraryVB.dll" ]; then
    chosen="$(echo "$chosen" | sed "s/ AllBinaryVariantForJ2ME=[^ ]* / /") AllBinaryVariantForJ2ME=J2SEForJ2MEJavaLibraryVB "
fi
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

# Tier 3, the Java class path order for classes (Beef precedent: the first class path entry wins): VB.NET reports a class
# that two referenced libraries have as ambiguous (TsUtil of J2MEOnly and TempBase, the identical NullImage of NullJ2ME and
# microemu-midp). A referenced library whose source files (META-INF/vb/src, one class per file) an earlier class path entry
# that is referenced too also has is replaced by a copy compiled without those files (same assembly name, the references
# it was compiled with: META-INF/vb/references.txt), cached by content like the runtime.
if [ -s "$object_dir/classpath_sources.txt" ]; then
    referenced_names=" "
    for reference in "${references[@]}"; do
        name="$(basename "${reference#-r:}" .dll)"
        referenced_names="$referenced_names$name "
    done
    # A referenced library that is not on the Java class path (a closure/ copy: an optional dependency of a dependency)
    # is not visible to Java at all: it comes after every class path entry (its jar from the local repository)
    repository="$(sed -n 's#^[^\t]*\t\(.*\)/org/allbinary/.*#\1#p' "$object_dir/classpath_entries.txt" | head -1)"
    # In a reactor build the class path has target/*.jar entries: the local repository of the Maven settings
    if [ -z "$repository" ] && [ -f "$HOME/.m2/settings.xml" ]; then
        repository="$(sed -n 's#.*<localRepository>\([^<]*\)</localRepository>.*#\1#p' "$HOME/.m2/settings.xml" | head -1)"
        [ -n "$repository" ] && repository="$(cygpath -u "$repository")"
    fi
    [ -z "$repository" ] && repository="$HOME/.m2/repository"
    for name in $referenced_names; do
        [ "$name" = "AllBinaryJava" ] && continue
        grep -q "^$name	" "$object_dir/classpath_entries.txt" && continue
        jar="$repository/org/allbinary/$name/1.0.0-SNAPSHOT/$name-1.0.0-SNAPSHOT.jar"
        [ -n "$repository" ] && [ -f "$jar" ] || continue
        printf '%s\t%s\n' "$name" "$jar" >> "$object_dir/classpath_entries.txt"
        unzip -Z1 "$jar" 'META-INF/vb/src/*' 2>/dev/null | tr -d '\r' | sed -n 's#^META-INF/vb/src/\(.*\.vb\)$#\1#p' | sed "s#^#$name\t#" >> "$object_dir/classpath_sources.txt"
    done
    # J2SEForJ2ME ranks first (the F# rule above: other libraries bind its TsUtil)
    { grep "^J2SEForJ2MEJavaLibraryVB	" "$object_dir/classpath_sources.txt"; grep -v "^J2SEForJ2MEJavaLibraryVB	" "$object_dir/classpath_sources.txt"; } > "$object_dir/classpath_sources_ranked.txt"
    mv "$object_dir/classpath_sources_ranked.txt" "$object_dir/classpath_sources.txt"
    awk -F'\t' -v refs="$referenced_names" 'index(refs, " " $1 " ") { if (!($2 in first)) { first[$2] = $1 } else if (first[$2] != $1) { print $1 "\t" $2 "\t" first[$2] } }' "$object_dir/classpath_sources.txt" > "$object_dir/classpath_shadowed.txt"
    for library_name in $(cut -f1 "$object_dir/classpath_shadowed.txt" | sort -u); do
        entry_u="$(awk -F'\t' -v n="$library_name" '$1 == n { print $2; exit }' "$object_dir/classpath_entries.txt")"
        shadowed="$(awk -F'\t' -v n="$library_name" '$1 == n { print $2 }' "$object_dir/classpath_shadowed.txt" | sort)"
        winners="$(awk -F'\t' -v n="$library_name" '$1 == n { print $3 }' "$object_dir/classpath_shadowed.txt" | sort -u | tr '\n' ' ')"
        echo "VB class path shadowed files of $library_name: $(echo "$shadowed" | wc -l) (first in: ${winners% })"
        original="$dep_libs/$library_name.dll"
        [ -f "$original" ] || continue
        # Every file of the library is shadowed: Java sees none of its classes, so it is not referenced
        all_count="$(awk -F'\t' -v n="$library_name" '$1 == n' "$object_dir/classpath_sources.txt" | sort -u | wc -l)"
        if [ "$all_count" = "$(echo "$shadowed" | wc -l)" ]; then
            echo "VB class path: every file of $library_name is shadowed: not referenced"
            for index in "${!references[@]}"; do
                [ "${references[$index]}" = "-r:$(cygpath -m "$original")" ] && unset 'references[index]'
            done
            references=("${references[@]}")
            continue
        fi
        key="$( { md5sum < "$original"; echo "$shadowed"; } | md5sum | cut -d' ' -f1)"
        filtered_dll="/tmp/vb_filtered_cache/$key/$library_name.dll"
        if [ ! -f "$filtered_dll" ]; then
            filtered_tree="$short_tree/filtered_$library_name"
            mkdir -p "$filtered_tree"
            if [ -f "$entry_u" ]; then
                unzip -o -qq "$entry_u" 'META-INF/vb/src/*' 'META-INF/vb/references.txt' -d "$filtered_tree" > /dev/null 2>&1
            else
                mkdir -p "$filtered_tree/META-INF/vb"
                cp -R "$entry_u/META-INF/vb/src" "$filtered_tree/META-INF/vb/" 2>/dev/null
                cp "$entry_u/META-INF/vb/references.txt" "$filtered_tree/META-INF/vb/" 2>/dev/null
            fi
            echo "$shadowed" | while IFS= read -r path; do rm -f "$filtered_tree/META-INF/vb/src/$path"; done
            source_lines "$filtered_tree/META-INF/vb/src" > "$short_tree/filtered_$library_name.rsp"
            # The copy compiles with this project's references as resolved so far (they hold the class path copies made
            # before it and the libraries that win the left out files, such as TrigBase's PositionStrings for BaseMath's
            # own uses), without the library itself
            filtered_references=()
            for reference in "${references[@]}"; do
                [ "$(basename "${reference#-r:}" .dll)" = "$library_name" ] || filtered_references+=("$reference")
            done
            for name in $winners; do
                case " ${filtered_references[*]} " in *"/$name.dll "*) ;; *) [ -f "$dep_libs/$name.dll" ] && filtered_references+=("-r:$(cygpath -m "$dep_libs/$name.dll")") ;; esac
            done
            filtered_group="$(variant_group "$library_name")"
            filtered_output="$(compile "$filtered_tree/$filtered_group.dll" "$short_tree/filtered_$library_name.rsp" "${filtered_references[@]}")"
            if [ -f "$filtered_tree/$filtered_group.dll" ]; then
                mkdir -p "$(dirname "$filtered_dll")"
                cp "$filtered_tree/$filtered_group.dll" "$filtered_dll"
            else
                show_errors "$filtered_output"
                echo "VB class path copy of $library_name failed: the full library stays referenced"
                continue
            fi
        fi
        for index in "${!references[@]}"; do
            [ "${references[$index]}" = "-r:$(cygpath -m "$original")" ] && references[$index]="-r:$(cygpath -m "$filtered_dll")"
        done
    done
fi

source_lines "$source_dir" > "$short_tree/project.rsp"
# Tier 3, identical duplicate definitions (C# precedent: a class identical to one in a dependency is not compiled): a
# source file that a referenced dependency library also has at the same path with the same code (comments aside, such as
# NullImage of NullJ2ME and microemu-midp) is left out, so the class has one assembly and dependents see no ambiguity.
# It is also left out of this jar's sources (META-INF/vb/src).
if [ -s "$object_dir/classpath_sources.txt" ] && [ -d "$dependency_dir/src" ]; then
    referenced_names=" "
    for reference in "${references[@]}"; do
        referenced_names="$referenced_names$(basename "${reference#-r:}" .dll) "
    done
    : > "$object_dir/identical_dropped.txt"
    (cd "$source_dir" && find . -type f -name '*.vb' | sed 's#^\./##') | while IFS= read -r path; do
        [ -f "$dependency_dir/src/$path" ] || continue
        awk -F'\t' -v p="$path" -v refs="$referenced_names" '$2 == p && index(refs, " " $1 " ") { found = 1 } END { exit !found }' "$object_dir/classpath_sources.txt" || continue
        if cmp -s <(grep -v -E "^[[:space:]]*'" "$source_dir/$path" | tr -d '\r') <(grep -v -E "^[[:space:]]*'" "$dependency_dir/src/$path" | tr -d '\r'); then
            echo "$path"
        fi
    done > "$object_dir/identical_dropped.txt"
    if [ -s "$object_dir/identical_dropped.txt" ]; then
        echo "VB identical duplicate definitions left out (a dependency has them): $(tr '\n' ' ' < "$object_dir/identical_dropped.txt")"
        while IFS= read -r path; do
            grep -v -F "/$path\"" "$short_tree/project.rsp" > "$short_tree/project.rsp.tmp"; mv "$short_tree/project.rsp.tmp" "$short_tree/project.rsp"
            rm -f "$output_dir/src/$path"
        done < "$object_dir/identical_dropped.txt"
    fi
fi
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
    # The libraries this one references (Tier 3: a class path copy of it without shadowed files compiles with them)
    for reference in "${references[@]}"; do
        name="$(basename "${reference#-r:}" .dll)"
        [ "$name" = "AllBinaryJava" ] || echo "$name"
    done > "$output_dir/references.txt"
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
