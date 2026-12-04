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

    Public Class CanvasJPanel
        Inherits JPanel
        Implements MouseListener, MouseMotionListener, KeyListener, MyGraphicItemEventListener
        Public f_logUtil As LogUtil
        Public f_guiLog As GuiLog
        Public f_gameInputStrings As GameInputStrings
        Public f_selectedTool As GraphicItemInterface
        Public f_graphicItemHashMap As HashMap
        Public f_canvasDimension As IntegerDimension
        Public f_angle As Double
        Public f_canvasTreeNode As DefaultMutableTreeNode
        Public f_frameLabel As CanvasTreeLabel
        Public f_workAreaJTreeJPanel As WorkAreaJTreeJPanel
        Public f_grid As Grid
        Public Shared f_frame As Integer
        Public Shared f_gridColor As Color
        Public Shared f_backgroundColor As Color

        Shared Sub New()
            CanvasJPanel.f_frame = 0
            CanvasJPanel.f_gridColor = New Color(BasicColorFactory.getInstance().f_WHITE.intValue())
            CanvasJPanel.f_backgroundColor = New Color(BasicColorFactory.getInstance().f_CLEAR_COLOR.intValue())
        End Sub

        Private Sub jfields_CanvasJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_guiLog = GuiLog.getInstance()
            Me.f_gameInputStrings = GameInputStrings.getInstance()
            Me.f_selectedTool = Nothing
            Me.f_angle = 0
        End Sub
    

        Public Sub New(ByVal workAreaJTreeJPanel_ As WorkAreaJTreeJPanel, ByVal dimension As Dimension, ByVal x As Integer, ByVal y As Integer)
            Me.jfields_CanvasJPanel()
        Me.f_grid = New Grid()
        Try
            Me.f_workAreaJTreeJPanel = workAreaJTreeJPanel_
            Me.initComponents()
            Me.initMyComponents()
            Me.setSize(dimension)
            Me.setCanvasSize(x, y)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LOGGING.contains(LOGGING.f_GRAPHICSCREATION) Then
                Me.f_guiLog.put("Constructor Error", Me, "contructor", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Sub New(ByVal workAreaJTreeJPanel_ As WorkAreaJTreeJPanel, ByVal dimension As Dimension, ByVal canvasDom_ As CanvasDom)
            Me.jfields_CanvasJPanel()
        Me.f_grid = New Grid(canvasDom_.getGrid())
        Try
            Me.f_workAreaJTreeJPanel = workAreaJTreeJPanel_
            Me.initComponents()
            Me.initMyComponents()
            Me.setSize(dimension)
            Me.setCanvasSize(canvasDom_.getDimension().getWidth(), canvasDom_.getDimension().getHeight())
            Me.f_graphicItemHashMap = canvasDom_.getGraphicItemHashMap()
            Dim graphicItemArray As Object() = Me.f_graphicItemHashMap.keySet().toArray()
            Dim size As Integer = graphicItemArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim graphicItemTreeNode As MutableTreeNode = CType(graphicItemArray(index), MutableTreeNode)
                Me.f_canvasTreeNode.add(graphicItemTreeNode)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.repaint()
            Me.setAngle(canvasDom_.getAngle())
            Me.f_workAreaJTreeJPanel.updateTree()
            Me.f_workAreaJTreeJPanel.expand()
            Me.f_workAreaJTreeJPanel.repaint()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LOGGING.contains(LOGGING.f_GRAPHICSCREATION) Then
                Me.f_guiLog.put("Constructor Error", Me, "contructor", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub initMyComponents()
        Me.f_frameLabel = New CanvasTreeLabel("FrameLabel" & JR.str(JR.toString(JR.boxInteger(CanvasJPanel.f_frame))))
        Me.f_canvasTreeNode = New DefaultMutableTreeNode(Me.f_frameLabel)
        CanvasJPanel.f_frame += 1
        Me.f_workAreaJTreeJPanel.add(Me.getTreeNode())
        Me.f_graphicItemHashMap = StdUtil.getInstance().createHashMap()
        Me.f_grid.f_grid = PointFactory.getInstance().createXY(0, 0)
        Me.setCanvasDimension(New IntegerDimension(0, 0))
        Me.f_selectedTool = Nothing
        Me.addKeyListener(Me)
        Me.addMouseListener(Me)
        Me.addMouseMotionListener(Me)
        MyGraphicItemEventService.addListener(Me)
        End Sub
    

        Public Overridable Overloads Function getTreeNode() As MutableTreeNode
        Return Me.f_canvasTreeNode
        End Function
    

        Public Overloads Sub initComponents()
        Me.setLayout(New GridLayout(1, 1))
        End Sub
    

        Public Overridable Overloads Sub setCanvasSize(ByVal x As Integer, ByVal y As Integer)
        Me.f_grid.f_isGridPossible = True
        If x <= 0 Then
            Me.f_grid.f_isGridPossible = False
            Throw JR.toThrow(New GraphicsException("X Size Error: " & JR.str(x), Me, "setWorkAreaSize"))
        End If
        If y <= 0 Then
            Me.f_grid.f_isGridPossible = False
            Throw JR.toThrow(New GraphicsException("Y Size Error: " & JR.str(y), Me, "setWorkAreaSize"))
        End If
        If x > Me.getWidth() Then
            Me.f_grid.f_isGridPossible = False
        End If
        If y > Me.getHeight() Then
            Me.f_grid.f_isGridPossible = False
        End If
        Me.setCanvasDimension(New IntegerDimension(x, y))
        Me.f_grid.f_isChanged = True
        End Sub
    

        Public Overridable Overloads Sub setGrid(ByVal point_ As GPoint)
        Me.setGrid(point_.getX(), point_.getY())
        End Sub
    

        Public Overridable Overloads Sub setGrid(ByVal xSize As Integer, ByVal ySize As Integer)
        Try
            If (xSize >= (Me.getCanvasDimension().getWidth() \ 2)) OrElse (xSize < 1) Then
                Throw JR.toThrow(New GraphicsException("X Size Error: " & JR.str(xSize) & " WorkArea X: " & JR.str(Me.getCanvasDimension().getWidth()), Me, "setGrid"))
            End If
            If (ySize >= (Me.getCanvasDimension().getHeight() \ 2)) OrElse (ySize < 1) Then
                Throw JR.toThrow(New GraphicsException("Y Size Error" & JR.str(ySize) & " WorkArea Y: " & JR.str(Me.getCanvasDimension().getHeight()), Me, "setGrid"))
            End If
            Me.f_grid.f_grid = PointFactory.getInstance().createXY(xSize, ySize)
            Me.f_grid.f_isChanged = True
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setDefaultGrid()
        Dim xPixelsPerWorkAreaPixel As Integer = Me.getWidth() \ Me.getCanvasDimension().getWidth()
        Dim yPixelsPerWorkAreaPixel As Integer = Me.getHeight() \ Me.getCanvasDimension().getHeight()
        Me.setGrid(1, 1)
        Me.f_grid.f_isChanged = True
        End Sub
    

        Public Overridable Overloads Function getAngle() As Double
        Return Me.f_angle
        End Function
    

        Public Overridable Overloads Sub setAngle(ByVal angle As Double)
        Me.f_angle = angle
        End Sub
    

        Public Overridable Overloads Sub addAngle(ByVal angle As Double)
        Me.setAngle(Me.f_angle + angle)
        End Sub
    

        Public Overridable Overloads Sub explodeAll()
        Dim newPoints As BasicArrayList = New BasicArrayListD()
        Dim graphicItemArray As Object() = Me.getGraphicItemHashMap().keySet().toArray()
        Dim size As Integer = graphicItemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim graphicItemNode As MutableTreeNode = CType(graphicItemArray(index), MutableTreeNode)
            Dim graphicItem As GraphicItemInterface = CType(Me.getGraphicItemHashMap().[get](graphicItemNode), GraphicItemInterface)
            If JR.sameString(graphicItem.getName(), LinesGraphicItem.getStaticName()) Then
                Do While graphicItem.getPointsInterface().getSize() > 2
                    Dim newGraphicItem As GraphicItemInterface = GraphicItemFactory.getInstance().getInstance(graphicItem.getName()).getInstance(Me)
                    Dim pointOne As GPoint = GPoint.getInstance(graphicItem.removePoint())
                    Dim pointTwo As GPoint = GPoint.getInstance(graphicItem.removePoint())
                    If (pointOne IsNot Nothing) AndAlso (pointTwo IsNot Nothing) Then
                        newGraphicItem.addPoint(pointOne)
                        newGraphicItem.addPoint(pointTwo)
                    End If
                    newPoints.add(newGraphicItem)
                jcontinue3:
                Loop
                jbreak3:
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Dim size2 As Integer = newPoints.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            Dim newGraphicItem As GraphicItemInterface = CType(newPoints.[get](index), GraphicItemInterface)
            Me.f_canvasTreeNode.add(newGraphicItem.getTreeNode())
            Me.getGraphicItemHashMap().put(newGraphicItem.getTreeNode(), newGraphicItem)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Me.f_workAreaJTreeJPanel.updateTree()
        Me.f_workAreaJTreeJPanel.expand()
        Me.f_workAreaJTreeJPanel.repaint()
        End Sub
    

        Public Overridable Overloads Sub explode(ByVal howMuch As Integer, ByVal explosionType As Integer)
        Dim graphicItemArray As Object() = Me.getGraphicItemHashMap().keySet().toArray()
        Dim size As Integer = graphicItemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item As GraphicItemInterface = CType(Me.getGraphicItemHashMap().[get](graphicItemArray(index)), GraphicItemInterface)
            Dim basicArrayList_ As BasicArrayList = VectorExplosionGenerator.getInstance().createList(item.getPointsInterface().getPoints(), howMuch, VectorExplosionGenerator.getInstance().f_RANDOM)
            Dim newPoints As Points = New Points()
            newPoints.addPoints(basicArrayList_)
            item.setPointsInterface(newPoints)
            Dim angleDelta As Integer = RandomRotationFactory.getInstance().getNextRandomAngle(howMuch)
            item.setAngle(angleDelta)
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Me.repaint()
        End Sub
    

        Public Overridable Overloads Sub mirror()
        Dim width As Integer = Me.getCanvasDimension().getWidth()
        Dim graphicItemArray As Object() = Me.getGraphicItemHashMap().keySet().toArray()
        Dim size As Integer = graphicItemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item As GraphicItemInterface = CType(Me.getGraphicItemHashMap().[get](graphicItemArray(index)), GraphicItemInterface)
            Dim basicArrayList_ As BasicArrayList = VectorMirrorGenerator.getInstance().getInstance(item.getPointsInterface().getPoints(), width)
            Dim newPoints As Points = New Points()
            newPoints.addPoints(basicArrayList_)
            item.setPointsInterface(newPoints)
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        Me.repaint()
        End Sub
    

        Public Overridable Overloads Sub center()
        Call New VectorCenterGenerator().transform(Me.getGraphicItemHashMap())
        Me.repaint()
        End Sub
    

        Public Overridable Overloads Sub setNewTool()
        Try
            StatusFactory.getInstance().setStatus("Tool Selected")
            Me.f_selectedTool = ToolFactory.getInstance().getSelectedToolFactory().getInstance(Me)
            Dim newNode As MutableTreeNode = Me.f_selectedTool.getTreeNode()
            Me.getGraphicItemHashMap().put(newNode, Me.f_selectedTool)
            Me.f_canvasTreeNode.add(newNode)
            If Me.getSelectedTool() Is Nothing Then
                Throw JR.toThrow(New GraphicsException("No Tool Selected", Me, "setSelectedTool"))
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub duplicateGraphicItem(ByVal graphicItem As GraphicItemInterface)
        Dim graphicItemClone As GraphicItemInterface = graphicItem.duplicate()
        Me.getGraphicItemHashMap().put(graphicItemClone.getTreeNode(), graphicItemClone)
        Me.f_canvasTreeNode.add(graphicItemClone.getTreeNode())
        End Sub
    

        Public Overridable Overloads Sub duplicateGraphicItemHashMap(ByVal hashMap As HashMap)
        Dim mutableTreeNodeArray As Object() = hashMap.keySet().toArray()
        Dim size As Integer = mutableTreeNodeArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim treeNode As MutableTreeNode = CType(mutableTreeNodeArray(index), MutableTreeNode)
            Dim graphicItem As GraphicItemInterface = CType(hashMap.[get](treeNode), GraphicItemInterface)
            Me.duplicateGraphicItem(graphicItem)
        jcontinue7:
            index += 1
        Loop
        End If
        jbreak7:
        End Sub
    

        Public Overridable Overloads Function getGraphicItemHashMap() As HashMap
        Return Me.f_graphicItemHashMap
        End Function
    

        Public Overridable Overloads Function getXPixelsPerWorkAreaPixel() As Integer
        Dim x As Integer = (Me.getGrid().f_grid.getX() * (Me.getWidth() - 10)) \ Me.getCanvasDimension().getWidth()
        If Me.getGrid().getZoom() = 1 Then
            Return 1
        Else
            Return x
        End If
        End Function
    

        Public Overridable Overloads Function getYPixelsPerWorkAreaPixel() As Integer
        Dim y As Integer = (Me.getGrid().f_grid.getY() * (Me.getHeight() - 10)) \ Me.getCanvasDimension().getHeight()
        If Me.getGrid().getZoom() = 1 Then
            Return 1
        Else
            Return y
        End If
        End Function
    

        Public Overridable Overloads Function getSelectedTool() As GraphicItemInterface
        Return Me.f_selectedTool
        End Function
    

        Public Overridable Overloads Sub drawItems(ByVal graphics_ As Graphics)
        Dim angleDouble As Object = JR.boxDouble(Me.f_angle)
        Dim graphicItemArray As Object() = Me.getGraphicItemHashMap().keySet().toArray()
        Dim size As Integer = graphicItemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item As GraphicItemInterface = CType(Me.getGraphicItemHashMap().[get](graphicItemArray(index)), GraphicItemInterface)
            item.paint(graphics_, angleDouble, Me.getCanvasDimension(), Me.getXPixelsPerWorkAreaPixel(), Me.getYPixelsPerWorkAreaPixel())
        jcontinue8:
            index += 1
        Loop
        End If
        jbreak8:
        End Sub
    

        Public Overridable Overloads Sub drawGrid(ByVal graphics_ As Graphics)
        Dim xAdjust As Integer = (Me.getWidth() Mod Me.getXPixelsPerWorkAreaPixel()) \ 2
        Dim yAdjust As Integer = (Me.getHeight() Mod Me.getYPixelsPerWorkAreaPixel()) \ 2
        Dim xLeft As Integer = xAdjust
        Dim yUpper As Integer = yAdjust
        Dim xRight As Integer = Me.getWidth() - xAdjust
        Dim yLower As Integer = Me.getHeight() - yAdjust
        graphics_.setColor(CanvasJPanel.f_gridColor)
        If True Then
        Dim value As Integer = yAdjust
        Do While value <= (Me.getHeight() - yAdjust)
            graphics_.drawLine(xLeft, value, xRight, value)
        jcontinue9:
            value = value + Me.getYPixelsPerWorkAreaPixel()
        Loop
        End If
        jbreak9:
        If True Then
        Dim value As Integer = xAdjust
        Do While value <= (Me.getWidth() - xAdjust)
            graphics_.drawLine(value, yUpper, value, yLower)
        jcontinue10:
            value = value + Me.getYPixelsPerWorkAreaPixel()
        Loop
        End If
        jbreak10:
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Try
            If Me.getGrid().f_isChanged Then
                graphics_.setColor(CanvasJPanel.f_backgroundColor)
                graphics_.fillRect(0, 0, Me.getWidth(), Me.getHeight())
                If ((Me.getGrid().getZoom() > 2) AndAlso Me.getGrid().f_isGridOn) AndAlso Me.getGrid().f_isGridPossible Then
                    Me.setDefaultGrid()
                    Me.drawGrid(graphics_)
                End If
                Me.drawItems(graphics_)
                graphics_.drawString(JR.toString(JR.boxDouble(Me.getAngle())), Me.getWidth() - 75, Me.getHeight() - 15)
                Me.f_grid.f_isChanged = False
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub repaint()
        If Me.f_grid IsNot Nothing Then
            Me.f_grid.f_isChanged = True
        End If
        MyBase.repaint()
        End Sub
    

        Public Overridable Overloads Function toDom() As Node
        Return New CanvasDom(Me).toDom()
        End Function
    

        Public Overridable Overloads Sub changed()
        Me.f_grid.f_isChanged = True
        End Sub
    

        Public Overridable Overloads Sub mouseClicked(ByVal mouseEvent_ As MouseEvent)
        StatusFactory.getInstance().setStatusNoLog(JR.str(MouseStrings.getInstance().f_MOUSE_CLICKED_LABEL) & JR.str(Me.logMouseEvent(mouseEvent_)))
        If (Me.getSelectedTool() IsNot Nothing) AndAlso Me.getSelectedTool().isActive() Then
            Dim graphicItem As GraphicItemInterface = Me.getSelectedTool()
            graphicItem.mouseClicked(mouseEvent_, Me.getXPixelsPerWorkAreaPixel(), Me.getYPixelsPerWorkAreaPixel())
        Else
            Me.setNewTool()
            Dim graphicItem As GraphicItemInterface = Me.getSelectedTool()
            If graphicItem IsNot Nothing Then
                graphicItem.mouseClicked(mouseEvent_, Me.getXPixelsPerWorkAreaPixel(), Me.getYPixelsPerWorkAreaPixel())
            End If
        End If
        Me.f_grid.f_isChanged = True
        Me.repaint()
        Me.f_workAreaJTreeJPanel.updateTree()
        Me.f_workAreaJTreeJPanel.expand()
        Me.f_workAreaJTreeJPanel.repaint()
        End Sub
    

        Public Overridable Overloads Sub mouseEntered(ByVal mouseEvent_ As MouseEvent)
        StatusFactory.getInstance().setStatusNoLog(Me.logMouseEvent(mouseEvent_))
        End Sub
    

        Public Overridable Overloads Sub mouseExited(ByVal mouseEvent_ As MouseEvent)
        StatusFactory.getInstance().setStatusNoLog(Me.logMouseEvent(mouseEvent_))
        End Sub
    

        Public Overridable Overloads Sub mousePressed(ByVal mouseEvent_ As MouseEvent)
        StatusFactory.getInstance().setStatusNoLog(JR.str(MouseStrings.getInstance().f_MOUSE_PRESSED_LABEL) & JR.str(Me.logMouseEvent(mouseEvent_)))
        If Me.getSelectedTool() IsNot Nothing Then
            Dim graphicItem As GraphicItemInterface = Me.getSelectedTool()
            graphicItem.mousePressed(mouseEvent_, Me.getXPixelsPerWorkAreaPixel(), Me.getYPixelsPerWorkAreaPixel())
        End If
        Me.requestFocus()
        Me.f_grid.f_isChanged = True
        Me.repaint()
        End Sub
    

        Public Overridable Overloads Sub mouseReleased(ByVal mouseEvent_ As MouseEvent)
        StatusFactory.getInstance().setStatusNoLog(JR.str(MouseStrings.getInstance().f_MOUSE_RELEASED_LABEL) & JR.str(Me.logMouseEvent(mouseEvent_)))
        Dim graphicItem As GraphicItemInterface = Me.getSelectedTool()
        If graphicItem IsNot Nothing Then
            graphicItem.mouseReleased(mouseEvent_, Me.getXPixelsPerWorkAreaPixel(), Me.getYPixelsPerWorkAreaPixel())
        End If
        Me.requestFocus()
        Me.f_grid.f_isChanged = True
        Me.repaint()
        End Sub
    

        Public Overridable Overloads Sub mouseDragged(ByVal mouseEvent_ As MouseEvent)
        StatusFactory.getInstance().setStatusNoLog(JR.str(MouseStrings.getInstance().f_MOUSE_DRAGGED_LABEL) & JR.str(Me.logMouseEvent(mouseEvent_)))
        Dim graphicItem As GraphicItemInterface = Me.getSelectedTool()
        If graphicItem IsNot Nothing Then
            graphicItem.mouseDragged(mouseEvent_, Me.getXPixelsPerWorkAreaPixel(), Me.getYPixelsPerWorkAreaPixel())
        End If
        Me.requestFocus()
        Me.f_grid.f_isChanged = True
        Me.repaint()
        End Sub
    

        Public Overridable Overloads Sub mouseMoved(ByVal mouseEvent_ As MouseEvent)
        StatusFactory.getInstance().setStatusNoLog(JR.str(MouseStrings.getInstance().f_MOUSE_MOVED_LABEL) & JR.str(Me.logMouseEvent(mouseEvent_)))
        If (Me.getSelectedTool() IsNot Nothing) AndAlso Me.getSelectedTool().isActive() Then
            Dim graphicItem As GraphicItemInterface = Me.getSelectedTool()
            graphicItem.mouseMoved(mouseEvent_, Me.getXPixelsPerWorkAreaPixel(), Me.getYPixelsPerWorkAreaPixel())
        End If
        Me.requestFocus()
        Me.f_grid.f_isChanged = True
        Me.repaint()
        End Sub
    

        Public Overloads Function logMouseEvent(ByVal mouseEvent_ As MouseEvent) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(PositionStrings.getInstance().f_X_LABEL)
        stringBuffer.appendint(mouseEvent_.getX() \ Me.getXPixelsPerWorkAreaPixel())
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(PositionStrings.getInstance().f_Y_LABEL)
        stringBuffer.appendint(mouseEvent_.getY() \ Me.getYPixelsPerWorkAreaPixel())
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Sub keyPressed(ByVal keyEvent_ As KeyEvent)
        StatusFactory.getInstance().setStatus("Key Pressed")
        Try
            Dim graphicItemArray As Object() = Me.f_graphicItemHashMap.keySet().toArray()
            Dim size As Integer = graphicItemArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim graphicItemInterface_ As GraphicItemInterface = CType(Me.f_graphicItemHashMap.[get](graphicItemArray(index)), GraphicItemInterface)
                Dim keyCode As Integer = keyEvent_.getKeyCode()
                If graphicItemInterface_.isActive() Then
                    If keyCode = keyEvent_.f_VK_UP Then
                        graphicItemInterface_.translate(0, -1)
                    ElseIf keyCode = keyEvent_.f_VK_DOWN Then
                        graphicItemInterface_.translate(0, 1)
                    ElseIf keyCode = keyEvent_.f_VK_LEFT Then
                        graphicItemInterface_.translate(-1, 0)
                    ElseIf keyCode = keyEvent_.f_VK_RIGHT Then
                        graphicItemInterface_.translate(1, 0)
                    End If
                End If
            jcontinue11:
                index += 1
            Loop
            End If
            jbreak11:
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, Me.f_gameInputStrings.f_KEY_PRESSED, e)
            Else
                Throw
            End If
        End Try
        If (Me.getSelectedTool() IsNot Nothing) AndAlso Me.getSelectedTool().isActive() Then
            StatusFactory.getInstance().setStatus("Key Pressed for Tool")
            Dim graphicItem As GraphicItemInterface = Me.getSelectedTool()
            graphicItem.keyPressed(keyEvent_)
        Else
            Me.setNewTool()
        End If
        Me.f_grid.f_isChanged = True
        Me.repaint()
        End Sub
    

        Public Overridable Overloads Sub keyReleased(ByVal keyEvent_ As KeyEvent)
        End Sub
    

        Public Overridable Overloads Sub keyTyped(ByVal keyEvent_ As KeyEvent)
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal evt As MyGraphicItemEvent)
        Me.getGraphicItemHashMap().remove(evt.getTreeNode())
        Me.f_workAreaJTreeJPanel.updateTree()
        Me.f_workAreaJTreeJPanel.expand()
        Me.f_workAreaJTreeJPanel.repaint()
        End Sub
    

        Public Overridable Overloads Sub deselect(ByVal evt As MyGraphicItemEvent)
        Dim graphicItemInterface_ As GraphicItemInterface = CType(Me.getGraphicItemHashMap().[get](evt.getTreeNode()), GraphicItemInterface)
        If graphicItemInterface_ IsNot Nothing Then
            graphicItemInterface_.setColor(Color.f_WHITE)
            graphicItemInterface_.deactivate()
            Me.f_workAreaJTreeJPanel.repaint()
        End If
        End Sub
    

        Public Overridable Overloads Sub highlight(ByVal evt As MyGraphicItemEvent)
        Dim graphicItemInterface_ As GraphicItemInterface = CType(Me.getGraphicItemHashMap().[get](evt.getTreeNode()), GraphicItemInterface)
        If graphicItemInterface_ IsNot Nothing Then
            graphicItemInterface_.setColor(Color.f_YELLOW)
            graphicItemInterface_.activate()
            Me.f_workAreaJTreeJPanel.repaint()
        End If
        End Sub
    

        Public Overridable Overloads Function duplicate() As CanvasJPanel
        Dim newCanvasJPanel As CanvasJPanel = New CanvasJPanel(Me.f_workAreaJTreeJPanel, Me.getSize(), Me.getCanvasDimension().getWidth(), Me.getCanvasDimension().getHeight())
        newCanvasJPanel.setGrid(Me.getGrid().getGrid())
        newCanvasJPanel.setAngle(Me.getAngle())
        newCanvasJPanel.duplicateGraphicItemHashMap(Me.getGraphicItemHashMap())
        Me.f_workAreaJTreeJPanel.updateTree()
        Me.f_workAreaJTreeJPanel.expand()
        Me.f_workAreaJTreeJPanel.repaint()
        Return newCanvasJPanel
        End Function
    

        Public Overridable Overloads Sub duplicate(ByVal [event] As MyGraphicItemEvent)
        Dim treeNode As MutableTreeNode = [event].getTreeNode()
        Dim graphicItem As GraphicItemInterface = CType(Me.getGraphicItemHashMap().[get](treeNode), GraphicItemInterface)
        If graphicItem IsNot Nothing Then
            Me.duplicateGraphicItem(graphicItem)
            Me.f_workAreaJTreeJPanel.updateTree()
            Me.f_workAreaJTreeJPanel.expand()
            Me.f_workAreaJTreeJPanel.repaint()
        End If
        End Sub
    

        Public Overridable Overloads Sub rotate(ByVal [event] As MyGraphicItemEvent)
        Dim treeNode As MutableTreeNode = [event].getTreeNode()
        Dim graphicItem As GraphicItemInterface = CType(Me.getGraphicItemHashMap().[get](treeNode), GraphicItemInterface)
        If graphicItem IsNot Nothing Then
            graphicItem.addAngle([event].getAngle())
        End If
        End Sub
    

        Public Overridable Overloads Function getCanvasDimension() As IntegerDimension
        Return Me.f_canvasDimension
        End Function
    

        Public Overridable Overloads Sub setCanvasDimension(ByVal canvasDimension As IntegerDimension)
        Me.f_canvasDimension = canvasDimension
        End Sub
    

        Public Overridable Overloads Function getGrid() As Grid
        Return Me.f_grid
        End Function

        Private Sub jimpl_MouseListener_mouseDoubleClick_1(ByVal jp0 As MouseEvent) Implements MouseListener.mouseDoubleClick
            Me.mouseDoubleClick(jp0)
        End Sub

        Private Sub jimpl_MouseListener_mouseDown_2(ByVal jp0 As MouseEvent) Implements MouseListener.mouseDown
            Me.mouseDown(jp0)
        End Sub

        Private Sub jimpl_MouseListener_mouseUp_3(ByVal jp0 As MouseEvent) Implements MouseListener.mouseUp
            Me.mouseUp(jp0)
        End Sub

        Private Sub jimpl_KeyListener_keyPressed_1(ByVal jp0 As KeyEvent) Implements KeyListener.keyPressed
            Me.keyPressed(jp0)
        End Sub

        Private Sub jimpl_KeyListener_keyReleased_2(ByVal jp0 As KeyEvent) Implements KeyListener.keyReleased
            Me.keyReleased(jp0)
        End Sub

        Private Sub jimpl_MyGraphicItemEventListener_delete_1(ByVal jp0 As MyGraphicItemEvent) Implements MyGraphicItemEventListener.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_MyGraphicItemEventListener_duplicate_2(ByVal jp0 As MyGraphicItemEvent) Implements MyGraphicItemEventListener.duplicate
            Me.duplicate(jp0)
        End Sub

        Private Sub jimpl_MyGraphicItemEventListener_rotate_3(ByVal jp0 As MyGraphicItemEvent) Implements MyGraphicItemEventListener.rotate
            Me.rotate(jp0)
        End Sub

        Private Sub jimpl_MyGraphicItemEventListener_highlight_4(ByVal jp0 As MyGraphicItemEvent) Implements MyGraphicItemEventListener.highlight
            Me.highlight(jp0)
        End Sub

        Private Sub jimpl_MyGraphicItemEventListener_deselect_5(ByVal jp0 As MyGraphicItemEvent) Implements MyGraphicItemEventListener.deselect
            Me.deselect(jp0)
        End Sub
    End Class

End Namespace

