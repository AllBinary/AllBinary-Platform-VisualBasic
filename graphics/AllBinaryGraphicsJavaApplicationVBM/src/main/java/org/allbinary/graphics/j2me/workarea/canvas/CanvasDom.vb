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

    Public Class CanvasDom
        Public f_graphicsStrings As GraphicsStrings
        Public f_graphicItemHashMap As HashMap
        Public f_angle As Double
        Public f_dimension As IntegerDimension
        Public f_grid_u0 As Grid
        Public Const f_FRAME As String = "frame"
        Public Const f_ROTATE As String = "rotate"
        Public Const f_SIZE As String = "size"
        Public Const f_X As String = "X"
        Public Const f_Y As String = "Y"
        Public Const f_ZOOM As String = "zoom"
        Public Const f_GRID_u4 As String = "grid"
        Public Const f_ENABLED As String = "enabled"
        Public Const f_POSSIBLE As String = "possible"
        Public Const f_GRAPHICITEMS As String = "graphicItems"
        Public Const f_REAL_SIZE As String = "realSize"

        Private Sub jfields_CanvasDom()
            Me.f_graphicsStrings = GraphicsStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal canvasNode As Node)
            Me.jfields_CanvasDom()
        Me.f_grid_u0 = New Grid()
        Me.f_grid_u0.f_grid_u0 = PointFactory.getInstance().createXY(0, 0)
        Me.f_dimension = New IntegerDimension(0, 0)
        Dim name As String = canvasNode.getNodeName()
        If JString.compareTo(name, CanvasDom.f_FRAME) = 0 Then
            Me.f_graphicItemHashMap = StdUtil.getInstance().createHashMap()
            Dim angleNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_ROTATE, canvasNode.getChildNodes())
            Dim angleTextNode As Node = angleNode.getFirstChild()
            Dim angle As Double = JR.doubleValue(JR.boxDouble(angleTextNode.getNodeValue()))
            Me.setAngle(angle)
            Dim sizeNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_SIZE, canvasNode.getChildNodes())
            Dim xNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_X, sizeNode.getChildNodes())
            Dim xTextNode As Node = xNode.getFirstChild()
            Dim x As Integer = JR.intValue(JR.boxInteger(xTextNode.getNodeValue()))
            Dim yNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_Y, sizeNode.getChildNodes())
            Dim yTextNode As Node = yNode.getFirstChild()
            Dim y As Integer = JR.intValue(JR.boxInteger(yTextNode.getNodeValue()))
            Me.setWorkArea(x, y)
            Dim zoomNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_ZOOM, canvasNode.getChildNodes())
            Dim zoomTextNode As Node = zoomNode.getFirstChild()
            Me.f_grid_u0.setZoom(JR.intValue(JR.boxInteger(zoomTextNode.getNodeValue())))
            Dim gridNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_GRID_u4, canvasNode.getChildNodes())
            Dim gridSizeNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_SIZE, gridNode.getChildNodes())
            Dim gridXNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_X, gridSizeNode.getChildNodes())
            Dim gridXTextNode As Node = gridXNode.getFirstChild()
            Dim gridX As Integer = JR.intValue(JR.boxInteger(gridXTextNode.getNodeValue()))
            Dim gridYNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_Y, gridSizeNode.getChildNodes())
            Dim gridYTextNode As Node = gridYNode.getFirstChild()
            Dim gridY As Integer = JR.intValue(JR.boxInteger(gridYTextNode.getNodeValue()))
            Me.setGrid(gridX, gridY)
            Dim enableNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_ENABLED, gridNode.getChildNodes())
            Dim enableTextNode As Node = enableNode.getFirstChild()
            Me.f_grid_u0.showGrid(JR.booleanValue(JR.boxBoolean(enableTextNode.getNodeValue())))
            Dim possibleNode As Node = DomHelper.getInstance().searchNodeList(CanvasDom.f_POSSIBLE, gridNode.getChildNodes())
            Dim possibleTextNode As Node = possibleNode.getFirstChild()
            Me.f_grid_u0.f_isGridPossible = JR.booleanValue(JR.boxBoolean(possibleTextNode.getNodeValue()))
            Dim graphicItemNodeList As BasicArrayList = DomHelper.getInstance().getChildrenWithoutTextNodes(CanvasDom.f_GRAPHICITEMS, canvasNode.getChildNodes())
            If graphicItemNodeList IsNot Nothing Then
                Me.f_graphicItemHashMap = GraphicItemFactory.getInstance().getInstance(graphicItemNodeList)
            End If
        Else
            Throw JR.toThrow(New JException("Frame Element Not Found but Found: " & JR.str(name)))
        End If
        End Sub
    

        Public Sub New(ByVal canvasJPanel_ As CanvasJPanel)
            Me.jfields_CanvasDom()
        Me.f_angle = canvasJPanel_.getAngle()
        Me.f_graphicItemHashMap = canvasJPanel_.getGraphicItemHashMap()
        Me.f_dimension = canvasJPanel_.getCanvasDimension()
        Me.f_grid_u0 = New Grid(canvasJPanel_.getGrid())
        Me.f_angle = canvasJPanel_.getAngle()
        End Sub
    

        Public Overridable Overloads Function getAngle() As Double
        Return Me.f_angle
        End Function
    

        Public Overridable Overloads Function getGraphicItemHashMap() As HashMap
        Return Me.f_graphicItemHashMap
        End Function
    

        Public Overridable Overloads Sub setAngle(ByVal angle As Double)
        Me.f_angle = angle
        End Sub
    

        Public Overridable Overloads Sub setWorkArea(ByVal x As Integer, ByVal y As Integer)
        Me.setDimension(New IntegerDimension(x, y))
        End Sub
    

        Public Overridable Overloads Sub setGrid(ByVal gridX As Integer, ByVal gridY As Integer)
        Me.f_grid_u0.f_grid_u0 = PointFactory.getInstance().createXY(gridX, gridY)
        End Sub
    

        Public Overloads Function getPointNode(ByVal point_ As GPoint, ByVal pointName As String) As Node
        Dim document_ As Document = WorkAreaJPanel.getDocument()
        Dim pointNode As Node = CType(document_.createElement(pointName), Node)
        Dim xNode As Node = CType(document_.createElement(CanvasDom.f_X), Node)
        Dim xTextNode As Node = CType(document_.createTextNode(JInteger.toString(point_.getX())), Node)
        xNode.appendChild(xTextNode)
        Dim yNode As Node = CType(document_.createElement(CanvasDom.f_Y), Node)
        Dim yTextNode As Node = CType(document_.createTextNode(JInteger.toString(point_.getY())), Node)
        yNode.appendChild(yTextNode)
        pointNode.appendChild(xNode)
        pointNode.appendChild(yNode)
        Return pointNode
        End Function
    

        Public Overridable Overloads Function toDom() As Node
        Dim document_ As Document = WorkAreaJPanel.getDocument()
        Dim frameNode As Node = CType(document_.createElement(CanvasDom.f_FRAME), Node)
        Dim angleNode As Node = CType(document_.createElement(CanvasDom.f_ROTATE), Node)
        Dim angleTextNode As Node = CType(document_.createTextNode(JR.toString(JR.boxDouble(Me.getAngle()))), Node)
        angleNode.appendChild(angleTextNode)
        Dim sizeNode As Node = CType(Me.getPointNode(PointFactory.getInstance().createXY(Me.getDimension().getWidth(), Me.getDimension().getHeight()), CanvasDom.f_SIZE), Node)
        Dim zoomNode As Node = CType(document_.createElement(CanvasDom.f_ZOOM), Node)
        Dim zoomTextNode As Node = CType(document_.createTextNode(JR.toString(JR.boxInteger(Me.getGrid().getZoom()))), Node)
        zoomNode.appendChild(zoomTextNode)
        Dim gridNode As Node = CType(document_.createElement(CanvasDom.f_GRID_u4), Node)
        Dim gridSizeNode As Node = CType(Me.getPointNode(Me.getGrid().f_grid_u0, CanvasDom.f_SIZE), Node)
        gridNode.appendChild(gridSizeNode)
        Dim enableNode As Node = CType(document_.createElement(CanvasDom.f_ENABLED), Node)
        Dim enableTextNode As Node = CType(document_.createTextNode(JR.toString(JR.boxBoolean(Me.getGrid().isGridOn()))), Node)
        enableNode.appendChild(enableTextNode)
        gridNode.appendChild(enableNode)
        Dim possibleNode As Node = CType(document_.createElement(CanvasDom.f_POSSIBLE), Node)
        Dim possibleTextNode As Node = CType(document_.createTextNode(JR.toString(JR.boxBoolean(Me.getGrid().isGridPossible()))), Node)
        possibleNode.appendChild(possibleTextNode)
        gridNode.appendChild(possibleNode)
        Dim realSizeNode As Node = CType(document_.createElement(CanvasDom.f_REAL_SIZE), Node)
        Dim vectorCenterGenerator_ As VectorCenterGenerator = New VectorCenterGenerator()
        vectorCenterGenerator_.calculate(Me.getGraphicItemHashMap())
        Dim widthNode As Node = CType(document_.createElement(Me.f_graphicsStrings.f_WIDTH), Node)
        Dim widthTextNode As Node = CType(document_.createTextNode(JInteger.toString(vectorCenterGenerator_.getWidth())), Node)
        widthNode.appendChild(widthTextNode)
        realSizeNode.appendChild(widthNode)
        Dim heightNode As Node = CType(document_.createElement(Me.f_graphicsStrings.f_HEIGHT), Node)
        Dim heightTextNode As Node = CType(document_.createTextNode(JInteger.toString(vectorCenterGenerator_.getHeight())), Node)
        heightNode.appendChild(heightTextNode)
        realSizeNode.appendChild(heightNode)
        frameNode.appendChild(angleNode)
        frameNode.appendChild(sizeNode)
        frameNode.appendChild(zoomNode)
        frameNode.appendChild(gridNode)
        frameNode.appendChild(realSizeNode)
        Dim graphicItemNode As Node = CType(document_.createElement(CanvasDom.f_GRAPHICITEMS), Node)
        Dim graphicItemArray As Object() = Me.getGraphicItemHashMap().keySet().toArray()
        Dim size_ As Integer = graphicItemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size_
            Dim item As GraphicItemInterface = CType(Me.f_graphicItemHashMap.[get](graphicItemArray(index)), GraphicItemInterface)
            If JR.sameString(item.getName(), LinesGraphicItem.getStaticName()) Then
                If item.isValid() Then
                    graphicItemNode.appendChild(item.toDom(Me))
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        frameNode.appendChild(graphicItemNode)
        Return frameNode
        End Function
    

        Public Overridable Overloads Function getDimension() As IntegerDimension
        Return Me.f_dimension
        End Function
    

        Public Overridable Overloads Sub setDimension(ByVal dimension As IntegerDimension)
        Me.f_dimension = dimension
        End Sub
    

        Public Overridable Overloads Function getGrid() As Grid
        Return Me.f_grid_u0
        End Function
    End Class

End Namespace

