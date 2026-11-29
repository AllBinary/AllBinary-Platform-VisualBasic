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

    Public Class MotionJ2MEDefaultGameInputMapping
        Inherits PersistentInputMapping
    

        Public Sub New()
            MyBase.New(GamePersistanceStrings.getInstance().f_DEFAULT_INPUT_MAPPING_RECORD_ID)
        
        Dim inputToGameKeyMapping As InputToGameKeyMapping = Me.getInputMapping()
        Dim gameKeyFactory As GameKeyFactory = GameKeyFactory.getInstance()
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, gameKeyFactory.f_KEY_NUM2)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, gameKeyFactory.f_KEY_NUM4)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, gameKeyFactory.f_KEY_NUM6)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, gameKeyFactory.f_KEY_NUM8)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM1, gameKeyFactory.f_GAME_A)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM3, gameKeyFactory.f_GAME_B)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM7, gameKeyFactory.f_GAME_C)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM9, gameKeyFactory.f_GAME_D)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEVEL_DOWN, gameKeyFactory.f_LEVEL_DOWN)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEVEL_UP, gameKeyFactory.f_LEVEL_UP)
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, gameKeyFactory.f_UP)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, gameKeyFactory.f_DOWN)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, gameKeyFactory.f_LEFT)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, gameKeyFactory.f_RIGHT)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_POUND, gameKeyFactory.f_KEY_POUND)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_STAR, gameKeyFactory.f_KEY_STAR)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM1, gameKeyFactory.f_KEY_NUM1)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM3, gameKeyFactory.f_KEY_NUM3)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM5, gameKeyFactory.f_KEY_NUM5)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM7, gameKeyFactory.f_KEY_NUM7)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM9, gameKeyFactory.f_KEY_NUM9)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM0, gameKeyFactory.f_KEY_NUM0)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM1, gameKeyFactory.f_FIRE)
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, TouchMotionGestureFactory.getInstance().f_UP)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, TouchMotionGestureFactory.getInstance().f_DOWN)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, TouchMotionGestureFactory.getInstance().f_LEFT)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, TouchMotionGestureFactory.getInstance().f_RIGHT)
        Dim basicTouchInputFactory As BasicTouchInputFactory = BasicTouchInputFactory.getInstance()
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, basicTouchInputFactory.f_UP)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, basicTouchInputFactory.f_LEFT)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, basicTouchInputFactory.f_RIGHT)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, basicTouchInputFactory.f_DOWN)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM0, basicTouchInputFactory.f_SPECIAL_BUTTON_FIVE)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM7, basicTouchInputFactory.f_SPECIAL_BUTTON_FOUR)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM9, basicTouchInputFactory.f_SPECIAL_BUTTON_THREE)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM1, basicTouchInputFactory.f_SPECIAL_BUTTON_TWO)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM3, basicTouchInputFactory.f_SPECIAL_BUTTON_ONE)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM2, basicTouchInputFactory.f_SPECIAL_BUTTON_SIX)
        End Sub
    End Class

End Namespace

