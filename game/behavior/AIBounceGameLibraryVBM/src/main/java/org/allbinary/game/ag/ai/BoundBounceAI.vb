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

    Public Class BoundBounceAI
        Inherits BasicAI
        Public f_currentRelativeAngle As Integer
        Public f_layerBounds As LayerBounds
        Public f_boundsVisitorInterface As BoundsVisitorInterface

        Private Sub jfields_BoundBounceAI()
            Me.f_currentRelativeAngle = 0
        End Sub
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput, ByVal layerBounds_ As LayerBounds, ByVal boundsVisitorInterface_ As BoundsVisitorInterface)
            MyBase.New(ownerLayerInterface, gameInput_)
            Me.jfields_BoundBounceAI()
        
        Me.f_layerBounds = layerBounds_
        Me.f_boundsVisitorInterface = boundsVisitorInterface_
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Dim rectange As Rectangle = Me.f_layerBounds.getRectangleP()
        graphics_.drawRect(rectange.getPoint().getX(), rectange.getPoint().getY(), rectange.getWidth(), rectange.getHeight())
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Me.f_layerBounds.visit(Me.f_boundsVisitorInterface)
        End Sub
    End Class

End Namespace

