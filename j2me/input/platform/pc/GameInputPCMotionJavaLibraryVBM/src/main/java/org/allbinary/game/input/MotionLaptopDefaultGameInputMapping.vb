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
        
        Dim pcKeyFactory As PCKeyFactory = PCKeyFactory.getInstance()
        Dim inputToGameKeyMapping As InputToGameKeyMapping = Me.getInputMapping()
        Dim gameKeyFactory As GameKeyFactory = GameKeyFactory.getInstance()
        Dim touchMotionGestureFactory As TouchMotionGestureFactory = TouchMotionGestureFactory.getInstance()
        Dim basicTouchInputFactory As BasicTouchInputFactory = BasicTouchInputFactory.getInstance()
        inputToGameKeyMapping.add(gameKeyFactory.f_FIRE, pcKeyFactory.f_ENTER)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM1, pcKeyFactory.f_FOUR)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM1, pcKeyFactory.f__P)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM1, pcKeyFactory.f_p)
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, pcKeyFactory.f_DPAD_UP)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, pcKeyFactory.f_DPAD_DOWN)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, pcKeyFactory.f_DPAD_LEFT)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, pcKeyFactory.f_DPAD_RIGHT)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM7, pcKeyFactory.f__Y)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM9, pcKeyFactory.f__I)
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, pcKeyFactory.f__U)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, pcKeyFactory.f__H)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, pcKeyFactory.f__J)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, pcKeyFactory.f__N)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM5, pcKeyFactory.f__M)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM7, pcKeyFactory.f_y)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM9, pcKeyFactory.f_i)
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, pcKeyFactory.f_u)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, pcKeyFactory.f_h)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, pcKeyFactory.f_j)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, pcKeyFactory.f_n)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM5, pcKeyFactory.f_m)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM7, pcKeyFactory.f__Q)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM9, pcKeyFactory.f__E)
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, pcKeyFactory.f__W)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, pcKeyFactory.f__A)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, pcKeyFactory.f__D)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, pcKeyFactory.f__S)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM5, pcKeyFactory.f__X)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM7, pcKeyFactory.f_q)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM9, pcKeyFactory.f_e)
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, pcKeyFactory.f_w)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, pcKeyFactory.f_a)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, pcKeyFactory.f_d)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, pcKeyFactory.f_s)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM5, pcKeyFactory.f_x)
        inputToGameKeyMapping.add(gameKeyFactory.f_UP, touchMotionGestureFactory.f_UP)
        inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, touchMotionGestureFactory.f_DOWN)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, touchMotionGestureFactory.f_LEFT)
        inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, touchMotionGestureFactory.f_RIGHT)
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
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM3, pcKeyFactory.f_THREE)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM0, pcKeyFactory.f_ZERO)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM0, pcKeyFactory.f_ONE)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM0, pcKeyFactory.f_SPACE)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_POUND, pcKeyFactory.f_DEL)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_POUND, pcKeyFactory.f_TWO)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_STAR, pcKeyFactory.f_ESCAPE)
        inputToGameKeyMapping.add(gameKeyFactory.f_KEY_STAR, pcKeyFactory.f_STAR)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEVEL_DOWN, pcKeyFactory.f_COMMA)
        inputToGameKeyMapping.add(gameKeyFactory.f_LEVEL_UP, pcKeyFactory.f_PERIOD)
        End Sub
    End Class

End Namespace

