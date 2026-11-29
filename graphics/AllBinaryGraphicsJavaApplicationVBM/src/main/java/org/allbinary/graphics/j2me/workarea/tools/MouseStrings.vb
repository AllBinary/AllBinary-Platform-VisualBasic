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

    Public Class MouseStrings
        Public f_MOUSE_PRESSED As String
        Public f_MOUSE_RELEASED As String
        Public f_MOUSE_CLICKED As String
        Public f_MOUSE_DRAGGED As String
        Public f_MOUSE_MOVED As String
        Public f_MOUSE_PRESSED_LABEL As String
        Public f_MOUSE_RELEASED_LABEL As String
        Public f_MOUSE_CLICKED_LABEL As String
        Public f_MOUSE_DRAGGED_LABEL As String
        Public f_MOUSE_MOVED_LABEL As String
        Public Shared f_instance As MouseStrings

        Shared Sub New()
            MouseStrings.f_instance = New MouseStrings()
        End Sub

        Public Sub New()
            Me.jfields_MouseStrings()
        End Sub

        Private Sub jfields_MouseStrings()
            Me.f_MOUSE_PRESSED = "mousePressed"
            Me.f_MOUSE_RELEASED = "mouseReleased"
            Me.f_MOUSE_CLICKED = "mouseClicked"
            Me.f_MOUSE_DRAGGED = "mouseDragged"
            Me.f_MOUSE_MOVED = "mouseMoved"
            Me.f_MOUSE_PRESSED_LABEL = "MousePressed" & JR.str(CommonSeps.getInstance().f_COLON_SEP)
            Me.f_MOUSE_RELEASED_LABEL = "MouseReleased" & JR.str(CommonSeps.getInstance().f_COLON_SEP)
            Me.f_MOUSE_CLICKED_LABEL = "MouseClicked" & JR.str(CommonSeps.getInstance().f_COLON_SEP)
            Me.f_MOUSE_DRAGGED_LABEL = "MouseDragged" & JR.str(CommonSeps.getInstance().f_COLON_SEP)
            Me.f_MOUSE_MOVED_LABEL = "MouseMoved" & JR.str(CommonSeps.getInstance().f_COLON_SEP)
        End Sub
    

        Public Shared Overloads Function getInstance() As MouseStrings
        Return MouseStrings.f_instance
        End Function
    End Class

End Namespace

