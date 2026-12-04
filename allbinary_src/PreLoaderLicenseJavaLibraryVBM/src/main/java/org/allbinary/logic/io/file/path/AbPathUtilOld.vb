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

    Public Class AbPathUtilOld
        Public f_logUtil As LogUtil
        Public f_abPathData As AbPathData
        Public f_filePathData As FilePathData
        Public Shared f_instance As AbPathUtilOld
        Public Const f_MIN As Integer = 4

        Shared Sub New()
            AbPathUtilOld.f_instance = New AbPathUtilOld()
        End Sub

        Private Sub jfields_AbPathUtilOld()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abPathData = AbPathData.getInstance()
            Me.f_filePathData = FilePathData.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbPathUtilOld
        Return AbPathUtilOld.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AbPathUtilOld()
        End Sub
    

        Public Overridable Overloads Function getExtension(ByVal abFilePath_ As AbFilePath) As String
        Return Me.getExtension(JR.toString(abFilePath_))
        End Function
    

        Public Overridable Overloads Function getExtension(ByVal abPath_ As AbPath) As String
        Return Me.getExtension(JR.toString(abPath_))
        End Function
    

        Public Overridable Overloads Function getExtension(ByVal filePath As String) As String
        If JString.length(filePath) < AbPathUtilOld.f_MIN Then
            Throw JR.toThrow(New JException("Could not be a file path since its less that 4 characters"))
        End If
        Dim beginIndex As Integer = JString.length(filePath) - AbPathUtilOld.f_MIN
        Dim extension As String = JString.substring(filePath, beginIndex + 1)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("FileExtension: " & JR.str(extension), Me, "getExtension()")
        End If
        Return extension
        End Function
    

        Public Overridable Overloads Function getWithoutExtension(ByVal abFilePath_ As AbFilePath) As String
        Return Me.getWithoutExtension(JR.toString(abFilePath_))
        End Function
    

        Public Overridable Overloads Function getWithoutExtension(ByVal abPath_ As AbPath) As String
        Return Me.getWithoutExtension(JR.toString(abPath_))
        End Function
    

        Public Overridable Overloads Function getWithoutExtension(ByVal filePath As String) As String
        If JString.length(filePath) < AbPathUtilOld.f_MIN Then
            Throw JR.toThrow(New JException("Could not be a file path since its less that 4 characters"))
        End If
        Dim endIndex As Integer = JString.length(filePath) - AbPathUtilOld.f_MIN
        Dim pathWithoutExtension As String = JString.substring(filePath, 0, endIndex)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("FileWithoutExtension: " & JR.str(pathWithoutExtension), Me, "getWithoutExtension()")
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
        If JString.charAt(path, 0) = Me.f_abPathData.f_SEPARATORCHAR Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Function isValidEnd(ByVal path As String) As Boolean
        If StringValidationUtil.getInstance().isEmpty(path) Then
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
        If StringValidationUtil.getInstance().isEmpty(path) Then
            Return Me.f_abPathData.f_SEPARATOR
        End If
        If JString.indexOf(path, ("" & "\" & "")) >= 0 Then
            path = JString.replace(path, "\"c, Me.f_abPathData.f_SEPARATORCHAR)
        End If
        Return path
        End Function
    

        Public Overridable Overloads Function getNameFromPath(ByVal categoryPath As String) As String
        Dim endIndex As Integer = JString.lastIndexOf(categoryPath, Me.f_abPathData.f_SEPARATOR)
        If endIndex < 0 Then
            endIndex = JString.lastIndexOf(categoryPath, AscW(Me.f_filePathData.f_SEPARATORCHAR))
        End If
        If endIndex < 0 Then
        Return categoryPath
        End If
        If JString.length(categoryPath) = (endIndex + 1) Then
            Dim categoryName As String = JString.substring(categoryPath, 0, endIndex)
            Return Me.getNameFromPath(categoryName)
        Else
            Dim categoryName As String = JString.substring(categoryPath, endIndex + 1)
            Return categoryName
        End If
        End Function
    

        Public Overridable Overloads Function removeNameFromPath(ByVal categoryPath As String) As AbPath
        Dim endIndex As Integer = JString.lastIndexOf(categoryPath, Me.f_abPathData.f_SEPARATOR)
        If endIndex < 0 Then
            endIndex = JString.lastIndexOf(categoryPath, AscW(Me.f_filePathData.f_SEPARATORCHAR))
        End If
        If endIndex < 0 Then
            Return AbPath.createAbPath()
        End If
        If JString.length(categoryPath) = (endIndex + 1) Then
            Return Me.removeNameFromPath(JString.substring(categoryPath, 0, endIndex - 1))
        Else
            Dim categoryName As String = JString.substring(categoryPath, 0, endIndex)
            Return New AbPath(categoryName, StringUtil.getInstance().f_EMPTY_STRING)
        End If
        End Function
    End Class

End Namespace

