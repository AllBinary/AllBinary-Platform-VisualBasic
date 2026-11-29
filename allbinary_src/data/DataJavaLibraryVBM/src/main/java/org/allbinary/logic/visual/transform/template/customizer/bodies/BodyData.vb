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

    Public Class BodyData
        Public f_NAME As String
        Public f_VIEWNAMEKEY As String
        Public f_MIN As Integer
        Public Shared f_instance As BodyData

        Shared Sub New()
            BodyData.f_instance = New BodyData()
        End Sub

        Private Sub jfields_BodyData()
            Me.f_NAME = "BODY_NAME"
            Me.f_VIEWNAMEKEY = "Body"
            Me.f_MIN = 0
        End Sub
    

        Public Sub New()
            Me.jfields_BodyData()
        End Sub
    

        Public Shared Overloads Function getInstance() As BodyData
        Return BodyData.f_instance
        End Function
    End Class

End Namespace

