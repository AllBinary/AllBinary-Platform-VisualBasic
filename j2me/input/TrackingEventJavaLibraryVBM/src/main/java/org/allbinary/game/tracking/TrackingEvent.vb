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

    Public Class TrackingEvent
        Inherits AllBinaryEventObject
        Public f_layerInterface As AllBinaryLayer

        Private Sub jfields_TrackingEvent()
            Me.f_layerInterface = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
        End Sub
    

        Public Sub New(ByVal allBinaryLayerInterface As Object)
            MyBase.New(allBinaryLayerInterface)
            Me.jfields_TrackingEvent()
        
        If Not JR.same(allBinaryLayerInterface, TrackingEventHandler.getInstance()) Then
            Me.setLayerInterface(CType(allBinaryLayerInterface, AllBinaryLayer))
        End If
        End Sub
    

        Public Overridable Overloads Sub init(ByVal anyType As Object)
        Me.setSource(anyType)
        End Sub
    

        Public Overridable Overloads Function getLayerInterface() As AllBinaryLayer
        Return Me.f_layerInterface
        End Function
    

        Public Overloads Sub setLayerInterface(ByVal layerInterface_ As AllBinaryLayer)
        Me.f_layerInterface = layerInterface_
        End Sub
    

        Public Overridable Overloads Sub setLayerInterfaceForCircularStaticPool(ByVal layerInterface_ As AllBinaryLayer)
        Me.f_layerInterface = layerInterface_
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("TrackingEvent: " & ChrW(10) & ""))
        stringBuffer.append("LayerInterface: ")
        stringBuffer.append(JR.toString(Me.f_layerInterface))
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

