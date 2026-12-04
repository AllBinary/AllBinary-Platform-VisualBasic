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

    Public Class PopupCommandFormInputProcessor
        Inherits CommandFormInputProcessor
    

        Public Sub New(ByVal gameKeyEventList As BasicArrayList, ByVal playerInputId As Integer, ByVal gameCanvas As MyCanvas, ByVal form As ScrollSelectionForm, ByVal popupMenuInputProcessor_ As PopupMenuInputProcessor)
            MyBase.New(gameKeyEventList, playerInputId, gameCanvas, form)
        
        End Sub
    

        Public Overloads Overrides Function processInput(ByVal key As Integer) As Integer
        Return MyBase.processInput(key)
        End Function
    

        Public Overloads Overrides Sub processMotionInput(ByVal motionGestureEvent_ As MotionGestureEvent)
        MyBase.processMotionInput(motionGestureEvent_)
        End Sub
    End Class

End Namespace

