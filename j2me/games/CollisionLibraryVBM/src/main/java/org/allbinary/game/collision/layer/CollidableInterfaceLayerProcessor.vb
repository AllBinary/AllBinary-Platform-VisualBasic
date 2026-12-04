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

    Public Class CollidableInterfaceLayerProcessor
        Inherits LayerProcessor
    

        Public Sub New()
            MyBase.New(New CollidableInterfaceLayerManager())
        
        End Sub
    

        Public Overloads Overrides Sub processAt(ByVal allBinaryLayerManager_ As AllBinaryLayerManager, ByVal layerInterface_ As AllBinaryLayer, ByVal index As Integer)
        Dim collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface = CType(layerInterface_, CollidableInterfaceCompositeInterface)
        If collidableInterfaceCompositeInterface_.getCollidableInferface().isCollidable(CType(collidableInterfaceCompositeInterface_, CollidableCompositeLayer)) Then
            AllBinaryCollisionManager.getInstance().process(Me.getLayerManager(), collidableInterfaceCompositeInterface_, index)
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

