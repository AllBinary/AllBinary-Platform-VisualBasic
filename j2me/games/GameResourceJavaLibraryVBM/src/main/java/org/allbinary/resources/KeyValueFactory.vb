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

    Public Class KeyValueFactory
        Public f_MAP As ABHashtable
        Public Shared f_instance As KeyValueFactory

        Shared Sub New()
            KeyValueFactory.f_instance = New KeyValueFactory()
        End Sub

        Public Sub New()
            Me.jfields_KeyValueFactory()
        End Sub

        Private Sub jfields_KeyValueFactory()
            Me.f_MAP = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Shared Overloads Function getInstance() As KeyValueFactory
        Return KeyValueFactory.f_instance
        End Function
    

        Public Overridable Overloads Function [get](ByVal key As String) As String
        If Not (Me.f_MAP.containsKey(CObj(key))) Then
            Return key
        End If
        Return CType(Me.f_MAP.[get](CObj(key)), String)
        End Function
    End Class

End Namespace

