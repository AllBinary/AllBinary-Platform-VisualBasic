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

    Public Class TopUBoundBounceAIFactory
        Implements ArtificialIntelligenceInterfaceFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput) As ArtificialIntelligenceInterface
        Dim velocityInterfaceCompositeInterface_ As VelocityInterfaceCompositeInterface = CType(ownerLayerInterface, VelocityInterfaceCompositeInterface)
        Dim velocityInterface_ As VelocityInterface = CType(velocityInterfaceCompositeInterface_.getVelocityProperties(), VelocityInterface)
        Dim maxDistancePerTick As Integer = (velocityInterface_.getMaxForwardVelocity() >> velocityInterface_.getVelocityXBasicDecimalP().getScaledFactor())
        Dim halfWidth As Integer = ((ownerLayerInterface.getWidth() * 2) + maxDistancePerTick) + 1
        Dim halfHeight As Integer = ((ownerLayerInterface.getHeight() * 2) + maxDistancePerTick) + 1
        Dim point_ As GPoint = PointFactory.getInstance().createXY(halfWidth, halfHeight + 60)
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim rectangle_ As Rectangle = New Rectangle(point_, ((displayInfo.getLastWidth() - halfWidth) - point_.getX()), ((displayInfo.getLastHeight() - halfHeight) - point_.getY()))
        Return New BoundBounceAI(ownerLayerInterface, gameInput_, New TopULayerBounds(rectangle_), New ReverseVelocityBoundsVisitor(ownerLayerInterface))
        End Function

        Private Function jimpl_ArtificialIntelligenceInterfaceFactoryInterface_getInstance_1(ByVal jp0 As ABHashtable, ByVal jp1 As AllBinaryLayer, ByVal jp2 As GameInput) As ArtificialIntelligenceInterface Implements ArtificialIntelligenceInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

