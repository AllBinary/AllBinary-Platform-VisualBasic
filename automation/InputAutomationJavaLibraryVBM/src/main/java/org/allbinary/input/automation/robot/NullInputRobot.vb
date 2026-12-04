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

    Public Class NullInputRobot
        Inherits AbstractInputRobot
        Implements InputRobotInterface
        Public f_logUtil As LogUtil
        Public Const f_LIBRARY_NAME As String = "null"
        Public Const f_NAME As String = "NULL"

        Private Sub jfields_NullInputRobot()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New(Nothing)
            Me.jfields_NullInputRobot()
        
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return NullInputRobot.f_NAME
        End Function
    

        Public Overloads Overrides Function getHelpSet() As HelpSet
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getMousePoint() As Point
        Return PointFactory.getInstance(0, 0)
        End Function
    

        Public Overridable Overloads Sub keyPress(ByVal keycode As Object)
        Me.f_logUtil.putF("KeyCode: " & JR.str(keycode), Me, "keyPress")
        End Sub
    

        Public Overridable Overloads Sub keyRelease(ByVal keycode As Object)
        Me.f_logUtil.putF("KeyCode: " & JR.str(keycode), Me, "keyRelease")
        End Sub
    

        Public Overloads Overrides Sub mouseMove(ByVal x As Object, ByVal y As Object)
        Me.f_logUtil.putF("X: " & JR.str(x) & " Y: " & JR.str(y), Me, "mouseMove")
        End Sub
    

        Public Overridable Overloads Sub mousePress(ByVal buttons As Object)
        Me.f_logUtil.putF("Buttons: " & JR.str(buttons), Me, "mousePress")
        End Sub
    

        Public Overridable Overloads Sub mouseRelease(ByVal buttons As Object)
        Me.f_logUtil.putF("Buttons: " & JR.str(buttons), Me, "mouseRelease")
        End Sub
    

        Public Overridable Overloads Function createScreenCapture(ByVal screenRect As Rectangle) As BufferedImage
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub delay(ByVal ms As Object)
        End Sub
    

        Public Overridable Overloads Function getAutoDelay() As Object
        Return -1
        End Function
    

        Public Overridable Overloads Function getPixelColor(ByVal x As Object, ByVal y As Object) As Color
        Return Nothing
        End Function
    

        Public Overridable Overloads Function isAutoWaitForIdle() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub mouseWheel(ByVal wheelAmt As Object)
        End Sub
    

        Public Overridable Overloads Sub setAutoDelay(ByVal ms As Object)
        End Sub
    

        Public Overridable Overloads Sub setAutoWaitForIdle(ByVal isOn As Boolean)
        End Sub
    

        Public Overrides Function ToString() As String
        Return "DirectXWindowsInputRobot"
        End Function
    

        Public Overridable Overloads Sub waitForIdle()
        End Sub
    

        Public Overloads Overrides Sub mouseMove(ByVal point_ As Point)
        MyBase.mouseMove(point_)
        End Sub
    

        Public Overloads Overrides Sub mouseMoveToTarget(ByVal rectangle_ As Rectangle)
        MyBase.mouseMoveToTarget(rectangle_)
        End Sub
    

        Public Overloads Overrides Sub mouseMoveToTarget(ByVal rectangle_ As Rectangle, ByVal x As Object, ByVal y As Object)
        MyBase.mouseMoveToTarget(rectangle_, x, y)
        End Sub

        Private Function jimpl_InputRobotInterface_getName_1() As String Implements InputRobotInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_InputRobotInterface_getHelpSet_2() As HelpSet Implements InputRobotInterface.getHelpSet
            Return Me.getHelpSet()
        End Function

        Private Function jimpl_InputRobotInterface_createScreenCapture_3(ByVal jp0 As Rectangle) As BufferedImage Implements InputRobotInterface.createScreenCapture
            Return Me.createScreenCapture(jp0)
        End Function

        Private Sub jimpl_InputRobotInterface_delay_4(ByVal jp0 As Object) Implements InputRobotInterface.delay
            Me.delay(jp0)
        End Sub

        Private Function jimpl_InputRobotInterface_getAutoDelay_5() As Object Implements InputRobotInterface.getAutoDelay
            Return Me.getAutoDelay()
        End Function

        Private Function jimpl_InputRobotInterface_getPixelColor_6(ByVal jp0 As Object, ByVal jp1 As Object) As Color Implements InputRobotInterface.getPixelColor
            Return Me.getPixelColor(jp0, jp1)
        End Function

        Private Function jimpl_InputRobotInterface_isAutoWaitForIdle_7() As Boolean Implements InputRobotInterface.isAutoWaitForIdle
            Return Me.isAutoWaitForIdle()
        End Function

        Private Sub jimpl_InputRobotInterface_keyPress_8(ByVal jp0 As Object) Implements InputRobotInterface.keyPress
            Me.keyPress(jp0)
        End Sub

        Private Sub jimpl_InputRobotInterface_keyRelease_9(ByVal jp0 As Object) Implements InputRobotInterface.keyRelease
            Me.keyRelease(jp0)
        End Sub

        Private Function jimpl_InputRobotInterface_getMousePoint_10() As Point Implements InputRobotInterface.getMousePoint
            Return Me.getMousePoint()
        End Function

        Private Sub jimpl_InputRobotInterface_mouseMove_11(ByVal jp0 As Object, ByVal jp1 As Object) Implements InputRobotInterface.mouseMove
            Me.mouseMove(jp0, jp1)
        End Sub

        Private Sub jimpl_InputRobotInterface_mousePress_12(ByVal jp0 As Object) Implements InputRobotInterface.mousePress
            Me.mousePress(jp0)
        End Sub

        Private Sub jimpl_InputRobotInterface_mouseRelease_13(ByVal jp0 As Object) Implements InputRobotInterface.mouseRelease
            Me.mouseRelease(jp0)
        End Sub

        Private Sub jimpl_InputRobotInterface_mouseWheel_14(ByVal jp0 As Object) Implements InputRobotInterface.mouseWheel
            Me.mouseWheel(jp0)
        End Sub

        Private Sub jimpl_InputRobotInterface_setAutoDelay_15(ByVal jp0 As Object) Implements InputRobotInterface.setAutoDelay
            Me.setAutoDelay(jp0)
        End Sub

        Private Sub jimpl_InputRobotInterface_setAutoWaitForIdle_16(ByVal jp0 As Boolean) Implements InputRobotInterface.setAutoWaitForIdle
            Me.setAutoWaitForIdle(jp0)
        End Sub

        Private Sub jimpl_InputRobotInterface_waitForIdle_17() Implements InputRobotInterface.waitForIdle
            Me.waitForIdle()
        End Sub

        Private Sub jimpl_InputRobotInterface_mouseMove_18(ByVal jp0 As Point) Implements InputRobotInterface.mouseMove
            Me.mouseMove(jp0)
        End Sub

        Private Sub jimpl_InputRobotInterface_mouseMoveToTarget_19(ByVal jp0 As Rectangle) Implements InputRobotInterface.mouseMoveToTarget
            Me.mouseMoveToTarget(jp0)
        End Sub

        Private Sub jimpl_InputRobotInterface_mouseMoveToTarget_20(ByVal jp0 As Rectangle, ByVal jp1 As Object, ByVal jp2 As Object) Implements InputRobotInterface.mouseMoveToTarget
            Me.mouseMoveToTarget(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

