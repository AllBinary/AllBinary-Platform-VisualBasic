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

    Public Class ItemColorFactory
        Public f_INVERT_PAINT As Integer
        Public f_PAINT As Integer
        Public f_TEXT_FIELD_NO_FOCUS As Integer
        Public Shared f_instance As ItemColorFactory

        Shared Sub New()
            ItemColorFactory.f_instance = New ItemColorFactory()
        End Sub

        Public Sub New()
            Me.jfields_ItemColorFactory()
        End Sub

        Private Sub jfields_ItemColorFactory()
            Me.f_INVERT_PAINT = &HFF000000
            Me.f_PAINT = &HFFe07718
            Me.f_TEXT_FIELD_NO_FOCUS = &H7F7F7F
        End Sub
    

        Public Shared Overloads Function getInstance() As ItemColorFactory
        Return ItemColorFactory.f_instance
        End Function
    End Class

End Namespace

