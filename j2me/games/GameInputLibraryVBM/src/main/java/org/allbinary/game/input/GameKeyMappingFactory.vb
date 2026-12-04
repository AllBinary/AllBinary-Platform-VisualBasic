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

    Public Class GameKeyMappingFactory
        Public f_intKeyToGameKey As GameKey()
        Public Shared f_instance As Object

        Shared Sub New()
            GameKeyMappingFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_GameKeyMappingFactory()
            Me.f_intKeyToGameKey = New GameKey((InputFactory.getInstance().f_MAX) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As GameKeyMappingFactory
        If JR.same(GameKeyMappingFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            GameKeyMappingFactory.f_instance = New GameKeyMappingFactory()
        End If
        Return CType(GameKeyMappingFactory.f_instance, GameKeyMappingFactory)
        End Function
    

        Public Sub New()
            Me.jfields_GameKeyMappingFactory()
        Dim gameKeyFactory_ As GameKeyFactory = GameKeyFactory.getInstance()
        Me.setGameKey(gameKeyFactory_.f_NONE)
        Me.setGameKey(gameKeyFactory_.f_UP)
        Me.setGameKey(gameKeyFactory_.f_DOWN)
        Me.setGameKey(gameKeyFactory_.f_LEFT)
        Me.setGameKey(gameKeyFactory_.f_RIGHT)
        Me.setGameKey(gameKeyFactory_.f_KEY_POUND)
        Me.setGameKey(gameKeyFactory_.f_KEY_STAR)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM0)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM1)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM2)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM3)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM4)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM5)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM6)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM7)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM8)
        Me.setGameKey(gameKeyFactory_.f_KEY_NUM9)
        Me.setGameKey(gameKeyFactory_.f_GAME_A)
        Me.setGameKey(gameKeyFactory_.f_GAME_B)
        Me.setGameKey(gameKeyFactory_.f_GAME_C)
        Me.setGameKey(gameKeyFactory_.f_GAME_D)
        Me.setGameKey(gameKeyFactory_.f_FIRE)
        Me.setGameKey(gameKeyFactory_.f_LEVEL_DOWN)
        Me.setGameKey(gameKeyFactory_.f_LEVEL_UP)
        End Sub
    

        Public Overridable Overloads Function getGameKey(ByVal key As Integer) As GameKey
        Return Me.f_intKeyToGameKey(key)
        End Function
    

        Public Overloads Sub setGameKey(ByVal gameKey_ As GameKey)
        Me.f_intKeyToGameKey(gameKey_.getId()) = gameKey_
        End Sub
    End Class

End Namespace

