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

    Public Class VirtualKeyboard
        Public Shared f_NULL_VIRTUAL_KEYBOARD As VirtualKeyboard

        Shared Sub New()
            VirtualKeyboard.f_NULL_VIRTUAL_KEYBOARD = New VirtualKeyboard()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onVirtualKeyboardEvent(ByVal virtualKeyboardEvent_ As VirtualKeyboardEvent)
        End Sub
    

        Public Overridable Overloads Sub forceHide()
        End Sub
    

        Public Overridable Overloads Sub hide()
        End Sub
    End Class

End Namespace

