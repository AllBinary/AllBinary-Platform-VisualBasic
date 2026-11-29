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

    Public Class ForwardData
        Public f_PAGE As String
        Public f_NAME As String
        Public f_VALUE As String
        Public Shared f_instance As ForwardData

        Shared Sub New()
            ForwardData.f_instance = New ForwardData()
        End Sub

        Private Sub jfields_ForwardData()
            Me.f_PAGE = "FORWARD_PAGE"
            Me.f_NAME = "FORWARD_NAME"
            Me.f_VALUE = "FORWARD_VALUE"
        End Sub
    

        Public Sub New()
            Me.jfields_ForwardData()
        End Sub
    

        Public Shared Overloads Function getInstance() As ForwardData
        Return ForwardData.f_instance
        End Function
    End Class

End Namespace

