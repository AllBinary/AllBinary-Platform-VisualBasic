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

    Public Class AllBinaryCollisionManager
        Public Shared f_allBinaryCollisionManager As AllBinaryCollisionManager

        Shared Sub New()
            AllBinaryCollisionManager.f_allBinaryCollisionManager = New AllBinaryCollisionManager()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AllBinaryCollisionManager
        Return AllBinaryCollisionManager.f_allBinaryCollisionManager
        End Function
    

        Public Overridable Overloads Sub process(ByVal layerManager As LayerManager, ByVal collidableInterfaceCompositeInterface As CollidableInterfaceCompositeInterface, ByVal startIndex As Integer)
        Dim size As Integer = layerManager.getSize()
        If True Then
        Dim index As Integer = startIndex + 1
        Do While index < size
            Dim collidableInterfaceCompositeInterface2 As CollidableInterfaceCompositeInterface = CType(layerManager.getLayerAt(index), CollidableInterfaceCompositeInterface)
            Me.collide(layerManager, collidableInterfaceCompositeInterface, collidableInterfaceCompositeInterface2)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Sub collide(ByVal layerManager As LayerManager, ByVal collidableInterfaceCompositeInterface As CollidableInterfaceCompositeInterface, ByVal collidableInterfaceCompositeInterface2 As CollidableInterfaceCompositeInterface)
        Dim collidableBase2 As CollidableBaseBehavior = collidableInterfaceCompositeInterface2.getCollidableInferface()
        Dim collidableBase As CollidableBaseBehavior = collidableInterfaceCompositeInterface.getCollidableInferface()
        If collidableBase2.isCollidable(CType(collidableInterfaceCompositeInterface, CollidableCompositeLayer)) Then
            If collidableBase.isCollisionInterface(CType(collidableInterfaceCompositeInterface, CollidableCompositeLayer), collidableInterfaceCompositeInterface2) Then
                collidableBase.collideInterface(CType(collidableInterfaceCompositeInterface, CollidableCompositeLayer), collidableInterfaceCompositeInterface2)
                collidableBase2.collideInterface(CType(collidableInterfaceCompositeInterface, CollidableCompositeLayer), collidableInterfaceCompositeInterface)
            End If
        End If
        End Sub
    End Class

End Namespace

