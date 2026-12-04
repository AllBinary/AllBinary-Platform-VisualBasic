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

    Public Class InputProcessor
        Public f_gameInputStrings As GameInputStrings

        Public Sub New()
            Me.jfields_InputProcessor()
        End Sub

        Private Sub jfields_InputProcessor()
            Me.f_gameInputStrings = GameInputStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Sub keyPressedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        End Sub
    

        Public Overridable Overloads Sub keyReleasedByDevice(ByVal canvas_ As Canvas, ByVal keyCode As Integer, ByVal deviceId As Integer)
        End Sub
    End Class

End Namespace

