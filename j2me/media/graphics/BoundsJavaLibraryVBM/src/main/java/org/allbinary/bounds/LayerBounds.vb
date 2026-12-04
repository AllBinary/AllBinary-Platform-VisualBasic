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

    Public Class LayerBounds
        Implements BoundsChangeEventListener
        Public f_logUtil As LogUtil
        Public f_rectangle As Rectangle

        Private Sub jfields_LayerBounds()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal rectangle_ As Rectangle)
            Me.jfields_LayerBounds()
        Me.f_rectangle = rectangle_
        End Sub
    

        Public Overridable Overloads Function getRectangleP() As Rectangle
        Return Me.f_rectangle
        End Function
    

        Public Overridable Overloads Sub visit(ByVal boundsVisitorInterface_ As BoundsVisitorInterface)
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onBoundsChangeEvent(ByVal boundsChangeEvent_ As BoundsChangeEvent)
        Me.f_rectangle = boundsChangeEvent_.getRectangle()
        End Sub

        Private Sub jimpl_BoundsChangeEventListener_onBoundsChangeEvent_1(ByVal jp0 As BoundsChangeEvent) Implements BoundsChangeEventListener.onBoundsChangeEvent
            Me.onBoundsChangeEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

