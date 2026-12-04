' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AndroidKeyFactory
        Inherits ActivityFractureUtil
        Public f_logUtil As LogUtil
        Public f_UNKNOWN As AndroidGameKey
        Public f_KEYCODE_BUTTON_L1 As AndroidGameKey
        Public f_KEYCODE_BUTTON_R1 As AndroidGameKey
        Public f_KEYCODE_BUTTON_THUMBR As AndroidGameKey
        Public f_KEYCODE_BUTTON_THUMBL As AndroidGameKey
        Public f_KEYCODE_BUTTON_START As AndroidGameKey
        Public f_KEYCODE_BUTTON_MODE As AndroidGameKey
        Public f_KEYCODE_BUTTON_B As AndroidGameKey
        Public f_KEYCODE_BUTTON_A As AndroidGameKey
        Public f_KEYCODE_BUTTON_X As AndroidGameKey
        Public f_KEYCODE_BUTTON_Y As AndroidGameKey
        Public f_KEYCODE_BUTTON_L2 As AndroidGameKey
        Public f_KEYCODE_BUTTON_R2 As AndroidGameKey
        Public f_KEYCODE_BUTTON_SELECT As AndroidGameKey
        Public f_KEYCODE_BUTTON_C As AndroidGameKey
        Public f_KEYCODE_BUTTON_Z As AndroidGameKey
        Public f_KEYCODE_BUTTON_1 As AndroidGameKey
        Public f_KEYCODE_BUTTON_10 As AndroidGameKey
        Public f_KEYCODE_BUTTON_11 As AndroidGameKey
        Public f_KEYCODE_BUTTON_12 As AndroidGameKey
        Public f_KEYCODE_BUTTON_13 As AndroidGameKey
        Public f_KEYCODE_BUTTON_14 As AndroidGameKey
        Public f_KEYCODE_BUTTON_15 As AndroidGameKey
        Public f_KEYCODE_BUTTON_16 As AndroidGameKey
        Public f_KEYCODE_BUTTON_2 As AndroidGameKey
        Public f_KEYCODE_BUTTON_3 As AndroidGameKey
        Public f_KEYCODE_BUTTON_4 As AndroidGameKey
        Public f_KEYCODE_BUTTON_5 As AndroidGameKey
        Public f_KEYCODE_BUTTON_6 As AndroidGameKey
        Public f_KEYCODE_BUTTON_7 As AndroidGameKey
        Public f_KEYCODE_BUTTON_8 As AndroidGameKey
        Public f_KEYCODE_BUTTON_9 As AndroidGameKey
        Public f_SOFT_LEFT As AndroidGameKey
        Public f_SOFT_RIGHT As AndroidGameKey
        Public f_HOME As AndroidGameKey
        Public f_BACK As AndroidGameKey
        Public f_CALL As AndroidGameKey
        Public f_ENDCALL As AndroidGameKey
        Public f_ZERO As AndroidGameKey
        Public f_ONE As AndroidGameKey
        Public f_TWO As AndroidGameKey
        Public f_THREE As AndroidGameKey
        Public f_FOUR As AndroidGameKey
        Public f_FIVE As AndroidGameKey
        Public f_SIX As AndroidGameKey
        Public f_SEVEN As AndroidGameKey
        Public f_EIGHT As AndroidGameKey
        Public f_NINE As AndroidGameKey
        Public f_STAR As AndroidGameKey
        Public f_POUND As AndroidGameKey
        Public f_DPAD_UP As AndroidGameKey
        Public f_DPAD_DOWN As AndroidGameKey
        Public f_DPAD_LEFT As AndroidGameKey
        Public f_DPAD_RIGHT As AndroidGameKey
        Public f_DPAD_CENTER As AndroidGameKey
        Public f_VOLUME_UP As AndroidGameKey
        Public f_VOLUME_DOWN As AndroidGameKey
        Public f_POWER As AndroidGameKey
        Public f_CAMERA As AndroidGameKey
        Public f_CLEAR As AndroidGameKey
        Public f_A As AndroidGameKey
        Public f_B As AndroidGameKey
        Public f_C As AndroidGameKey
        Public f_D As AndroidGameKey
        Public f_E As AndroidGameKey
        Public f_F As AndroidGameKey
        Public f_G As AndroidGameKey
        Public f_H As AndroidGameKey
        Public f_I As AndroidGameKey
        Public f_J As AndroidGameKey
        Public f_K As AndroidGameKey
        Public f_L As AndroidGameKey
        Public f_M As AndroidGameKey
        Public f_N As AndroidGameKey
        Public f_O As AndroidGameKey
        Public f_P As AndroidGameKey
        Public f_Q As AndroidGameKey
        Public f_R As AndroidGameKey
        Public f_S As AndroidGameKey
        Public f_T As AndroidGameKey
        Public f_U As AndroidGameKey
        Public f_V As AndroidGameKey
        Public f_W As AndroidGameKey
        Public f_X As AndroidGameKey
        Public f_Y As AndroidGameKey
        Public f_Z As AndroidGameKey
        Public f_COMMA As AndroidGameKey
        Public f_PERIOD As AndroidGameKey
        Public f_ALT_LEFT As AndroidGameKey
        Public f_ALT_RIGHT As AndroidGameKey
        Public f_SHIFT_LEFT As AndroidGameKey
        Public f_SHIFT_RIGHT As AndroidGameKey
        Public f_TAB As AndroidGameKey
        Public f_SPACE As AndroidGameKey
        Public f_SYM As AndroidGameKey
        Public f_EXPLORER As AndroidGameKey
        Public f_ENVELOPE As AndroidGameKey
        Public f_ENTER As AndroidGameKey
        Public f_DEL As AndroidGameKey
        Public f_GRAVE As AndroidGameKey
        Public f_MINUS As AndroidGameKey
        Public f_EQUALS As AndroidGameKey
        Public f_LEFT_BRACKET As AndroidGameKey
        Public f_RIGHT_BRACKET As AndroidGameKey
        Public f_BACKSLASH As AndroidGameKey
        Public f_SEMICOLON As AndroidGameKey
        Public f_APOSTROPHE As AndroidGameKey
        Public f_SLASH As AndroidGameKey
        Public f_AT As AndroidGameKey
        Public f_NUM As AndroidGameKey
        Public f_HEADSETHOOK As AndroidGameKey
        Public f_FOCUS As AndroidGameKey
        Public f_PLUS As AndroidGameKey
        Public f_MENU As AndroidGameKey
        Public f_NOTIFICATION As AndroidGameKey
        Public f_SEARCH As AndroidGameKey

        Public Sub New()
            Me.jfields_AndroidKeyFactory()
        End Sub

        Private Sub jfields_AndroidKeyFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_UNKNOWN = New AndroidGameKey(KeyEvent.f_KEYCODE_UNKNOWN, "UNKNOWN")
            Me.f_KEYCODE_BUTTON_L1 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_R1 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_THUMBR = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_THUMBL = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_START = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_MODE = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_B = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_A = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_X = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_Y = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_L2 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_R2 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_SELECT = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_C = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_Z = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_1 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_10 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_11 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_12 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_13 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_14 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_15 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_16 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_2 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_3 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_4 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_5 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_6 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_7 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_8 = Me.f_UNKNOWN
            Me.f_KEYCODE_BUTTON_9 = Me.f_UNKNOWN
            Me.f_SOFT_LEFT = New AndroidGameKey(KeyEvent.f_KEYCODE_SOFT_LEFT, "SOFT_LEFT")
            Me.f_SOFT_RIGHT = New AndroidGameKey(KeyEvent.f_KEYCODE_SOFT_RIGHT, "SOFT_RIGHT")
            Me.f_HOME = New AndroidGameKey(KeyEvent.f_KEYCODE_HOME, "HOME")
            Me.f_BACK = New AndroidGameKey(KeyEvent.f_KEYCODE_BACK, "BACK")
            Me.f_CALL = New AndroidGameKey(KeyEvent.f_KEYCODE_CALL, "CALL")
            Me.f_ENDCALL = New AndroidGameKey(KeyEvent.f_KEYCODE_ENDCALL, "ENDCALL")
            Me.f_ZERO = New AndroidGameKey(KeyEvent.f_KEYCODE_0, CommonPhoneStrings.getInstance().f_ZERO)
            Me.f_ONE = New AndroidGameKey(KeyEvent.f_KEYCODE_1, CommonPhoneStrings.getInstance().f_ONE)
            Me.f_TWO = New AndroidGameKey(KeyEvent.f_KEYCODE_2, CommonPhoneStrings.getInstance().f_TWO)
            Me.f_THREE = New AndroidGameKey(KeyEvent.f_KEYCODE_3, CommonPhoneStrings.getInstance().f_THREE)
            Me.f_FOUR = New AndroidGameKey(KeyEvent.f_KEYCODE_4, CommonPhoneStrings.getInstance().f_FOUR)
            Me.f_FIVE = New AndroidGameKey(KeyEvent.f_KEYCODE_5, CommonPhoneStrings.getInstance().f_FIVE)
            Me.f_SIX = New AndroidGameKey(KeyEvent.f_KEYCODE_6, CommonPhoneStrings.getInstance().f_SIX)
            Me.f_SEVEN = New AndroidGameKey(KeyEvent.f_KEYCODE_7, CommonPhoneStrings.getInstance().f_SEVEN)
            Me.f_EIGHT = New AndroidGameKey(KeyEvent.f_KEYCODE_8, CommonPhoneStrings.getInstance().f_EIGHT)
            Me.f_NINE = New AndroidGameKey(KeyEvent.f_KEYCODE_9, CommonPhoneStrings.getInstance().f_NINE)
            Me.f_STAR = New AndroidGameKey(KeyEvent.f_KEYCODE_STAR, CommonPhoneStrings.getInstance().f_STAR)
            Me.f_POUND = New AndroidGameKey(KeyEvent.f_KEYCODE_POUND, CommonPhoneStrings.getInstance().f_POUND)
            Me.f_DPAD_UP = New AndroidGameKey(KeyEvent.f_KEYCODE_DPAD_UP, "UP")
            Me.f_DPAD_DOWN = New AndroidGameKey(KeyEvent.f_KEYCODE_DPAD_DOWN, "DOWN")
            Me.f_DPAD_LEFT = New AndroidGameKey(KeyEvent.f_KEYCODE_DPAD_LEFT, "LEFT")
            Me.f_DPAD_RIGHT = New AndroidGameKey(KeyEvent.f_KEYCODE_DPAD_RIGHT, "RIGHT")
            Me.f_DPAD_CENTER = New AndroidGameKey(KeyEvent.f_KEYCODE_DPAD_CENTER, "CENTER")
            Me.f_VOLUME_UP = New AndroidGameKey(KeyEvent.f_KEYCODE_VOLUME_UP, "VOLUME_UP")
            Me.f_VOLUME_DOWN = New AndroidGameKey(KeyEvent.f_KEYCODE_VOLUME_DOWN, "VOLUME_DOWN")
            Me.f_POWER = New AndroidGameKey(KeyEvent.f_KEYCODE_POWER, "POWER")
            Me.f_CAMERA = New AndroidGameKey(KeyEvent.f_KEYCODE_CAMERA, "CAMERA")
            Me.f_CLEAR = New AndroidGameKey(KeyEvent.f_KEYCODE_CLEAR, "CLEAR")
            Me.f_A = New AndroidGameKey(KeyEvent.f_KEYCODE_A, "A")
            Me.f_B = New AndroidGameKey(KeyEvent.f_KEYCODE_B, "B")
            Me.f_C = New AndroidGameKey(KeyEvent.f_KEYCODE_C, "C")
            Me.f_D = New AndroidGameKey(KeyEvent.f_KEYCODE_D, "D")
            Me.f_E = New AndroidGameKey(KeyEvent.f_KEYCODE_E, "E")
            Me.f_F = New AndroidGameKey(KeyEvent.f_KEYCODE_F, "F")
            Me.f_G = New AndroidGameKey(KeyEvent.f_KEYCODE_G, "G")
            Me.f_H = New AndroidGameKey(KeyEvent.f_KEYCODE_H, "H")
            Me.f_I = New AndroidGameKey(KeyEvent.f_KEYCODE_I, "I")
            Me.f_J = New AndroidGameKey(KeyEvent.f_KEYCODE_J, "J")
            Me.f_K = New AndroidGameKey(KeyEvent.f_KEYCODE_K, "K")
            Me.f_L = New AndroidGameKey(KeyEvent.f_KEYCODE_L, "L")
            Me.f_M = New AndroidGameKey(KeyEvent.f_KEYCODE_M, "M")
            Me.f_N = New AndroidGameKey(KeyEvent.f_KEYCODE_N, "N")
            Me.f_O = New AndroidGameKey(KeyEvent.f_KEYCODE_O, "O")
            Me.f_P = New AndroidGameKey(KeyEvent.f_KEYCODE_P, "P")
            Me.f_Q = New AndroidGameKey(KeyEvent.f_KEYCODE_Q, "Q")
            Me.f_R = New AndroidGameKey(KeyEvent.f_KEYCODE_R, "R")
            Me.f_S = New AndroidGameKey(KeyEvent.f_KEYCODE_S, "S")
            Me.f_T = New AndroidGameKey(KeyEvent.f_KEYCODE_T, "T")
            Me.f_U = New AndroidGameKey(KeyEvent.f_KEYCODE_U, "U")
            Me.f_V = New AndroidGameKey(KeyEvent.f_KEYCODE_V, "V")
            Me.f_W = New AndroidGameKey(KeyEvent.f_KEYCODE_W, "W")
            Me.f_X = New AndroidGameKey(KeyEvent.f_KEYCODE_X, "X")
            Me.f_Y = New AndroidGameKey(KeyEvent.f_KEYCODE_Y, "Y")
            Me.f_Z = New AndroidGameKey(KeyEvent.f_KEYCODE_Z, "Z")
            Me.f_COMMA = New AndroidGameKey(KeyEvent.f_KEYCODE_COMMA, "COMMA")
            Me.f_PERIOD = New AndroidGameKey(KeyEvent.f_KEYCODE_PERIOD, AbPathData.getInstance().f_EXTENSION_SEP)
            Me.f_ALT_LEFT = New AndroidGameKey(KeyEvent.f_KEYCODE_ALT_LEFT, "ALT_LEFT")
            Me.f_ALT_RIGHT = New AndroidGameKey(KeyEvent.f_KEYCODE_ALT_RIGHT, "ALT_RIGHT")
            Me.f_SHIFT_LEFT = New AndroidGameKey(KeyEvent.f_KEYCODE_SHIFT_LEFT, "SHIFT_LEFT")
            Me.f_SHIFT_RIGHT = New AndroidGameKey(KeyEvent.f_KEYCODE_SHIFT_RIGHT, "SHIFT_RIGHT")
            Me.f_TAB = New AndroidGameKey(KeyEvent.f_KEYCODE_TAB, "TAB")
            Me.f_SPACE = New AndroidGameKey(KeyEvent.f_KEYCODE_SPACE, "SPACE")
            Me.f_SYM = New AndroidGameKey(KeyEvent.f_KEYCODE_SYM, "SYM")
            Me.f_EXPLORER = New AndroidGameKey(KeyEvent.f_KEYCODE_EXPLORER, "EXPLORER")
            Me.f_ENVELOPE = New AndroidGameKey(KeyEvent.f_KEYCODE_ENVELOPE, "ENVELOPE")
            Me.f_ENTER = New AndroidGameKey(KeyEvent.f_KEYCODE_ENTER, "ENTER")
            Me.f_DEL = New AndroidGameKey(KeyEvent.f_KEYCODE_DEL, "DEL")
            Me.f_GRAVE = New AndroidGameKey(KeyEvent.f_KEYCODE_GRAVE, "GRAVE")
            Me.f_MINUS = New AndroidGameKey(KeyEvent.f_KEYCODE_MINUS, "MINUS")
            Me.f_EQUALS = New AndroidGameKey(KeyEvent.f_KEYCODE_EQUALS, "EQUALS")
            Me.f_LEFT_BRACKET = New AndroidGameKey(KeyEvent.f_KEYCODE_LEFT_BRACKET, "LEFT_BRACKET")
            Me.f_RIGHT_BRACKET = New AndroidGameKey(KeyEvent.f_KEYCODE_RIGHT_BRACKET, "RIGHT_BRACKET")
            Me.f_BACKSLASH = New AndroidGameKey(KeyEvent.f_KEYCODE_BACKSLASH, "BACKSLASH")
            Me.f_SEMICOLON = New AndroidGameKey(KeyEvent.f_KEYCODE_SEMICOLON, "SEMICOLON")
            Me.f_APOSTROPHE = New AndroidGameKey(KeyEvent.f_KEYCODE_APOSTROPHE, "APOSTROPHE")
            Me.f_SLASH = New AndroidGameKey(KeyEvent.f_KEYCODE_SLASH, "SLASH")
            Me.f_AT = New AndroidGameKey(KeyEvent.f_KEYCODE_AT, "AT")
            Me.f_NUM = New AndroidGameKey(KeyEvent.f_KEYCODE_NUM, "NUM")
            Me.f_HEADSETHOOK = New AndroidGameKey(KeyEvent.f_KEYCODE_HEADSETHOOK, "HEADSETHOOK")
            Me.f_FOCUS = New AndroidGameKey(KeyEvent.f_KEYCODE_FOCUS, "FOCUS")
            Me.f_PLUS = New AndroidGameKey(KeyEvent.f_KEYCODE_PLUS, "PLUS")
            Me.f_MENU = New AndroidGameKey(KeyEvent.f_KEYCODE_MENU, "MENU")
            Me.f_NOTIFICATION = New AndroidGameKey(KeyEvent.f_KEYCODE_NOTIFICATION, "NOTIFICATION")
            Me.f_SEARCH = New AndroidGameKey(KeyEvent.f_KEYCODE_SEARCH, "SEARCH")
        End Sub
    

        Public Overridable Overloads Sub init()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF("Start/End", Me, commonStrings_.f_INIT)
        End Sub
    

        Public Overridable Overloads Function isSubmission(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_ENTER) Then
            Return True
        ElseIf JR.same(input_, Me.f_DPAD_CENTER) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isDelete(ByVal input_ As Input) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isBackSpace(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_DEL) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isLeft(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_DPAD_LEFT) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isRight(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_DPAD_RIGHT) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isUp(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_DPAD_UP) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isDown(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_DPAD_DOWN) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isEnter(ByVal input_ As Input) As Boolean
        If JR.same(input_, Me.f_DPAD_CENTER) Then
            Return True
        ElseIf JR.same(input_, Me.f_ENTER) Then
            Return True
        ElseIf JR.same(input_, Me.f_CALL) Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

