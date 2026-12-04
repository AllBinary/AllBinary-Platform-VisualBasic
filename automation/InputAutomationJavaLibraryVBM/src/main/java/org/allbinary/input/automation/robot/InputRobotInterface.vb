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

    Public Interface InputRobotInterface
        Overloads Function getName() As String
        Overloads Function getHelpSet() As HelpSet
        Overloads Function createScreenCapture(ByVal screenRect As Rectangle) As BufferedImage
        Overloads Sub delay(ByVal ms As Object)
        Overloads Function getAutoDelay() As Object
        Overloads Function getPixelColor(ByVal x As Object, ByVal y As Object) As Color
        Overloads Function isAutoWaitForIdle() As Boolean
        Overloads Sub keyPress(ByVal keycode As Object)
        Overloads Sub keyRelease(ByVal keycode As Object)
        Overloads Function getMousePoint() As Point
        Overloads Sub mouseMove(ByVal x As Object, ByVal y As Object)
        Overloads Sub mousePress(ByVal buttons As Object)
        Overloads Sub mouseRelease(ByVal buttons As Object)
        Overloads Sub mouseWheel(ByVal wheelAmt As Object)
        Overloads Sub setAutoDelay(ByVal ms As Object)
        Overloads Sub setAutoWaitForIdle(ByVal isOn As Boolean)
        Overloads Sub waitForIdle()
        Overloads Sub mouseMove(ByVal point_ As Point)
        Overloads Sub mouseMoveToTarget(ByVal rectangle_ As Rectangle)
        Overloads Sub mouseMoveToTarget(ByVal rectangle_ As Rectangle, ByVal x As Object, ByVal y As Object)
    End Interface

End Namespace

