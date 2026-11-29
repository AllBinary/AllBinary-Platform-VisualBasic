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

    Public Class StyleData
        Public f_NAME As String
        Public f_NAMEMAXLEN As Integer
        Public Shared f_instance As StyleData

        Shared Sub New()
            StyleData.f_instance = New StyleData()
        End Sub

        Private Sub jfields_StyleData()
            Me.f_NAME = "STYLE_NAME"
            Me.f_NAMEMAXLEN = 255
        End Sub
    

        Public Shared Overloads Function getInstance() As StyleData
        Return StyleData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StyleData()
        End Sub
    End Class

End Namespace

