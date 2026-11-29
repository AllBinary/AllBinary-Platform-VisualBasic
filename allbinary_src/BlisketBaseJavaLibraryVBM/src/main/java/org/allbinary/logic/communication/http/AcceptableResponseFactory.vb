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

    Public Class AcceptableResponseFactory
        Public f_HTML As AcceptableResponse
        Public f_WML As AcceptableResponse
        Public f_VXML As AcceptableResponse
        Public Shared f_instance As AcceptableResponseFactory

        Shared Sub New()
            AcceptableResponseFactory.f_instance = New AcceptableResponseFactory()
        End Sub

        Public Sub New()
            Me.jfields_AcceptableResponseFactory()
        End Sub

        Private Sub jfields_AcceptableResponseFactory()
            Me.f_HTML = New AcceptableResponse("text/html", "html", 0)
            Me.f_WML = New AcceptableResponse("text/wml", "wml", 1)
            Me.f_VXML = New AcceptableResponse("text/vxml", "vxml", 2)
        End Sub
    

        Public Shared Overloads Function getInstance() As AcceptableResponseFactory
        Return AcceptableResponseFactory.f_instance
        End Function
    End Class

End Namespace

