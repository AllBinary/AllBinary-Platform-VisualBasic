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

    Public Class AbstractInputRobot
        Public f_logUtil As LogUtil
        Public f_helpSet As HelpSet

        Private Sub jfields_AbstractInputRobot()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal helpSet As HelpSet)
            Me.jfields_AbstractInputRobot()
        Me.setHelpSet(helpSet)
        End Sub
    

        Public Overridable Overloads Function getHelpSet() As HelpSet
        Return Me.f_helpSet
        End Function
    

        Public Overridable Overloads Sub mouseMove(ByVal point_ As Point)
        Me.mouseMove(point_.f_x, point_.f_y)
        Me.f_logUtil.putF("Moved Mouse To: x: " & JR.str(point_.f_x) & " y: " & JR.str(point_.f_y), Me, "moveMouse")
        End Sub
    

        Public Overridable Overloads Sub mouseMoveToTarget(ByVal rectangle_ As Rectangle, ByVal x As Object, ByVal y As Object)
        Dim point_ As Point = PointHelper.getCenterPoint(rectangle_)
        Me.mouseMove(point_.f_x + x, point_.f_y + y)
        Me.f_logUtil.putF("Moved Mouse To: x: " & JR.str(point_.f_x) & " y: " & JR.str(point_.f_y) & " in the middle of: " & JR.str(rectangle_), Me, "moveMouseToTarget")
        End Sub
    

        Public Overridable Overloads Sub mouseMoveToTarget(ByVal rectangle_ As Rectangle)
        Me.mouseMoveToTarget(rectangle_, 0, 0)
        End Sub
    

        Public Overridable Overloads Sub mouseMove(ByVal x As Object, ByVal y As Object)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overloads Sub setHelpSet(ByVal helpSet As HelpSet)
        Me.f_helpSet = helpSet
        End Sub
    End Class

End Namespace

