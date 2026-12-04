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

    Public Class PathUtil
        Public f_abPathData As AbPathData
        Public f_filePathData As FilePathData
        Public Shared f_instance As PathUtil

        Shared Sub New()
            PathUtil.f_instance = New PathUtil()
        End Sub

        Private Sub jfields_PathUtil()
            Me.f_abPathData = AbPathData.getInstance()
            Me.f_filePathData = FilePathData.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As PathUtil
        Return PathUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PathUtil()
        End Sub
    

        Public Overridable Overloads Function getExtensionWithAbFilePath(ByVal abFilePath_ As AbFilePath) As String
        Return Me.f_abPathData.getExtension(JR.toString(abFilePath_))
        End Function
    

        Public Overridable Overloads Function getExtensionWithAbPath(ByVal abPath_ As AbPath) As String
        Return Me.f_abPathData.getExtension(JR.toString(abPath_))
        End Function
    

        Public Overridable Overloads Function getWithoutExtensionWithAbFilePath(ByVal abFilePath_ As AbFilePath) As String
        Return Me.getWithoutExtension(JR.toString(abFilePath_))
        End Function
    

        Public Overridable Overloads Function getWithoutExtensionWithAbPath(ByVal abPath_ As AbPath) As String
        Return Me.getWithoutExtension(JR.toString(abPath_))
        End Function
    

        Public Overridable Overloads Function getWithoutExtension(ByVal filePath As String) As String
        Dim indexOfFileExtensionDelmiter As Integer = Me.f_abPathData.getExtensionIndex(filePath)
        Dim pathWithoutExtension As String = filePath
        If indexOfFileExtensionDelmiter >= 0 Then
            pathWithoutExtension = JString.substring(filePath, 0, indexOfFileExtensionDelmiter)
        End If
        Return pathWithoutExtension
        End Function
    

        Public Overridable Overloads Function isValid(ByVal path As String) As Boolean
        If Me.isValidStart(path) Then
            If Me.isValidEnd(path) Then
                Return True
            End If
        End If
        Return False
        End Function
    

        Public Overloads Function isValidStart(ByVal path As String) As Boolean
        If (JString.charAt(path, 0) = Me.f_abPathData.f_SEPARATORCHAR) OrElse (JString.charAt(path, 0) = "."c) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Function isValidEnd(ByVal path As String) As Boolean
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If stringValidationUtil_.isEmpty(path) Then
            Return False
        End If
        If JString.charAt(path, JString.length(path) - 1) = Me.f_abPathData.f_SEPARATORCHAR Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function adjustStart(ByVal path As String) As String
        If Not (Me.isValidStart(path)) Then
            path = JR.str(Me.f_abPathData.f_SEPARATOR) & JR.str(path)
        End If
        Return path
        End Function
    

        Public Overridable Overloads Function adjustEnd(ByVal path As String) As String
        If Not (Me.isValidEnd(path)) Then
            path = JR.str(path) & JR.str(Me.f_abPathData.f_SEPARATOR)
        End If
        Return path
        End Function
    

        Public Overridable Overloads Function adjust(ByVal path As String) As String
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If stringValidationUtil_.isEmpty(path) Then
            Return Me.f_abPathData.f_SEPARATOR
        End If
        If JString.indexOf(path, ("" & "\" & "")) >= 0 Then
            path = JString.replace(path, "\"c, Me.f_abPathData.f_SEPARATORCHAR)
        End If
        Return path
        End Function
    

        Public Overridable Overloads Function removeNameFromPath(ByVal path As String) As AbPath
        Dim endIndex As Integer = JString.lastIndexOf(path, Me.f_abPathData.f_SEPARATOR)
        If endIndex < 0 Then
            endIndex = JString.lastIndexOf(path, AscW(Me.f_filePathData.f_SEPARATORCHAR))
        End If
        If endIndex < 0 Then
            Return AbPath.createAbPath()
        End If
        If JString.length(path) = (endIndex + 1) Then
            Return Me.removeNameFromPath(JString.substring(path, 0, endIndex - 1))
        Else
            Dim pathWithoutName As String = JString.substring(path, 0, endIndex)
            Return New AbPath(pathWithoutName, StringUtil.getInstance().f_EMPTY_STRING)
        End If
        End Function
    End Class

End Namespace

