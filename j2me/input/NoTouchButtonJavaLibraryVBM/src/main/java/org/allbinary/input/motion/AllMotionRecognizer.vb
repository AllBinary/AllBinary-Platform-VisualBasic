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

    Public Class AllMotionRecognizer
        Public f_id As Integer
        Public Shared f_index As Integer

        Shared Sub New()
            AllMotionRecognizer.f_index = 0
        End Sub
    

        Public Sub New()
        Me.f_id = JR.postInc(AllMotionRecognizer.f_index)
        End Sub
    

        Public Overridable Overloads Sub processStartMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        End Sub
    

        Public Overridable Overloads Sub processEndMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        End Sub
    

        Public Overridable Overloads Sub processDraggedMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        End Sub
    

        Public Overridable Overloads Sub processMovedMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        End Sub
    

        Public Overridable Overloads Sub processScrolledMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        End Sub
    

        Public Overridable Overloads Function getId() As Integer
        Return Me.f_id
        End Function
    End Class

End Namespace

