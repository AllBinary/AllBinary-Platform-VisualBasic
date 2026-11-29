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

    Public Class KeyUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function isNormallyDisplayed(ByVal keyCode As Integer) As Boolean
        Dim jsw1 As Integer = keyCode
        Dim jfall1 As Boolean = False
        If jfall1 OrElse jsw1 = KeyEvent.f_VK_SPACE OrElse jsw1 = KeyEvent.f_VK_COMMA OrElse jsw1 = KeyEvent.f_VK_MINUS OrElse jsw1 = KeyEvent.f_VK_PERIOD OrElse jsw1 = KeyEvent.f_VK_SLASH OrElse jsw1 = KeyEvent.f_VK_0 OrElse jsw1 = KeyEvent.f_VK_1 OrElse jsw1 = KeyEvent.f_VK_2 OrElse jsw1 = KeyEvent.f_VK_3 OrElse jsw1 = KeyEvent.f_VK_4 OrElse jsw1 = KeyEvent.f_VK_5 OrElse jsw1 = KeyEvent.f_VK_6 OrElse jsw1 = KeyEvent.f_VK_7 OrElse jsw1 = KeyEvent.f_VK_8 OrElse jsw1 = KeyEvent.f_VK_9 OrElse jsw1 = KeyEvent.f_VK_SEMICOLON OrElse jsw1 = KeyEvent.f_VK_EQUALS OrElse jsw1 = KeyEvent.f_VK_A OrElse jsw1 = KeyEvent.f_VK_B OrElse jsw1 = KeyEvent.f_VK_C OrElse jsw1 = KeyEvent.f_VK_D OrElse jsw1 = KeyEvent.f_VK_E OrElse jsw1 = KeyEvent.f_VK_F OrElse jsw1 = KeyEvent.f_VK_G OrElse jsw1 = KeyEvent.f_VK_H OrElse jsw1 = KeyEvent.f_VK_I OrElse jsw1 = KeyEvent.f_VK_J OrElse jsw1 = KeyEvent.f_VK_K OrElse jsw1 = KeyEvent.f_VK_L OrElse jsw1 = KeyEvent.f_VK_M OrElse jsw1 = KeyEvent.f_VK_N OrElse jsw1 = KeyEvent.f_VK_O OrElse jsw1 = KeyEvent.f_VK_P OrElse jsw1 = KeyEvent.f_VK_Q OrElse jsw1 = KeyEvent.f_VK_R OrElse jsw1 = KeyEvent.f_VK_S OrElse jsw1 = KeyEvent.f_VK_T OrElse jsw1 = KeyEvent.f_VK_U OrElse jsw1 = KeyEvent.f_VK_V OrElse jsw1 = KeyEvent.f_VK_W OrElse jsw1 = KeyEvent.f_VK_X OrElse jsw1 = KeyEvent.f_VK_Y OrElse jsw1 = KeyEvent.f_VK_Z OrElse jsw1 = KeyEvent.f_VK_OPEN_BRACKET OrElse jsw1 = KeyEvent.f_VK_BACK_SLASH OrElse jsw1 = KeyEvent.f_VK_CLOSE_BRACKET OrElse jsw1 = KeyEvent.f_VK_NUMPAD0 OrElse jsw1 = KeyEvent.f_VK_NUMPAD1 OrElse jsw1 = KeyEvent.f_VK_NUMPAD2 OrElse jsw1 = KeyEvent.f_VK_NUMPAD3 OrElse jsw1 = KeyEvent.f_VK_NUMPAD4 OrElse jsw1 = KeyEvent.f_VK_NUMPAD5 OrElse jsw1 = KeyEvent.f_VK_NUMPAD6 OrElse jsw1 = KeyEvent.f_VK_NUMPAD7 OrElse jsw1 = KeyEvent.f_VK_NUMPAD8 OrElse jsw1 = KeyEvent.f_VK_NUMPAD9 OrElse jsw1 = KeyEvent.f_VK_MULTIPLY OrElse jsw1 = KeyEvent.f_VK_ADD OrElse jsw1 = KeyEvent.f_VK_SEPARATER OrElse jsw1 = KeyEvent.f_VK_SUBTRACT OrElse jsw1 = KeyEvent.f_VK_DECIMAL OrElse jsw1 = KeyEvent.f_VK_DIVIDE Then
                Return True
            jfall1 = True
        End If
        If jfall1 OrElse Not (False OrElse jsw1 = KeyEvent.f_VK_SPACE OrElse jsw1 = KeyEvent.f_VK_COMMA OrElse jsw1 = KeyEvent.f_VK_MINUS OrElse jsw1 = KeyEvent.f_VK_PERIOD OrElse jsw1 = KeyEvent.f_VK_SLASH OrElse jsw1 = KeyEvent.f_VK_0 OrElse jsw1 = KeyEvent.f_VK_1 OrElse jsw1 = KeyEvent.f_VK_2 OrElse jsw1 = KeyEvent.f_VK_3 OrElse jsw1 = KeyEvent.f_VK_4 OrElse jsw1 = KeyEvent.f_VK_5 OrElse jsw1 = KeyEvent.f_VK_6 OrElse jsw1 = KeyEvent.f_VK_7 OrElse jsw1 = KeyEvent.f_VK_8 OrElse jsw1 = KeyEvent.f_VK_9 OrElse jsw1 = KeyEvent.f_VK_SEMICOLON OrElse jsw1 = KeyEvent.f_VK_EQUALS OrElse jsw1 = KeyEvent.f_VK_A OrElse jsw1 = KeyEvent.f_VK_B OrElse jsw1 = KeyEvent.f_VK_C OrElse jsw1 = KeyEvent.f_VK_D OrElse jsw1 = KeyEvent.f_VK_E OrElse jsw1 = KeyEvent.f_VK_F OrElse jsw1 = KeyEvent.f_VK_G OrElse jsw1 = KeyEvent.f_VK_H OrElse jsw1 = KeyEvent.f_VK_I OrElse jsw1 = KeyEvent.f_VK_J OrElse jsw1 = KeyEvent.f_VK_K OrElse jsw1 = KeyEvent.f_VK_L OrElse jsw1 = KeyEvent.f_VK_M OrElse jsw1 = KeyEvent.f_VK_N OrElse jsw1 = KeyEvent.f_VK_O OrElse jsw1 = KeyEvent.f_VK_P OrElse jsw1 = KeyEvent.f_VK_Q OrElse jsw1 = KeyEvent.f_VK_R OrElse jsw1 = KeyEvent.f_VK_S OrElse jsw1 = KeyEvent.f_VK_T OrElse jsw1 = KeyEvent.f_VK_U OrElse jsw1 = KeyEvent.f_VK_V OrElse jsw1 = KeyEvent.f_VK_W OrElse jsw1 = KeyEvent.f_VK_X OrElse jsw1 = KeyEvent.f_VK_Y OrElse jsw1 = KeyEvent.f_VK_Z OrElse jsw1 = KeyEvent.f_VK_OPEN_BRACKET OrElse jsw1 = KeyEvent.f_VK_BACK_SLASH OrElse jsw1 = KeyEvent.f_VK_CLOSE_BRACKET OrElse jsw1 = KeyEvent.f_VK_NUMPAD0 OrElse jsw1 = KeyEvent.f_VK_NUMPAD1 OrElse jsw1 = KeyEvent.f_VK_NUMPAD2 OrElse jsw1 = KeyEvent.f_VK_NUMPAD3 OrElse jsw1 = KeyEvent.f_VK_NUMPAD4 OrElse jsw1 = KeyEvent.f_VK_NUMPAD5 OrElse jsw1 = KeyEvent.f_VK_NUMPAD6 OrElse jsw1 = KeyEvent.f_VK_NUMPAD7 OrElse jsw1 = KeyEvent.f_VK_NUMPAD8 OrElse jsw1 = KeyEvent.f_VK_NUMPAD9 OrElse jsw1 = KeyEvent.f_VK_MULTIPLY OrElse jsw1 = KeyEvent.f_VK_ADD OrElse jsw1 = KeyEvent.f_VK_SEPARATER OrElse jsw1 = KeyEvent.f_VK_SUBTRACT OrElse jsw1 = KeyEvent.f_VK_DECIMAL OrElse jsw1 = KeyEvent.f_VK_DIVIDE) Then
                Return False
            jfall1 = True
        End If
        jbreak1:
        End Function
    End Class

End Namespace

