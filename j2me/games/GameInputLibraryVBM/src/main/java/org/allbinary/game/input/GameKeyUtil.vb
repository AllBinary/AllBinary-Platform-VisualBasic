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

    Public Class GameKeyUtil
        Public Shared f_instance As GameKeyUtil

        Shared Sub New()
            GameKeyUtil.f_instance = New GameKeyUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function isDirectionKey(ByVal key As Integer) As Boolean
        If (((key = Canvas.f_UP) OrElse (key = Canvas.f_DOWN)) OrElse (key = Canvas.f_LEFT)) OrElse (key = Canvas.f_RIGHT) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Shared Overloads Function getInstance() As GameKeyUtil
        Return GameKeyUtil.f_instance
        End Function
    End Class

End Namespace

