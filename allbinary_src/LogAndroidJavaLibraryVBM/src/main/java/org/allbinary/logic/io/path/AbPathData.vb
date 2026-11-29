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

    Public Class AbPathData
        Public f_EXTENSION_SEP As String
        Public f_SEPARATORCHAR As Char
        Public f_SEPARATOR As String
        Public Shared f_instance As AbPathData

        Shared Sub New()
            AbPathData.f_instance = New AbPathData()
        End Sub

        Private Sub jfields_AbPathData()
            Me.f_EXTENSION_SEP = CommonSeps.getInstance().f_PERIOD
            Me.f_SEPARATORCHAR = "/"c
            Me.f_SEPARATOR = CommonSeps.getInstance().f_FORWARD_SLASH
        End Sub
    

        Public Shared Overloads Function getInstance() As AbPathData
        Return AbPathData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AbPathData()
        End Sub
    

        Public Overridable Overloads Function getExtensionIndex(ByVal filePath As String) As Integer
        Dim indexOfFileExtensionDelmiter As Integer = JString.lastIndexOf(filePath, Me.f_EXTENSION_SEP)
        Dim indexOfLatDelimiter As Integer = JString.lastIndexOf(filePath, AscW(Me.f_SEPARATORCHAR))
        If indexOfFileExtensionDelmiter < 0 Then
            Return -1
        End If
        If indexOfFileExtensionDelmiter < indexOfLatDelimiter Then
            Return -1
        End If
        Return indexOfFileExtensionDelmiter
        End Function
    

        Public Overridable Overloads Function getExtensionWithDot(ByVal filePath As String) As String
        Dim indexOfFileExtensionDelmiter As Integer = Me.getExtensionIndex(filePath)
        Dim extension As String = StringUtil.getInstance().f_EMPTY_STRING
        If indexOfFileExtensionDelmiter >= 0 Then
            extension = JString.substring(filePath, indexOfFileExtensionDelmiter)
        End If
        Return extension
        End Function
    

        Public Overridable Overloads Function getExtension(ByVal filePath As String) As String
        Dim indexOfFileExtensionDelmiter As Integer = Me.getExtensionIndex(filePath)
        Dim extension As String = StringUtil.getInstance().f_EMPTY_STRING
        If indexOfFileExtensionDelmiter >= 0 Then
            extension = JString.substring(filePath, indexOfFileExtensionDelmiter + 1)
        End If
        Return extension
        End Function
    

        Public Overridable Overloads Function getNameFromPath(ByVal path As String) As String
        Dim endIndex As Integer = JString.lastIndexOf(path, AscW(Me.f_SEPARATORCHAR))
        If endIndex < 0 Then
            endIndex = JString.lastIndexOf(path, FilePathData.getInstance().f_SEPARATORCHAR)
        End If
        If endIndex < 0 Then
            Return path
        End If
        If JString.length(path) = (endIndex + 1) Then
            Dim categoryName As String = JString.substring(path, 0, endIndex)
            Return Me.getNameFromPath(categoryName)
        Else
            Dim categoryName As String = JString.substring(path, endIndex + 1)
            Return categoryName
        End If
        End Function
    

        Public Overridable Overloads Function removeNameFromPath(ByVal path As String) As String
        Dim endIndex As Integer = JString.lastIndexOf(path, AscW(Me.f_SEPARATORCHAR))
        If endIndex < 0 Then
            endIndex = JString.lastIndexOf(path, FilePathData.getInstance().f_SEPARATORCHAR)
        End If
        If endIndex < 0 Then
            Return StringUtil.getInstance().f_EMPTY_STRING
        End If
        If JString.length(path) = (endIndex + 1) Then
            Return Me.removeNameFromPath(JString.substring(path, 0, endIndex - 1))
        Else
            Dim pathWithoutName As String = JString.substring(path, 0, endIndex)
            Return pathWithoutName
        End If
        End Function
    End Class

End Namespace

