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

    Public Class TrackedStrings
        Public f_TARGET_PATH_WINDOWS As String
        Public f_TARGET_PATH_UNIX As String
        Public f_HTML_TEMP As String
        Public f_APPLICATION As String
        Public f_APP As String
        Public f_GIT_COMMAND As String
        Public f_CHANGE_DIRECTORY_OPTION As String
        Public f_LIST_FILES_COMMAND As String
        Public f_ERROR_UNMATCH_OPTION As String
        Public f_PATHSPEC_SEPARATOR As String
        Public f_SEP_BY_NULL_CHAR_INSTEAD_OF_NEW_LINE As String
        Public Shared f_instance As TrackedStrings

        Shared Sub New()
            TrackedStrings.f_instance = New TrackedStrings()
        End Sub

        Public Sub New()
            Me.jfields_TrackedStrings()
        End Sub

        Private Sub jfields_TrackedStrings()
            Me.f_TARGET_PATH_WINDOWS = ("" & "\" & "target" & "\" & "")
            Me.f_TARGET_PATH_UNIX = "/target/"
            Me.f_HTML_TEMP = "HTMLTemp"
            Me.f_APPLICATION = "Application"
            Me.f_APP = ("" & "\" & "app")
            Me.f_GIT_COMMAND = "git"
            Me.f_CHANGE_DIRECTORY_OPTION = "-C"
            Me.f_LIST_FILES_COMMAND = "ls-files"
            Me.f_ERROR_UNMATCH_OPTION = "--error-unmatch"
            Me.f_PATHSPEC_SEPARATOR = "--"
            Me.f_SEP_BY_NULL_CHAR_INSTEAD_OF_NEW_LINE = "-z"
        End Sub
    

        Public Shared Overloads Function getInstance() As TrackedStrings
        Return TrackedStrings.f_instance
        End Function
    End Class

End Namespace

