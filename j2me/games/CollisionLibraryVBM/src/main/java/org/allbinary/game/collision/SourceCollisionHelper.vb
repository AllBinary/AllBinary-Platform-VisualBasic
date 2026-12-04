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

    Public Class SourceCollisionHelper
        Inherits CollisionHelper
    

        Public Sub New(ByVal layerInterface_ As AllBinaryLayer)
            MyBase.New(layerInterface_)
        
        End Sub
    

        Public Overloads Overrides Function isCollidable(ByVal layerInterface_ As CollidableCompositeLayer) As Boolean
        If Not JR.same(Me.f_sourceLayerInterface, layerInterface_) Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

