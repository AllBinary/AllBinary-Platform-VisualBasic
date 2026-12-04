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
    

        Public Sub New(ByVal layerInterfaceVisitor_ As LayerInterfaceVisitor, ByVal dimension As GPoint)
            Me.jfields_LayerPlacer()
        Me.f_layerInterfaceVisitor = layerInterfaceVisitor_
        Me.f_dimension = dimension
        End Sub
    

        Public Overridable Overloads Sub processList(ByVal list As BasicArrayList)
        Dim size As Integer = list.size()
        Dim layerPlacementInterface_ As LayerPlacementInterface = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            layerPlacementInterface_ = CType(list.f_objectArray(index), LayerPlacementInterface)
            Me.process(layerPlacementInterface_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub process(ByVal layerPlacementInterface_ As LayerPlacementInterface)
        Dim relativePoint As GPoint = Me.getPoint(layerPlacementInterface_)
        Dim layerInterfaceFactory_ As LayerInterfaceFactory = LayerInterfaceFactory.getInstance()
        Dim hashtable_ As ABHashtable = layerPlacementInterface_.getInstance()
        Dim enumeration_ As Enumeration = hashtable_.keys()
        Dim point_ As GPoint = Nothing
        Dim layerHashtable As ABHashtable = Nothing
        Dim x As Integer = 0
        Dim y As Integer = 0
        Dim z As Integer = 0
        Dim layerInterface_ As AllBinaryLayer = Nothing
        Do While Me.f_enumerationUtil.hasMoreElements(enumeration_)
            point_ = CType(Me.f_enumerationUtil.nextElement(enumeration_), GPoint)
            layerHashtable = CType(hashtable_.[get](point_), ABHashtable)
            x = point_.getX() + relativePoint.getX()
            y = point_.getY() + relativePoint.getY()
            z = point_.getZ() + relativePoint.getZ()
            layerInterface_ = layerInterfaceFactory_.getNexInstance(layerHashtable, x, y, z)
            Me.f_layerInterfaceVisitor.visit(layerInterface_)
        jcontinue2:
        Loop
        jbreak2:
        End Sub
    

        Public Overridable Overloads Function getPoint(ByVal layerPlacementInterface_ As LayerPlacementInterface) As GPoint
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Dim layerPlacementType_ As LayerPlacementType = layerPlacementInterface_.getLayerType()
        If JR.same(layerPlacementType_, LayerPlacementTypeFactory.getInstance().f_MAP) Then
            Dim width As Integer = layerPlacementInterface_.getWidth()
            Dim height As Integer = layerPlacementInterface_.getHeight()
            Dim x As Integer = ((Me.f_dimension.getX() - width) \ 2)
            Dim y As Integer = ((Me.f_dimension.getY() - height) \ 2)
            Return pointFactory_.createXY(x, y)
        ElseIf JR.same(layerPlacementType_, LayerPlacementTypeFactory.getInstance().f_UP) Then
            Dim width As Integer = layerPlacementInterface_.getWidth()
            Dim height As Integer = layerPlacementInterface_.getHeight()
            Dim x As Integer = ((Me.f_dimension.getX() - width) \ 2)
            Dim y As Integer = -(height)
            Return pointFactory_.createXY(x, y)
        Else
            Throw JR.toThrow(New JException("PlacementType Not Recognized"))
        End If
        End Function
    End Class

End Namespace

