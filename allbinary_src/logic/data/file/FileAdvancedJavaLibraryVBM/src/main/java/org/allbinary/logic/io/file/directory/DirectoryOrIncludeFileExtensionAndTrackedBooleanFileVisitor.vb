' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class DirectoryOrIncludeFileExtensionAndTrackedBooleanFileVisitor
        Inherits IncludeFileExtensionsBooleanFileVisitor
        Public f_trackedStrings As TrackedStrings
        Public f_gitProcessHelper As GitProcessHelper
        Public f_includesString As String

        Private Sub jfields_DirectoryOrIncludeFileExtensionAndTrackedBooleanFileVisitor()
            Me.f_trackedStrings = TrackedStrings.getInstance()
            Me.f_gitProcessHelper = GitProcessHelper.getInstance()
        End Sub
    

        Public Sub New(ByVal filterStringBasicArrayList As BasicArrayList)
            MyBase.New(filterStringBasicArrayList)
            Me.jfields_DirectoryOrIncludeFileExtensionAndTrackedBooleanFileVisitor()
        
        Me.f_includesString = Nothing
        End Sub
    

        Public Sub New(ByVal filterStringBasicArrayList As BasicArrayList, ByVal includesString As String)
            MyBase.New(filterStringBasicArrayList)
            Me.jfields_DirectoryOrIncludeFileExtensionAndTrackedBooleanFileVisitor()
        
        Me.f_includesString = includesString
        End Sub
    

        Public Overloads Overrides Function visit(ByVal file_ As AbFile) As Object
        If file_.isDirectory() Then
            Return True
        End If
        If (Me.f_includesString Is Nothing) OrElse (JString.indexOf(file_.getAbsolutePath(), Me.f_includesString) >= 0) Then
            Return MyBase.visit(file_)
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Function visit(ByVal file_ As AbFile, ByVal fileNameString As String) As Object
        Dim filePath As String = file_.getPath()
        If MyBase.visit(file_, fileNameString) Then
            If Not (((JString.contains(filePath, Me.f_trackedStrings.f_APPLICATION) OrElse JString.contains(filePath, Me.f_trackedStrings.f_APP)) OrElse JString.contains(filePath, Me.f_trackedStrings.f_HTML_TEMP))) Then
                If Not ((JString.contains(filePath, Me.f_trackedStrings.f_TARGET_PATH_WINDOWS) OrElse JString.contains(filePath, Me.f_trackedStrings.f_TARGET_PATH_UNIX))) Then
                    If Me.f_gitProcessHelper.isTracked(file_) Then
                        Return True
                    Else
                    End If
                Else
                End If
            Else
            End If
        End If
        Return False
        End Function
    

        Public Shared Overloads Sub main(ByVal args As String())
        Dim commonFileStrings As CommonDataFileStrings = CommonDataFileStrings.getInstance()
        Dim list_ As BasicArrayList = New BasicArrayListD()
        list_.add(commonFileStrings.f_JAVA)
        Dim filePath As String = ("G:" & "\" & "mnt" & "\" & "bc" & "\" & "mydev" & "\" & "games" & "\" & "ZeptoRacer" & "\" & "platform" & "\" & "j2se" & "\" & "ZeptoRacerStaticPathsJ2SEM" & "\" & "target" & "\" & "dependency" & "\" & "org" & "\" & "allbinary" & "\" & "logic" & "\" & "system" & "\" & "security" & "\" & "licensing" & "\" & "ZeptoRacerPCClientInformation.java")
        Dim result As Boolean = New DirectoryOrIncludeFileExtensionAndTrackedBooleanFileVisitor(list_).visit(AbFile.createAbFileFromRawPath(filePath))
        JSystem.f_out.println(JR.str(filePath) & " is Tracked: " & JR.str(result))
        End Sub
    End Class

End Namespace

