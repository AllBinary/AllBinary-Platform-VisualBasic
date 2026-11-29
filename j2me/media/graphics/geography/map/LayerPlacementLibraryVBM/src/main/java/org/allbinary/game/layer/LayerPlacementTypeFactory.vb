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

    Public Class LayerPlacementTypeFactory
        Public f_MAP As LayerPlacementType
        Public f_LEFT As LayerPlacementType
        Public f_DOWN As LayerPlacementType
        Public f_UP As LayerPlacementType
        Public f_RIGHT As LayerPlacementType
        Public Shared f_instance As LayerPlacementTypeFactory

        Shared Sub New()
            LayerPlacementTypeFactory.f_instance = New LayerPlacementTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_LayerPlacementTypeFactory()
        End Sub

        Private Sub jfields_LayerPlacementTypeFactory()
            Me.f_MAP = New LayerPlacementType(JInteger.f_MAX_VALUE)
            Me.f_LEFT = New LayerPlacementType(DirectionFactory.getInstance().f_LEFT.getValue())
            Me.f_DOWN = New LayerPlacementType(DirectionFactory.getInstance().f_DOWN.getValue())
            Me.f_UP = New LayerPlacementType(DirectionFactory.getInstance().f_UP.getValue())
            Me.f_RIGHT = New LayerPlacementType(DirectionFactory.getInstance().f_RIGHT.getValue())
        End Sub
    

        Public Shared Overloads Function getInstance() As LayerPlacementTypeFactory
        Return LayerPlacementTypeFactory.f_instance
        End Function
    End Class

End Namespace

