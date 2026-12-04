' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2026 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot 
'   
Namespace AllBinary

    Public Class GitProcessHelper
        Public f_trackedStrings As TrackedStrings
        Public Shared f_instance As GitProcessHelper

        Shared Sub New()
            GitProcessHelper.f_instance = New GitProcessHelper()
        End Sub

        Private Sub jfields_GitProcessHelper()
            Me.f_trackedStrings = TrackedStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As GitProcessHelper
        Return GitProcessHelper.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_GitProcessHelper()
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim THIS_IS_SLOW As String = "This is slow consider path exclusion instead"
        logUtil_.putF(THIS_IS_SLOW, Me, commonStrings_.f_CONSTRUCTOR)
        End Sub
    

        Public Overridable Overloads Function trackedFiles(ByVal rootAsString As String, ByVal pathspec As String) As List
        Return Me.trackedFiles(rootAsString, pathspec, ".java")
        End Function
    

        Public Overridable Overloads Function trackedFiles(ByVal rootAsString As String, ByVal pathspec As String, ByVal suffix As String) As List
        Dim process As Process = New ProcessBuilder(Me.f_trackedStrings.f_GIT_COMMAND, Me.f_trackedStrings.f_CHANGE_DIRECTORY_OPTION, rootAsString, Me.f_trackedStrings.f_LIST_FILES_COMMAND, Me.f_trackedStrings.f_SEP_BY_NULL_CHAR_INSTEAD_OF_NEW_LINE, Me.f_trackedStrings.f_PATHSPEC_SEPARATOR, pathspec).redirectError(ProcessBuilder.f_Redirect.f_INHERIT).start()
        Dim output As SByte() = process.getInputStream().readAllBytes()
        Dim exitCode As Integer = process.waitFor()
        If exitCode <> 0 Then
            Throw JR.toThrow(New JIllegalStateException(JR.toString(New StringMaker().append("git ls-files failed for ").append(rootAsString).append(" with exit code ").appendint(exitCode))))
        End If
        Dim files As List = New ArrayList()
        Dim start As Integer = 0
        Dim relativePath As String = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < output.Length
            If output(index) = 0 Then
                relativePath = JString.newString(output, start, index - start, StandardCharsets.f_UTF_8)
                If JString.endsWith(relativePath, suffix) Then
                    files.add(relativePath)
                End If
                start = index + 1
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return files
        End Function
    

        Public Overridable Overloads Function isTracked(ByVal file_ As AbFile) As Boolean
        Try
            Dim nativeFile As File = AbFileNativeUtil.[get](file_)
            Dim parentFile As File = nativeFile.getParentFile()
            Dim process As Process = New ProcessBuilder(Me.f_trackedStrings.f_GIT_COMMAND, Me.f_trackedStrings.f_CHANGE_DIRECTORY_OPTION, parentFile.getPath(), Me.f_trackedStrings.f_LIST_FILES_COMMAND, Me.f_trackedStrings.f_ERROR_UNMATCH_OPTION, Me.f_trackedStrings.f_PATHSPEC_SEPARATOR, nativeFile.getName()).redirectErrorStream(True).start()
            process.getInputStream().readAllBytes()
            Return process.waitFor() = 0
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

