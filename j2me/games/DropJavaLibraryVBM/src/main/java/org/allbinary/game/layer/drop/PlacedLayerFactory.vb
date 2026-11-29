' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class PlacedLayerFactory
        Public f_list As BasicArrayList
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public Shared f_instance As PlacedLayerFactory

        Shared Sub New()
            PlacedLayerFactory.f_instance = New PlacedLayerFactory()
        End Sub

        Private Sub jfields_PlacedLayerFactory()
            Me.f_list = New BasicArrayListD()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_PlacedLayerFactory()
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_list.clear()
        End Sub
    

        Public Shared Overloads Function getInstance() As PlacedLayerFactory
        Return PlacedLayerFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getSize() As Integer
        Return Me.f_list.size()
        End Function
    

        Public Overridable Overloads Function getRandomInstance() As AllBinaryLayerFactoryInterface
        Return CType(Me.f_basicArrayListUtil.getRandom(Me.f_list), AllBinaryLayerFactoryInterface)
        End Function
    

        Public Overridable Overloads Sub add(ByVal layerInterfaceFactoryInterface As AllBinaryLayerFactoryInterface)
        Me.f_list.add(layerInterfaceFactoryInterface)
        End Sub
    End Class

End Namespace

