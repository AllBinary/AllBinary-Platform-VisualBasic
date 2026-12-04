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

    Public Class BooleanUtil
        Public f_tsUtil As TsUtil
        Public Shared f_instance As BooleanUtil

        Shared Sub New()
            BooleanUtil.f_instance = New BooleanUtil()
        End Sub

        Private Sub jfields_BooleanUtil()
            Me.f_tsUtil = TsUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As BooleanUtil
        Return BooleanUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_BooleanUtil()
        End Sub
    

        Public Overridable Overloads Function getFromString(ByVal booleanString As String) As Boolean
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        Dim booleanFactory_ As BooleanFactory = BooleanFactory.getInstance()
        If stringValidationUtil_.isEmpty(booleanString) Then
            Return False
        End If
        Dim booleanStringLowerCase As String = JString.toLowerCase(booleanString)
        If Me.f_tsUtil.compareTo(booleanStringLowerCase, booleanFactory_.f_TRUE_STRING) = 0 Then
            Return True
        ElseIf Me.f_tsUtil.compareTo(booleanStringLowerCase, booleanFactory_.f_FALSE_STRING) = 0 Then
            Return False
        Else
            Throw JR.toThrow(New JException("Invalid booleanString - Must be true or false"))
        End If
        End Function
    

        Public Overridable Overloads Function isStringBoolean(ByVal booleanString As String) As Boolean
        Dim booleanFactory_ As BooleanFactory = BooleanFactory.getInstance()
        Dim booleanStringLowerCase As String = JString.toLowerCase(booleanString)
        If (JString.compareTo(booleanStringLowerCase, booleanFactory_.f_TRUE_STRING) = 0) OrElse (JString.compareTo(booleanStringLowerCase, booleanFactory_.f_FALSE_STRING) = 0) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function toStringFromBooleanArray(ByVal booleanArray As Boolean()) As String
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim size As Integer = booleanArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            stringMaker_.appendboolean(booleanArray(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(stringMaker_)
        End Function
    End Class

End Namespace

