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

    Public Class LayerPlacer
        Public f_enumerationUtil As EnumerationUtil
        Public f_layerInterfaceVisitor As LayerInterfaceVisitor
        Public f_dimension As GPoint

        Private Sub jfields_LayerPlacer()
            Me.f_enumerationUtil = EnumerationUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal layerInterfaceVisitor As LayerInterfaceVisitor, ByVal dimension As GPoint)
            Me.jfields_LayerPlacer()
        Me.f_layerInterfaceVisitor = layerInterfaceVisitor
        Me.f_dimension = dimension
        End Sub
    

        Public Overridable Overloads Sub processList(ByVal list As BasicArrayList)
        Dim size As Integer = list.size()
        Dim layerPlacementInterface As LayerPlacementInterface = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            layerPlacementInterface = CType(list.f_objectArray(index), LayerPlacementInterface)
            Me.process(layerPlacementInterface)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub process(ByVal layerPlacementInterface As LayerPlacementInterface)
        Dim relativePoint As GPoint = Me.getPoint(layerPlacementInterface)
        Dim layerInterfaceFactory As LayerInterfaceFactory = LayerInterfaceFactory.getInstance()
        Dim hashtable As ABHashtable = layerPlacementInterface.getInstance()
        Dim enumeration As Enumeration = hashtable.keys()
        Dim point As GPoint = Nothing
        Dim layerHashtable As ABHashtable = Nothing
        Dim x As Integer = 0
        Dim y As Integer = 0
        Dim z As Integer = 0
        Dim layerInterface As AllBinaryLayer = Nothing
        Do While Me.f_enumerationUtil.hasMoreElements(enumeration)
            point = CType(Me.f_enumerationUtil.nextElement(enumeration), GPoint)
            layerHashtable = CType(hashtable.[get](point), ABHashtable)
            x = point.getX() + relativePoint.getX()
            y = point.getY() + relativePoint.getY()
            z = point.getZ() + relativePoint.getZ()
            layerInterface = layerInterfaceFactory.getNexInstance(layerHashtable, x, y, z)
            Me.f_layerInterfaceVisitor.visit(layerInterface)
        jcontinue2:
        Loop
        jbreak2:
        End Sub
    

        Public Overridable Overloads Function getPoint(ByVal layerPlacementInterface As LayerPlacementInterface) As GPoint
        Dim pointFactory As PointFactory = PointFactory.getInstance()
        Dim layerPlacementType As LayerPlacementType = layerPlacementInterface.getLayerType()
        If JR.same(layerPlacementType, LayerPlacementTypeFactory.getInstance().f_MAP) Then
            Dim width As Integer = layerPlacementInterface.getWidth()
            Dim height As Integer = layerPlacementInterface.getHeight()
            Dim x As Integer = ((Me.f_dimension.getX() - width) \ 2)
            Dim y As Integer = ((Me.f_dimension.getY() - height) \ 2)
            Return pointFactory.createXY(x, y)
        ElseIf JR.same(layerPlacementType, LayerPlacementTypeFactory.getInstance().f_UP) Then
            Dim width As Integer = layerPlacementInterface.getWidth()
            Dim height As Integer = layerPlacementInterface.getHeight()
            Dim x As Integer = ((Me.f_dimension.getX() - width) \ 2)
            Dim y As Integer = -(height)
            Return pointFactory.createXY(x, y)
        Else
            Throw JR.toThrow(New JException("PlacementType Not Recognized"))
        End If
        End Function
    End Class

End Namespace

