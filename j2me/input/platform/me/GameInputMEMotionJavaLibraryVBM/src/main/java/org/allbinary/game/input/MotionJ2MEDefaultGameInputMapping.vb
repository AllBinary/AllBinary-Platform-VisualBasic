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
        
        Dim inputToGameKeyMapping_ As InputToGameKeyMapping = Me.getInputMapping()
        Dim gameKeyFactory_ As GameKeyFactory = GameKeyFactory.getInstance()
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, gameKeyFactory_.f_KEY_NUM2)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, gameKeyFactory_.f_KEY_NUM4)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, gameKeyFactory_.f_KEY_NUM6)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, gameKeyFactory_.f_KEY_NUM8)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM1, gameKeyFactory_.f_GAME_A)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM3, gameKeyFactory_.f_GAME_B)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM7, gameKeyFactory_.f_GAME_C)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM9, gameKeyFactory_.f_GAME_D)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEVEL_DOWN, gameKeyFactory_.f_LEVEL_DOWN)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEVEL_UP, gameKeyFactory_.f_LEVEL_UP)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, gameKeyFactory_.f_UP)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, gameKeyFactory_.f_DOWN)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, gameKeyFactory_.f_LEFT)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, gameKeyFactory_.f_RIGHT)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_POUND, gameKeyFactory_.f_KEY_POUND)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_STAR, gameKeyFactory_.f_KEY_STAR)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM1, gameKeyFactory_.f_KEY_NUM1)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM3, gameKeyFactory_.f_KEY_NUM3)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM5, gameKeyFactory_.f_KEY_NUM5)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM7, gameKeyFactory_.f_KEY_NUM7)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM9, gameKeyFactory_.f_KEY_NUM9)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM0, gameKeyFactory_.f_KEY_NUM0)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM1, gameKeyFactory_.f_FIRE)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, TouchMotionGestureFactory.getInstance().f_UP)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, TouchMotionGestureFactory.getInstance().f_DOWN)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, TouchMotionGestureFactory.getInstance().f_LEFT)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, TouchMotionGestureFactory.getInstance().f_RIGHT)
        Dim basicTouchInputFactory_ As BasicTouchInputFactory = BasicTouchInputFactory.getInstance()
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, basicTouchInputFactory_.f_UP)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, basicTouchInputFactory_.f_LEFT)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, basicTouchInputFactory_.f_RIGHT)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, basicTouchInputFactory_.f_DOWN)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM0, basicTouchInputFactory_.f_SPECIAL_BUTTON_FIVE)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM7, basicTouchInputFactory_.f_SPECIAL_BUTTON_FOUR)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM9, basicTouchInputFactory_.f_SPECIAL_BUTTON_THREE)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM1, basicTouchInputFactory_.f_SPECIAL_BUTTON_TWO)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM3, basicTouchInputFactory_.f_SPECIAL_BUTTON_ONE)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM2, basicTouchInputFactory_.f_SPECIAL_BUTTON_SIX)
        End Sub
    End Class

End Namespace

