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

    Public Class StringValidationUtil
        Public f_stringUtil As StringUtil
        Public f_tsUtil As TsUtil
        Public Shared f_instance As StringValidationUtil

        Shared Sub New()
            StringValidationUtil.f_instance = New StringValidationUtil()
        End Sub

        Private Sub jfields_StringValidationUtil()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As StringValidationUtil
        Return StringValidationUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StringValidationUtil()
        End Sub
    

        Public Overridable Overloads Function containsSpaces(ByVal value As String) As Boolean
        If JString.indexOf(value, " "c) >= 0 Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isNumber(ByVal value As String) As Boolean
        Dim numberOfDecimalPoints As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < JString.length(value)
            Dim digit As Char = JString.charAt(value, index)
            If (Not (Me.isNumberFromChar(digit))) AndAlso (digit <> "."c) Then
                Return False
            End If
            If digit = "."c Then
                numberOfDecimalPoints += 1
                If numberOfDecimalPoints > 1 Then
                    Return False
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return True
        End Function
    

        Public Overridable Overloads Function isNumberFromChar(ByVal digit As Char) As Boolean
        If (((((((((digit <> "0"c) AndAlso (digit <> "1"c)) AndAlso (digit <> "2"c)) AndAlso (digit <> "3"c)) AndAlso (digit <> "4"c)) AndAlso (digit <> "5"c)) AndAlso (digit <> "6"c)) AndAlso (digit <> "7"c)) AndAlso (digit <> "8"c)) AndAlso (digit <> "9"c) Then
            Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function isValidRequired(ByVal value As String, ByVal min As Integer, ByVal max As Integer) As Boolean
        If (JString.length(value) < min) OrElse (JString.length(value) > max) Then
            Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function isValidRequiredNumber(ByVal value As String, ByVal min As Integer, ByVal max As Integer) As Boolean
        If (Me.isEmpty(value) OrElse (JString.length(value) < min)) OrElse (JString.length(value) > max) Then
            Return False
        End If
        If Not (Me.isNumber(value)) Then
            Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function isValidNotRequired(ByVal value As String, ByVal min As Integer, ByVal max As Integer) As Boolean
        If JString.length(value) > 0 Then
            If (JString.length(value) < min) OrElse (JString.length(value) > max) Then
                Return False
            End If
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function isValidNotRequiredNumber(ByVal value As String, ByVal min As Integer, ByVal max As Integer) As Boolean
        If JString.length(value) > 0 Then
            If ((Me.f_tsUtil.compareTo(value, Me.f_stringUtil.f_NULL_STRING) = 0) OrElse (JString.length(value) < min)) OrElse (JString.length(value) > max) Then
                Return False
            End If
            If Not (Me.isNumber(value)) Then
                Return False
            End If
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function isEmpty(ByVal [string] As String) As Boolean
        If (Me.f_tsUtil.compareTo([string], Me.f_stringUtil.f_NULL_STRING) <> 0) AndAlso (Me.f_tsUtil.compareTo([string], Me.f_stringUtil.f_EMPTY_STRING) <> 0) Then
            Return False
        Else
            Return True
        End If
        End Function
    End Class

End Namespace

