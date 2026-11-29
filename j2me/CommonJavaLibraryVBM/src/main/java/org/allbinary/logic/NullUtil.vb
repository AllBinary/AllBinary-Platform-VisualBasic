' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullUtil
        Public f_NULL_OBJECT As Object
        Public f_NULL_CLASS As String
        Public f_NULL_OBJECT_ARRAY As Object()
        Public f_NULL_CHAR_ARRAY As Char()
        Public f_NULL_BYTE_ARRAY As SByte()
        Public f_NULL_SHORT_ARRAY_ARRAY As Short()()
        Public f_NULL_INT_ARRAY As Integer()
        Public f_NULL_INT_ARRAY_ARRAY As Integer()()
        Public f_NULL_INT_ARRAY_ARRAY_ARRAY As Integer()()()
        Public f_NULL_FLOAT_ARRAY As Single()
        Public Shared f_instance As NullUtil

        Shared Sub New()
            NullUtil.f_instance = New NullUtil()
        End Sub

        Public Sub New()
            Me.jfields_NullUtil()
        End Sub

        Private Sub jfields_NullUtil()
            Me.f_NULL_OBJECT = New Object()
            Me.f_NULL_CLASS = JR.getClass(Me.f_NULL_OBJECT)
            Me.f_NULL_OBJECT_ARRAY = New Object((0) - 1) {}
            Me.f_NULL_CHAR_ARRAY = New Char((0) - 1) {}
            Me.f_NULL_BYTE_ARRAY = New SByte((0) - 1) {}
            Me.f_NULL_SHORT_ARRAY_ARRAY = JR.newArray2(Of Short)(0, 0)
            Me.f_NULL_INT_ARRAY = New Integer((0) - 1) {}
            Me.f_NULL_INT_ARRAY_ARRAY = JR.newArray2(Of Integer)(0, 0)
            Me.f_NULL_INT_ARRAY_ARRAY_ARRAY = JR.newArray3(Of Integer)(0, 0, 0)
            Me.f_NULL_FLOAT_ARRAY = New Single((0) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As NullUtil
        Return NullUtil.f_instance
        End Function
    End Class

End Namespace

