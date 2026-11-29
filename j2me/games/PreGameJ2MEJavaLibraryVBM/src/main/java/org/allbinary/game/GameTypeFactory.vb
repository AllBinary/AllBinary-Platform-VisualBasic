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

    Public Class GameTypeFactory
        Public f_NULL_GAME_TYPE_ARRAY As GameType()
        Public f_NONE As GameType
        Public f_SINGLE_PLAYER As GameType
        Public f_MULTI_PLAYER As GameType
        Public f_BOT As GameType
        Public Shared f_instance As GameTypeFactory

        Shared Sub New()
            GameTypeFactory.f_instance = New GameTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_GameTypeFactory()
        End Sub

        Private Sub jfields_GameTypeFactory()
            Me.f_NULL_GAME_TYPE_ARRAY = New GameType((0) - 1) {}
            Me.f_NONE = New GameType(StringUtil.getInstance().f_NULL_STRING)
            Me.f_SINGLE_PLAYER = New GameType("Single Player")
            Me.f_MULTI_PLAYER = New GameType("Multi Player")
            Me.f_BOT = New GameType("Artificial Player")
        End Sub
    

        Public Shared Overloads Function getInstance() As GameTypeFactory
        Return GameTypeFactory.f_instance
        End Function
    End Class

End Namespace

