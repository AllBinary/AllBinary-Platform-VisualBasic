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

    Public Class CollisionHelper
        Public f_sourceLayerInterface As AllBinaryLayer
    

        Public Sub New(ByVal sourceLayerInterface As AllBinaryLayer)
        Me.f_sourceLayerInterface = sourceLayerInterface
        End Sub
    

        Public Overridable Overloads Function isCollidable(ByVal layerInterface_ As CollidableCompositeLayer) As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function getOwnerLayerInterface() As AllBinaryLayer
        Return Me.f_sourceLayerInterface
        End Function
    

        Public Overridable Overloads Sub setOwnerLayerInterface(ByVal sourceLayerInterface As AllBinaryLayer)
        Me.f_sourceLayerInterface = sourceLayerInterface
        End Sub
    End Class

End Namespace

