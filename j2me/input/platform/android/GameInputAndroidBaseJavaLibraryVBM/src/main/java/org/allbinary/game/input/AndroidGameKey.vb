' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AndroidGameKey
        Inherits Input
    

        Public Sub New(ByVal keyCode As Integer, ByVal name As String)
            MyBase.New(keyCode, name)
        
        Dim inputFactory As InputFactory = InputFactory.getInstance()
        inputFactory.f_inputIntegerArray(Me.getId()) = Me
        End Sub
    

        Public Overrides Function ToString() As String
        Return "AndroidGameKey: " & JR.str(MyBase.ToString())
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

