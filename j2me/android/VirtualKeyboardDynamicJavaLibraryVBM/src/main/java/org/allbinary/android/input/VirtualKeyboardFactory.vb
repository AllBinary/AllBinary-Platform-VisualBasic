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

    Public Class VirtualKeyboardFactory
        Public Shared f_virtualKeyboard As VirtualKeyboard

        Shared Sub New()
            VirtualKeyboardFactory.f_virtualKeyboard = VirtualKeyboard.f_NULL_VIRTUAL_KEYBOARD
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init(ByVal activity As Activity)
        Dim SDK_VERSION As Integer = AndroidInfoFactory.getInstance().getVersion()
        If SDK_VERSION <= 2 Then
            VirtualKeyboardFactory.f_virtualKeyboard = New VirtualKeyboardAPI1(activity)
        Else
            VirtualKeyboardFactory.f_virtualKeyboard = New VirtualKeyboardAPI3(activity)
        End If
        End Sub
    

        Public Shared Overloads Function getInstance() As VirtualKeyboard
        Return VirtualKeyboardFactory.f_virtualKeyboard
        End Function
    End Class

End Namespace

