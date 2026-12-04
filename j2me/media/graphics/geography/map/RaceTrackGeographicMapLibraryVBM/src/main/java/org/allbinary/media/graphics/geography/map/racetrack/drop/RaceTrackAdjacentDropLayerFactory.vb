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

    Public Class RaceTrackAdjacentDropLayerFactory
        Public f_list As BasicArrayList
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public Shared f_DROP_LAYER_FACTORY As RaceTrackAdjacentDropLayerFactory

        Shared Sub New()
            RaceTrackAdjacentDropLayerFactory.f_DROP_LAYER_FACTORY = New RaceTrackAdjacentDropLayerFactory()
        End Sub

        Private Sub jfields_RaceTrackAdjacentDropLayerFactory()
            Me.f_list = New BasicArrayListD()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_RaceTrackAdjacentDropLayerFactory()
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_list.clear()
        End Sub
    

        Public Shared Overloads Function getInstance() As RaceTrackAdjacentDropLayerFactory
        Return RaceTrackAdjacentDropLayerFactory.f_DROP_LAYER_FACTORY
        End Function
    

        Public Overridable Overloads Function getSize() As Integer
        Return Me.f_list.size()
        End Function
    

        Public Overridable Overloads Function getRandomInstance() As LayerInterfaceFactoryInterface
        Return CType(Me.f_basicArrayListUtil.getRandom(Me.f_list), LayerInterfaceFactoryInterface)
        End Function
    

        Public Overridable Overloads Sub add(ByVal layerInterfaceFactoryInterface_ As LayerInterfaceFactoryInterface)
        Me.f_list.add(layerInterfaceFactoryInterface_)
        End Sub
    End Class

End Namespace

