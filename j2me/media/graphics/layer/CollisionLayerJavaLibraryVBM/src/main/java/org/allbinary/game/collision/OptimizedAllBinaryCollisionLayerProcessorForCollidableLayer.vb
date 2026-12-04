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

    Public Class OptimizedAllBinaryCollisionLayerProcessorForCollidableLayer
        Inherits LayerProcessor
    

        Public Sub New()
            MyBase.New(New OptimizedAllBinaryCollisionLayerManager())
        
        End Sub
    

        Public Overloads Overrides Sub processAt(ByVal allBinaryLayerManager_ As AllBinaryLayerManager, ByVal layerInterface_ As AllBinaryLayer, ByVal startIndex As Integer)
        Dim collidableInterfaceCompositeInterface_ As CollidableCompositeLayer = CType(layerInterface_, CollidableCompositeLayer)
        Dim collidableBase As CollidableBaseBehavior = collidableInterfaceCompositeInterface_.getCollidableInferface()
        If collidableBase.isCollidable(collidableInterfaceCompositeInterface_) Then
            Dim layerManager_ As LayerManager = Me.getLayerManager()
            Dim size As Integer = layerManager_.getSize()
            Dim collidableInterfaceCompositeInterface2 As CollidableCompositeLayer = Nothing
            Dim collidableBase2 As CollidableBaseBehavior = Nothing
            If True Then
            Dim index As Integer = startIndex + 1
            Do While index < size
                collidableInterfaceCompositeInterface2 = CType(layerManager_.getLayerAt(index), CollidableCompositeLayer)
                collidableBase2 = collidableInterfaceCompositeInterface2.getCollidableInferface()
                If collidableBase2.isCollidable(collidableInterfaceCompositeInterface_) AndAlso collidableBase.isCollision(collidableInterfaceCompositeInterface_, collidableInterfaceCompositeInterface2) Then
                    collidableBase.collide(collidableInterfaceCompositeInterface_, collidableInterfaceCompositeInterface2)
                    collidableBase2.collide(collidableInterfaceCompositeInterface2, collidableInterfaceCompositeInterface_)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    

        Public Overloads Overrides Function isProcessorLayer(ByVal layerInterface_ As AllBinaryLayer) As Boolean
        If layerInterface_.implmentsCollidableInterface() Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

