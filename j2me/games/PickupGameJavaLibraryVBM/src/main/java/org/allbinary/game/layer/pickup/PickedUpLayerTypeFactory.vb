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

    Public Class PickedUpLayerTypeFactory
        Public f_NONE As PickedUpLayerType
        Public f_BEAM As PickedUpLayerType
        Public f_MINE As PickedUpLayerType
        Public f_PROJECTILE As PickedUpLayerType
        Public f_ENHANCEMENT As PickedUpLayerType
        Public f_MORPH As PickedUpLayerType
        Public f_PART As PickedUpLayerType
        Public f_HEAL As PickedUpLayerType
        Public f_LIFE As PickedUpLayerType
        Public f_POINTS As PickedUpLayerType
        Public Shared f_instance As PickedUpLayerTypeFactory

        Shared Sub New()
            PickedUpLayerTypeFactory.f_instance = New PickedUpLayerTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_PickedUpLayerTypeFactory()
        End Sub

        Private Sub jfields_PickedUpLayerTypeFactory()
            Me.f_NONE = New PickedUpLayerType(StringUtil.getInstance().f_NULL_STRING)
            Me.f_BEAM = New PickedUpLayerType("BEAM")
            Me.f_MINE = New PickedUpLayerType("MINE")
            Me.f_PROJECTILE = New PickedUpLayerType("PROJECTILE")
            Me.f_ENHANCEMENT = New PickedUpLayerType("Enhancement")
            Me.f_MORPH = New PickedUpLayerType("Morph")
            Me.f_PART = New PickedUpLayerType("Part")
            Me.f_HEAL = New PickedUpLayerType("Heal")
            Me.f_LIFE = New PickedUpLayerType("Life")
            Me.f_POINTS = New PickedUpLayerType("Points")
        End Sub
    

        Public Shared Overloads Function getInstance() As PickedUpLayerTypeFactory
        Return PickedUpLayerTypeFactory.f_instance
        End Function
    End Class

End Namespace

