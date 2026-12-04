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

    Public Class InputRobot
        Implements InputRobotInterface
        Public f_logUtil As LogUtil
        Public f_robot As Robot
        Public Const f_NAME As String = "Java Robot"

        Private Sub jfields_InputRobot()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal graphicsDevice As GraphicsDevice)
            Me.jfields_InputRobot()
        Me.f_robot = New Robot(graphicsDevice)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return InputRobot.f_NAME
        End Function
    

        Public Overridable Overloads Function getHelpSet() As HelpSet
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getMousePoint() As Point
        Dim point_ As Point = MouseInfo.getPointerInfo().getLocation()
        Return point_
        End Function
    

        Public Overridable Overloads Sub mouseMoveToTarget(ByVal rectangle_ As Rectangle, ByVal x As Object, ByVal y As Object)
        Dim point_ As Point = PointHelper.getCenterPoint(rectangle_)
        Me.f_robot.mouseMove(point_.f_x + x, point_.f_y + y)
        Dim message As String = JR.toString(New StringMaker().append("Moved Mouse To: x: ").appendint(point_.f_x).append(" y: ").appendint(point_.f_y).append(" in the middle of: ").append(StringUtil.getInstance().toString(rectangle_)))
        Me.f_logUtil.putF(message, Me, "moveMouseToTarget")
        End Sub
    

        Public Overridable Overloads Sub mouseMove(ByVal point_ As Point)
        Me.mouseMove(point_.f_x, point_.f_y)
        End Sub
    

        Public Overridable Overloads Sub mouseMove(ByVal x As Integer, ByVal y As Integer)
        Me.f_robot.mouseMove(x, y)
        Dim message As String = JR.toString(New StringMaker().append("Moved Mouse To: x: ").appendint(x).append(" y: ").appendint(y))
        Me.f_logUtil.putF(message, Me, "moveMouse")
        End Sub
    

        Public Overridable Overloads Sub mouseMoveToTarget(ByVal rectangle_ As Rectangle)
        Me.mouseMoveToTarget(rectangle_, 0, 0)
        End Sub
    

        Public Overridable Overloads Function createScreenCapture(ByVal screenRect As Rectangle) As BufferedImage
        Return Me.f_robot.createScreenCapture(screenRect)
        End Function
    

        Public Overridable Overloads Sub delay(ByVal ms As Object)
        Me.f_robot.delay(ms)
        End Sub
    

        Public Overridable Overloads Function getAutoDelay() As Object
        Return Me.f_robot.getAutoDelay()
        End Function
    

        Public Overridable Overloads Function getPixelColor(ByVal x As Object, ByVal y As Object) As Color
        Return Me.f_robot.getPixelColor(x, y)
        End Function
    

        Public Overridable Overloads Function isAutoWaitForIdle() As Boolean
        Return Me.f_robot.isAutoWaitForIdle()
        End Function
    

        Public Overridable Overloads Sub keyPress(ByVal keycode As Object)
        Me.f_robot.keyPress(keycode)
        End Sub
    

        Public Overridable Overloads Sub keyRelease(ByVal keycode As Object)
        Me.f_robot.keyRelease(keycode)
        End Sub
    

        Public Overridable Overloads Sub mouseMove(ByVal x As Object, ByVal y As Object)
        Me.f_robot.mouseMove(x, y)
        End Sub
    

        Public Overridable Overloads Sub mousePress(ByVal buttons As Object)
        Me.f_robot.mousePress(buttons)
        End Sub
    

        Public Overridable Overloads Sub mouseRelease(ByVal buttons As Object)
        Me.f_robot.mouseRelease(buttons)
        End Sub
    

        Public Overridable Overloads Sub mouseWheel(ByVal wheelAmt As Object)
        Me.f_robot.mouseWheel(wheelAmt)
        End Sub
    

        Public Overridable Overloads Sub setAutoDelay(ByVal ms As Object)
        Me.f_robot.setAutoDelay(ms)
        End Sub
    

        Public Overridable Overloads Sub setAutoWaitForIdle(ByVal isOn As Boolean)
        Me.f_robot.setAutoWaitForIdle(isOn)
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(Me.f_robot)
        End Function
    

        Public Overridable Overloads Sub waitForIdle()
        Me.f_robot.waitForIdle()
        End Sub
    

        Public Overridable Overloads Sub [on]()
        End Sub
    

        Public Overridable Overloads Sub off()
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

