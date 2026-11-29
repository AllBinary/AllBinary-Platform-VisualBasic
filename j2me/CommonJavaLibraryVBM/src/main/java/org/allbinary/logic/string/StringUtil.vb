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

    Public Class StringUtil
        Public f_INIT_STRING As String
        Public f_NULL_STRING As String
        Public f_EMPTY_STRING As String
        Public f_ONE_EMPTY_STRING_ARRAY As String()
        Public f_ONE_EMPTY_STRING_ARRAY_OF_ARRAYS As String()()
        Public f_stringArray As String()
        Public Shared f_instance As StringUtil

        Shared Sub New()
            StringUtil.f_instance = New StringUtil()
        End Sub

        Private Sub jfields_StringUtil()
            Me.f_INIT_STRING = JString.newString("")
            Me.f_NULL_STRING = "null"
            Me.f_EMPTY_STRING = ""
            Me.f_ONE_EMPTY_STRING_ARRAY = New String() {Me.f_EMPTY_STRING}
            Me.f_ONE_EMPTY_STRING_ARRAY_OF_ARRAYS = JR.newArray2(Of String)(0, 0)
            Me.f_stringArray = New String((0) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As StringUtil
        Return StringUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StringUtil()
        End Sub
    

        Public Overridable Overloads Function getNonNull(ByVal [string] As String) As String
        Return [string]
        End Function
    

        Public Overridable Overloads Function getArrayInstance() As String()
        Return Me.f_stringArray
        End Function
    

        Public Overridable Overloads Function count(ByVal [string] As String, ByVal aChar As Char) As Integer
        Dim count_ As Integer = 0
        Dim size As Integer = JString.length([string])
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If JString.charAt([string], index) = aChar Then
                count_ += 1
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return count_
        End Function
    

        Public Overridable Overloads Function toString(ByVal anyType As Object) As String
        If anyType IsNot Nothing Then
            Return JR.toString(anyType)
        Else
            Return Me.f_NULL_STRING
        End If
        End Function
    End Class

End Namespace

