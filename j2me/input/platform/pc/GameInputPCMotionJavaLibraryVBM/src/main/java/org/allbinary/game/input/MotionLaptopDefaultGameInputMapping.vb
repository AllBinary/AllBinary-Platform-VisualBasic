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

    Public Class MotionLaptopDefaultGameInputMapping
        Inherits PersistentInputMapping
    

        Public Sub New()
            MyBase.New(GamePersistanceStrings.getInstance().f_DEFAULT_INPUT_MAPPING_RECORD_ID)
        
        Dim pcKeyFactory_ As PCKeyFactory = PCKeyFactory.getInstance()
        Dim inputToGameKeyMapping_ As InputToGameKeyMapping = Me.getInputMapping()
        Dim gameKeyFactory_ As GameKeyFactory = GameKeyFactory.getInstance()
        Dim touchMotionGestureFactory_ As TouchMotionGestureFactory = TouchMotionGestureFactory.getInstance()
        Dim basicTouchInputFactory_ As BasicTouchInputFactory = BasicTouchInputFactory.getInstance()
        inputToGameKeyMapping_.add(gameKeyFactory_.f_FIRE, pcKeyFactory_.f_ENTER)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM1, pcKeyFactory_.f_FOUR)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM1, pcKeyFactory_.f__P)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM1, pcKeyFactory_.f_p)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, pcKeyFactory_.f_DPAD_UP)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, pcKeyFactory_.f_DPAD_DOWN)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, pcKeyFactory_.f_DPAD_LEFT)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, pcKeyFactory_.f_DPAD_RIGHT)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM7, pcKeyFactory_.f__Y)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM9, pcKeyFactory_.f__I)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, pcKeyFactory_.f__U)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, pcKeyFactory_.f__H)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, pcKeyFactory_.f__J)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, pcKeyFactory_.f__N)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM5, pcKeyFactory_.f__M)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM7, pcKeyFactory_.f_y)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM9, pcKeyFactory_.f_i)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, pcKeyFactory_.f_u)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, pcKeyFactory_.f_h)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, pcKeyFactory_.f_j)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, pcKeyFactory_.f_n)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM5, pcKeyFactory_.f_m)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM7, pcKeyFactory_.f__Q)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM9, pcKeyFactory_.f__E)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, pcKeyFactory_.f__W)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, pcKeyFactory_.f__A)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, pcKeyFactory_.f__D)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, pcKeyFactory_.f__S)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM5, pcKeyFactory_.f__X)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM7, pcKeyFactory_.f_q)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM9, pcKeyFactory_.f_e)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, pcKeyFactory_.f_w)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, pcKeyFactory_.f_a)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, pcKeyFactory_.f_d)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, pcKeyFactory_.f_s)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM5, pcKeyFactory_.f_x)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_UP, touchMotionGestureFactory_.f_UP)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_DOWN, touchMotionGestureFactory_.f_DOWN)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEFT, touchMotionGestureFactory_.f_LEFT)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_RIGHT, touchMotionGestureFactory_.f_RIGHT)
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
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM3, pcKeyFactory_.f_THREE)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM0, pcKeyFactory_.f_ZERO)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM0, pcKeyFactory_.f_ONE)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_NUM0, pcKeyFactory_.f_SPACE)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_POUND, pcKeyFactory_.f_DEL)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_POUND, pcKeyFactory_.f_TWO)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_STAR, pcKeyFactory_.f_ESCAPE)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_KEY_STAR, pcKeyFactory_.f_STAR)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEVEL_DOWN, pcKeyFactory_.f_COMMA)
        inputToGameKeyMapping_.add(gameKeyFactory_.f_LEVEL_UP, pcKeyFactory_.f_PERIOD)
        End Sub
    End Class

End Namespace

