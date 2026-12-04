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

    Public Class GameInputMapping
        Public f_name As String
        Public f_gameKey As GameKey

        Private Sub jfields_GameInputMapping()
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_gameKey = GameKey.f_NULL_GAME_KEY
        End Sub
    

        Public Sub New(ByVal name As String, ByVal gameKey_ As GameKey)
            Me.jfields_GameInputMapping()
        Me.setName(name)
        Me.setGameKey(gameKey_)
        End Sub
    

        Public Overloads Sub setGameKey(ByVal gameKey_ As GameKey)
        Me.f_gameKey = gameKey_
        End Sub
    

        Public Overridable Overloads Function getGameKey() As GameKey
        Return Me.f_gameKey
        End Function
    

        Public Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

