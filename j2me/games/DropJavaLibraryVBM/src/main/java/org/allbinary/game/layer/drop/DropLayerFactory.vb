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

    Public Class DropLayerFactory
        Public f_list As BasicArrayList
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public Shared f_DROP_LAYER_FACTORY As DropLayerFactory

        Shared Sub New()
            DropLayerFactory.f_DROP_LAYER_FACTORY = New DropLayerFactory()
        End Sub

        Private Sub jfields_DropLayerFactory()
            Me.f_list = New BasicArrayListD()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_DropLayerFactory()
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_list.clear()
        End Sub
    

        Public Shared Overloads Function getInstance() As DropLayerFactory
        Return DropLayerFactory.f_DROP_LAYER_FACTORY
        End Function
    

        Public Overridable Overloads Function getSize() As Integer
        Return Me.f_list.size()
        End Function
    

        Public Overridable Overloads Function getRandomInstance() As PickedUpLayerInterfaceFactoryInterface
        Return CType(Me.f_basicArrayListUtil.getRandom(Me.f_list), PickedUpLayerInterfaceFactoryInterface)
        End Function
    

        Public Overridable Overloads Sub add(ByVal layerInterfaceFactoryInterface As PickedUpLayerInterfaceFactoryInterface)
        Me.f_list.add(layerInterfaceFactoryInterface)
        End Sub
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_list
        End Function
    End Class

End Namespace

