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

    Public Class J2MEGameKey
        Inherits Input
    

        Public Sub New(ByVal key As Integer, ByVal keyName As String)
            MyBase.New(key, keyName)
        
        Dim id As Integer = Me.getId()
        If id >= 0 Then
            Dim inputFactory As InputFactory = InputFactory.getInstance()
            inputFactory.add(id, Me)
        End If
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append("J2MEGameKey: ").append(MyBase.ToString()))
        End Function
    

        Public Shared Overloads Function getString(ByVal keyCode As Integer) As String
        Dim input As Input = InputFactory.getInstance().getInstanceById(keyCode)
        If input IsNot Nothing Then
            Return input.getName()
        Else
            Return StringUtil.getInstance().f_EMPTY_STRING
        End If
        End Function
    End Class

End Namespace

