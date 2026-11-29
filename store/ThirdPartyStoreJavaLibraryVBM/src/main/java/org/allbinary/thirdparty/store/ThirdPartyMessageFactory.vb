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

    Public Class ThirdPartyMessageFactory
        Public f_AUTHORIZED As String
        Public f_NOT_AUTHORIZED As String
        Public f_LINKAGE_ERROR As String
        Public Shared f_instance As ThirdPartyMessageFactory

        Shared Sub New()
            ThirdPartyMessageFactory.f_instance = New ThirdPartyMessageFactory()
        End Sub

        Public Sub New()
            Me.jfields_ThirdPartyMessageFactory()
        End Sub

        Private Sub jfields_ThirdPartyMessageFactory()
            Me.f_AUTHORIZED = "Authorized"
            Me.f_NOT_AUTHORIZED = "Not Authorized"
            Me.f_LINKAGE_ERROR = "Linkage Error"
        End Sub
    

        Public Shared Overloads Function getInstance() As ThirdPartyMessageFactory
        Return ThirdPartyMessageFactory.f_instance
        End Function
    End Class

End Namespace

