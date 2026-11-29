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

    Public Class GameKeyFactory
        Public f_NONE As GameKey
        Public f_UP As GameKey
        Public f_DOWN As GameKey
        Public f_LEFT As GameKey
        Public f_RIGHT As GameKey
        Public f_KEY_POUND As GameKey
        Public f_KEY_STAR As GameKey
        Public f_KEY_NUM0 As GameKey
        Public f_KEY_NUM1 As GameKey
        Public f_KEY_NUM2 As GameKey
        Public f_KEY_NUM3 As GameKey
        Public f_KEY_NUM4 As GameKey
        Public f_KEY_NUM5 As GameKey
        Public f_KEY_NUM6 As GameKey
        Public f_KEY_NUM7 As GameKey
        Public f_KEY_NUM8 As GameKey
        Public f_KEY_NUM9 As GameKey
        Public f_GAME_A As GameKey
        Public f_GAME_B As GameKey
        Public f_GAME_C As GameKey
        Public f_GAME_D As GameKey
        Public f_FIRE As GameKey
        Public f_LEVEL_DOWN As GameKey
        Public f_LEVEL_UP As GameKey
        Public Shared f_instance As Object

        Shared Sub New()
            GameKeyFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
            Me.jfields_GameKeyFactory()
        End Sub

        Private Sub jfields_GameKeyFactory()
            Me.f_NONE = New GameKey(InputFactory.getInstance().f_MAX - 1, "None")
            Me.f_UP = New GameKey(Canvas.f_UP, CommonPhoneStrings.getInstance().f_UP)
            Me.f_DOWN = New GameKey(Canvas.f_DOWN, CommonPhoneStrings.getInstance().f_DOWN)
            Me.f_LEFT = New GameKey(Canvas.f_LEFT, CommonPhoneStrings.getInstance().f_LEFT)
            Me.f_RIGHT = New GameKey(Canvas.f_RIGHT, CommonPhoneStrings.getInstance().f_RIGHT)
            Me.f_KEY_POUND = New GameKey(Canvas.f_KEY_POUND, "POUND")
            Me.f_KEY_STAR = New GameKey(Canvas.f_KEY_STAR, "STAR")
            Me.f_KEY_NUM0 = New GameKey(Canvas.f_KEY_NUM0, CommonPhoneStrings.getInstance().f_ZERO)
            Me.f_KEY_NUM1 = New GameKey(Canvas.f_KEY_NUM1, CommonPhoneStrings.getInstance().f_ONE)
            Me.f_KEY_NUM2 = New GameKey(Canvas.f_KEY_NUM2, CommonPhoneStrings.getInstance().f_TWO)
            Me.f_KEY_NUM3 = New GameKey(Canvas.f_KEY_NUM3, CommonPhoneStrings.getInstance().f_THREE)
            Me.f_KEY_NUM4 = New GameKey(Canvas.f_KEY_NUM4, CommonPhoneStrings.getInstance().f_FOUR)
            Me.f_KEY_NUM5 = New GameKey(Canvas.f_KEY_NUM5, CommonPhoneStrings.getInstance().f_FIVE)
            Me.f_KEY_NUM6 = New GameKey(Canvas.f_KEY_NUM6, CommonPhoneStrings.getInstance().f_SIX)
            Me.f_KEY_NUM7 = New GameKey(Canvas.f_KEY_NUM7, CommonPhoneStrings.getInstance().f_SEVEN)
            Me.f_KEY_NUM8 = New GameKey(Canvas.f_KEY_NUM8, CommonPhoneStrings.getInstance().f_EIGHT)
            Me.f_KEY_NUM9 = New GameKey(Canvas.f_KEY_NUM9, CommonPhoneStrings.getInstance().f_NINE)
            Me.f_GAME_A = New GameKey(Canvas.f_GAME_A, "Game A")
            Me.f_GAME_B = New GameKey(Canvas.f_GAME_B, "Game B")
            Me.f_GAME_C = New GameKey(Canvas.f_GAME_C, "Game C")
            Me.f_GAME_D = New GameKey(Canvas.f_GAME_D, "Game D")
            Me.f_FIRE = New GameKey(Canvas.f_FIRE, CommonPhoneStrings.getInstance().f_FIRE)
            Me.f_LEVEL_DOWN = New GameKey(Canvas.f_KEY_NUM9 + 1, "Cheat Level Up")
            Me.f_LEVEL_UP = New GameKey(Canvas.f_KEY_NUM9 + 2, "Cheat Level Down")
        End Sub
    

        Public Shared Overloads Function getInstance() As GameKeyFactory
        If JR.same(GameKeyFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            GameKeyFactory.f_instance = New GameKeyFactory()
        End If
        Return CType(GameKeyFactory.f_instance, GameKeyFactory)
        End Function
    End Class

End Namespace

