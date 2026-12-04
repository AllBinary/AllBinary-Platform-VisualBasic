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

    Public Class PCKeyFactory
        Public f_keyEventWrapper As ABKeyEventWrapper
        Public f_UNKNOWN As PCGameKey
        Public f_ENTER As PCGameKey
        Public f__A As PCGameKey
        Public f__B As PCGameKey
        Public f__C As PCGameKey
        Public f__D As PCGameKey
        Public f__E As PCGameKey
        Public f__F As PCGameKey
        Public f__G As PCGameKey
        Public f__H As PCGameKey
        Public f__I As PCGameKey
        Public f__J As PCGameKey
        Public f__K As PCGameKey
        Public f__L As PCGameKey
        Public f__M As PCGameKey
        Public f__N As PCGameKey
        Public f__O As PCGameKey
        Public f__P As PCGameKey
        Public f__Q As PCGameKey
        Public f__R As PCGameKey
        Public f__S As PCGameKey
        Public f__T As PCGameKey
        Public f__U As PCGameKey
        Public f__V As PCGameKey
        Public f__W As PCGameKey
        Public f__X As PCGameKey
        Public f__Y As PCGameKey
        Public f__Z As PCGameKey
        Public f_a As PCGameKey
        Public f_b As PCGameKey
        Public f_c As PCGameKey
        Public f_d As PCGameKey
        Public f_e As PCGameKey
        Public f_f As PCGameKey
        Public f_g As PCGameKey
        Public f_h As PCGameKey
        Public f_i As PCGameKey
        Public f_j As PCGameKey
        Public f_k As PCGameKey
        Public f_l As PCGameKey
        Public f_m As PCGameKey
        Public f_n As PCGameKey
        Public f_o As PCGameKey
        Public f_p As PCGameKey
        Public f_q As PCGameKey
        Public f_r As PCGameKey
        Public f_s As PCGameKey
        Public f_t As PCGameKey
        Public f_u As PCGameKey
        Public f_v As PCGameKey
        Public f_w As PCGameKey
        Public f_x As PCGameKey
        Public f_y As PCGameKey
        Public f_z As PCGameKey
        Public f_ZERO As PCGameKey
        Public f_ONE As PCGameKey
        Public f_TWO As PCGameKey
        Public f_THREE As PCGameKey
        Public f_FOUR As PCGameKey
        Public f_FIVE As PCGameKey
        Public f_SIX As PCGameKey
        Public f_SEVEN As PCGameKey
        Public f_EIGHT As PCGameKey
        Public f_NINE As PCGameKey
        Public f_DPAD_UP As PCGameKey
        Public f_DPAD_DOWN As PCGameKey
        Public f_DPAD_LEFT As PCGameKey
        Public f_DPAD_RIGHT As PCGameKey
        Public f_DPAD_UP2 As PCGameKey
        Public f_DPAD_DOWN2 As PCGameKey
        Public f_DPAD_LEFT2 As PCGameKey
        Public f_DPAD_RIGHT2 As PCGameKey
        Public f_COMMA As PCGameKey
        Public f_SPACE As PCGameKey
        Public f_DEL As PCGameKey
        Public f_STAR As PCGameKey
        Public f_QUESTION As PCGameKey
        Public f_PERIOD As PCGameKey
        Public f_ESCAPE As PCGameKey
        Public f_BACK_SPACE As PCGameKey
        Public Shared f_SINGLETON As PCKeyFactory

        Shared Sub New()
            PCKeyFactory.f_SINGLETON = New PCKeyFactory()
        End Sub

        Public Sub New()
            Me.jfields_PCKeyFactory()
        End Sub

        Private Sub jfields_PCKeyFactory()
            Me.f_keyEventWrapper = ABKeyEventWrapper.getInstance()
            Me.f_UNKNOWN = New PCGameKey(Me.f_keyEventWrapper.f_VK_UNDEFINED, "UNKNOWN")
            Me.f_ENTER = New PCGameKey(5, "Enter")
            Me.f__A = New PCGameKey(Me.f_keyEventWrapper.f_VK_A, "A")
            Me.f__B = New PCGameKey(Me.f_keyEventWrapper.f_VK_B, "B")
            Me.f__C = New PCGameKey(Me.f_keyEventWrapper.f_VK_C, "C")
            Me.f__D = New PCGameKey(Me.f_keyEventWrapper.f_VK_D, "D")
            Me.f__E = New PCGameKey(Me.f_keyEventWrapper.f_VK_E, "E")
            Me.f__F = New PCGameKey(Me.f_keyEventWrapper.f_VK_F, "F")
            Me.f__G = New PCGameKey(Me.f_keyEventWrapper.f_VK_G, "G")
            Me.f__H = New PCGameKey(Me.f_keyEventWrapper.f_VK_H, "H")
            Me.f__I = New PCGameKey(Me.f_keyEventWrapper.f_VK_I, "I")
            Me.f__J = New PCGameKey(Me.f_keyEventWrapper.f_VK_J, "J")
            Me.f__K = New PCGameKey(Me.f_keyEventWrapper.f_VK_K, "K")
            Me.f__L = New PCGameKey(Me.f_keyEventWrapper.f_VK_L, "L")
            Me.f__M = New PCGameKey(Me.f_keyEventWrapper.f_VK_M, "M")
            Me.f__N = New PCGameKey(Me.f_keyEventWrapper.f_VK_N, "N")
            Me.f__O = New PCGameKey(Me.f_keyEventWrapper.f_VK_O, "O")
            Me.f__P = New PCGameKey(Me.f_keyEventWrapper.f_VK_P, "P")
            Me.f__Q = New PCGameKey(Me.f_keyEventWrapper.f_VK_Q, "Q")
            Me.f__R = New PCGameKey(Me.f_keyEventWrapper.f_VK_R, "R")
            Me.f__S = New PCGameKey(Me.f_keyEventWrapper.f_VK_S, "S")
            Me.f__T = New PCGameKey(Me.f_keyEventWrapper.f_VK_T, "T")
            Me.f__U = New PCGameKey(Me.f_keyEventWrapper.f_VK_U, "U")
            Me.f__V = New PCGameKey(Me.f_keyEventWrapper.f_VK_V, "V")
            Me.f__W = New PCGameKey(Me.f_keyEventWrapper.f_VK_W, "W")
            Me.f__X = New PCGameKey(Me.f_keyEventWrapper.f_VK_X, "X")
            Me.f__Y = New PCGameKey(Me.f_keyEventWrapper.f_VK_Y, "Y")
            Me.f__Z = New PCGameKey(Me.f_keyEventWrapper.f_VK_Z, "Z")
            Me.f_a = New PCGameKey(97, "a")
            Me.f_b = New PCGameKey(98, "b")
            Me.f_c = New PCGameKey(99, "c")
            Me.f_d = New PCGameKey(100, "d")
            Me.f_e = New PCGameKey(101, "e")
            Me.f_f = New PCGameKey(102, "f")
            Me.f_g = New PCGameKey(103, "g")
            Me.f_h = New PCGameKey(104, "h")
            Me.f_i = New PCGameKey(105, "i")
            Me.f_j = New PCGameKey(106, "j")
            Me.f_k = New PCGameKey(107, "k")
            Me.f_l = New PCGameKey(108, "l")
            Me.f_m = New PCGameKey(109, "m")
            Me.f_n = New PCGameKey(110, "n")
            Me.f_o = New PCGameKey(111, "o")
            Me.f_p = New PCGameKey(112, "p")
            Me.f_q = New PCGameKey(113, "q")
            Me.f_r = New PCGameKey(114, "r")
            Me.f_s = New PCGameKey(115, "s")
            Me.f_t = New PCGameKey(116, "t")
            Me.f_u = New PCGameKey(117, "u")
            Me.f_v = New PCGameKey(118, "v")
            Me.f_w = New PCGameKey(119, "w")
            Me.f_x = New PCGameKey(120, PositionStrings.getInstance().f_X)
            Me.f_y = New PCGameKey(121, PositionStrings.getInstance().f_Y)
            Me.f_z = New PCGameKey(122, "z")
            Me.f_ZERO = New PCGameKey(Me.f_keyEventWrapper.f_VK_0, CommonPhoneStrings.getInstance().f_ZERO)
            Me.f_ONE = New PCGameKey(Me.f_keyEventWrapper.f_VK_1, CommonPhoneStrings.getInstance().f_ONE)
            Me.f_TWO = New PCGameKey(Me.f_keyEventWrapper.f_VK_2, CommonPhoneStrings.getInstance().f_TWO)
            Me.f_THREE = New PCGameKey(Me.f_keyEventWrapper.f_VK_3, CommonPhoneStrings.getInstance().f_THREE)
            Me.f_FOUR = New PCGameKey(Me.f_keyEventWrapper.f_VK_4, CommonPhoneStrings.getInstance().f_FOUR)
            Me.f_FIVE = New PCGameKey(Me.f_keyEventWrapper.f_VK_5, CommonPhoneStrings.getInstance().f_FIVE)
            Me.f_SIX = New PCGameKey(Me.f_keyEventWrapper.f_VK_6, CommonPhoneStrings.getInstance().f_SIX)
            Me.f_SEVEN = New PCGameKey(Me.f_keyEventWrapper.f_VK_7, CommonPhoneStrings.getInstance().f_SEVEN)
            Me.f_EIGHT = New PCGameKey(Me.f_keyEventWrapper.f_VK_8, CommonPhoneStrings.getInstance().f_EIGHT)
            Me.f_NINE = New PCGameKey(Me.f_keyEventWrapper.f_VK_9, CommonPhoneStrings.getInstance().f_NINE)
            Me.f_DPAD_UP = New PCGameKey(Me.f_keyEventWrapper.f_VK_UP, CommonPhoneStrings.getInstance().f_UP)
            Me.f_DPAD_DOWN = New PCGameKey(Me.f_keyEventWrapper.f_VK_DOWN, CommonPhoneStrings.getInstance().f_DOWN)
            Me.f_DPAD_LEFT = New PCGameKey(Me.f_keyEventWrapper.f_VK_LEFT, CommonPhoneStrings.getInstance().f_LEFT)
            Me.f_DPAD_RIGHT = New PCGameKey(Me.f_keyEventWrapper.f_VK_RIGHT, CommonPhoneStrings.getInstance().f_RIGHT)
            Me.f_DPAD_UP2 = Me.f_DPAD_UP
            Me.f_DPAD_DOWN2 = Me.f_DPAD_DOWN
            Me.f_DPAD_LEFT2 = Me.f_DPAD_LEFT
            Me.f_DPAD_RIGHT2 = Me.f_DPAD_RIGHT
            Me.f_COMMA = New PCGameKey(Me.f_keyEventWrapper.f_VK_COMMA, "COMMA")
            Me.f_SPACE = New PCGameKey(Me.f_keyEventWrapper.f_VK_SPACE, "SPACE")
            Me.f_DEL = New PCGameKey(Me.f_keyEventWrapper.f_VK_DELETE, "DEL")
            Me.f_STAR = New PCGameKey(42, CommonPhoneStrings.getInstance().f_STAR)
            Me.f_QUESTION = New PCGameKey(47, "?")
            Me.f_PERIOD = New PCGameKey(Me.f_keyEventWrapper.f_VK_PERIOD, CommonSeps.getInstance().f_PERIOD)
            Me.f_ESCAPE = New PCGameKey(Me.f_keyEventWrapper.f_VK_ESCAPE, "Esc")
            Me.f_BACK_SPACE = New PCGameKey(Me.f_keyEventWrapper.f_VK_BACK_SPACE, "Backspace")
        End Sub
    

        Public Shared Overloads Function getInstance() As PCKeyFactory
        Return PCKeyFactory.f_SINGLETON
        End Function
    

        Public Overridable Overloads Function isSubmission(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_ENTER) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isDelete(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_DEL) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isBackSpace(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_BACK_SPACE) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isUp(ByVal input_ As Input) As Boolean
        If (JR.same(input_, Me.f_DPAD_UP)) OrElse (JR.same(input_, Me.f_DPAD_UP2)) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isDown(ByVal input_ As Input) As Boolean
        If (JR.same(input_, Me.f_DPAD_DOWN)) OrElse (JR.same(input_, Me.f_DPAD_DOWN2)) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isLeft(ByVal input_ As Input) As Boolean
        If (JR.same(input_, Me.f_DPAD_LEFT)) OrElse (JR.same(input_, Me.f_DPAD_LEFT2)) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isRight(ByVal input_ As Input) As Boolean
        If (JR.same(input_, Me.f_DPAD_RIGHT)) OrElse (JR.same(input_, Me.f_DPAD_RIGHT2)) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isEnter(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_ENTER) Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

