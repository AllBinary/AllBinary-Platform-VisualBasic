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

    Public Class RelativeLayerRelationship
        Inherits RelativeRelationship
        Public f_layer As AllBinaryLayer

        Private Sub jfields_RelativeLayerRelationship()
            Me.f_layer = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
        End Sub
    

        Public Sub New(ByVal layer_ As AllBinaryLayer, ByVal point As GPoint, ByVal typesAllowedList As BasicArrayList)
            MyBase.New(point, typesAllowedList)
            Me.jfields_RelativeLayerRelationship()
        
        Me.f_layer = layer_
        End Sub
    

        Public Overloads Overrides Function getX() As Integer
        Return Me.f_layer.getXP() + MyBase.getX()
        End Function
    

        Public Overloads Overrides Function getY() As Integer
        Return Me.f_layer.getYP() + MyBase.getY()
        End Function
    

        Public Overloads Overrides Function getZ() As Integer
        Return Me.f_layer.getZP() + MyBase.getZ()
        End Function
    End Class

End Namespace

