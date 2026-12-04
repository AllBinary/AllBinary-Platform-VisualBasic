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

    Public Class LinesGraphicItem
        Implements GraphicItemInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_gameInputStrings As GameInputStrings
        Public f_treeNode As DefaultMutableTreeNode
        Public f_pointTreeNodeVector As BasicArrayList
        Public f_currentMousePoint As GPoint
        Public f_fulcrumPoint As GPoint
        Public f_active As Boolean
        Public f_theta As Double
        Public f_color As Color
        Public f_points As Points
        Public Const f_RECT As String = "rect"
        Public Const f_ARC As String = "arc"
        Public Const f_STRING As String = "string"
        Public Const f_CHAR As String = "char"
        Public Const f_IMAGE As String = "image"
        Public Shared f_item As Integer
        Public Const f_NAME As String = "Line Tool"

        Shared Sub New()
            LinesGraphicItem.f_item = 0
        End Sub

        Private Sub jfields_LinesGraphicItem()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_gameInputStrings = GameInputStrings.getInstance()
            Me.f_active = False
            Me.f_theta = 0
            Me.f_color = New Color(BasicColorFactory.getInstance().f_WHITE.intValue())
        End Sub
    

        Public Sub New()
            Me.jfields_LinesGraphicItem()
        Me.f_points = New Points()
        Try
            Me.init()
            Me.f_active = True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Sub New(ByVal linesNode As Node)
            Me.jfields_LinesGraphicItem()
        Me.f_points = New Points()
        Me.init()
        Me.f_active = False
        Dim lineNodes As BasicArrayList = DomHelper.getInstance().getWithoutTextNodes(linesNode.getChildNodes())
        Dim numberOfLines As Integer = lineNodes.size()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfLines
            Dim lineNode As Node = CType(lineNodes.[get](index), Node)
            Dim pointNodes As BasicArrayList = DomHelper.getInstance().getWithoutTextNodes(lineNode.getChildNodes())
            Dim pointOneNode As Node = DomHelper.getInstance().searchNodeList(PointsDomUtil.getInstance().f_POINTONE, pointNodes)
            Me.addPoint(pointOneNode.getChildNodes())
            If index = (numberOfLines - 1) Then
                Dim pointTwoNode As Node = DomHelper.getInstance().searchNodeList(PointsDomUtil.getInstance().f_POINTTWO, pointNodes)
                Me.addPoint(pointTwoNode.getChildNodes())
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If numberOfLines = 0 Then
            Throw JR.toThrow(New JException("Lines node does not contain a line"))
        End If
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.f_treeNode = New DefaultMutableTreeNode(JR.str(PointsDomUtil.getInstance().f_LINES) & JR.str(LinesGraphicItem.f_item))
        LinesGraphicItem.f_item += 1
        Me.f_points.init()
        Me.f_pointTreeNodeVector = New BasicArrayListD()
        Me.f_fulcrumPoint = PointFactory.getInstance().createXY(0, 0)
        End Sub
    

        Public Overridable Overloads Sub translate(ByVal x As Integer, ByVal y As Integer)
        StatusFactory.getInstance().setStatus("Translating: " & JR.str(Me.f_points.getPoints()))
        Dim basicGraphicsPipeline_ As BasicGraphicsPipeline = New BasicGraphicsPipeline(Me.f_points.getPoints())
        basicGraphicsPipeline_.translate(x, y)
        Me.f_points = New Points()
        Me.f_points.addPoints(basicGraphicsPipeline_.getMatrix())
        End Sub
    

        Public Overridable Overloads Sub setRotate(ByVal theta As Double)
        Do While theta > (2 * JMath.f_PI)
            theta = theta - (2 * JMath.f_PI)
        jcontinue2:
        Loop
        jbreak2:
        Do While theta < 0
            theta = theta + (2 * JMath.f_PI)
        jcontinue3:
        Loop
        jbreak3:
        Me.f_theta = theta
        End Sub
    

        Public Overridable Overloads Sub addRotate(ByVal theta As Double)
        Me.setRotate(Me.f_theta + theta)
        End Sub
    

        Public Overridable Overloads Sub setAngle(ByVal angle As Double)
        Me.setRotate(JMath.toRadians(angle))
        End Sub
    

        Public Overridable Overloads Sub addAngle(ByVal angle As Double)
        Me.setRotate(Me.f_theta + JMath.toRadians(angle))
        End Sub
    

        Public Overridable Overloads Function getTreeNode() As MutableTreeNode
        Return CType(Me.f_treeNode, MutableTreeNode)
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return LinesGraphicItem.f_NAME
        End Function
    

        Public Shared Overloads Function getStaticName() As String
        Return LinesGraphicItem.f_NAME
        End Function
    

        Public Overloads Sub addPoint(ByVal pointNodes As NodeList)
        Dim list As BasicArrayList = DomHelper.getInstance().getWithoutTextNodes(pointNodes)
        Dim xNode As Node = DomHelper.getInstance().searchNodeList(PositionStrings.getInstance().f_X, list)
        Dim xTextNode As Node = xNode.getFirstChild()
        Dim xInteger As Object = JR.boxInteger(xTextNode.getNodeValue())
        Dim yNode As Node = DomHelper.getInstance().searchNodeList(PositionStrings.getInstance().f_Y, list)
        Dim yTextNode As Node = yNode.getFirstChild()
        Dim yInteger As Object = JR.boxInteger(yTextNode.getNodeValue())
        Dim point_ As GPoint = PointFactory.getInstance().createXY(JR.intValue(xInteger), JR.intValue(yInteger))
        Me.addPoint(point_)
        End Sub
    

        Public Overridable Overloads Sub addPoint(ByVal point_ As GPoint)
        Me.f_points.getPoints().add(point_)
        Me.f_logUtil.putF(JR.toString(point_), Me, "addPoint")
        Me.f_pointTreeNodeVector.add(New DefaultMutableTreeNode(JR.toString(point_)))
        Me.f_treeNode.add(CType(Me.f_pointTreeNodeVector.[get](Me.f_pointTreeNodeVector.size() - 1), DefaultMutableTreeNode))
        End Sub
    

        Public Overridable Overloads Function removePoint() As GPoint
        Dim point_ As GPoint = Nothing
        If Me.f_points.getSize() > 0 Then
            Dim lastPoint As Integer = Me.f_points.getSize() - 1
            point_ = CType(Me.f_points.getPoints().removeAt(lastPoint), GPoint)
            Dim index As Integer = Me.f_pointTreeNodeVector.size() - 1
            If index > 0 Then
                Me.f_treeNode.remove(CType(Me.f_pointTreeNodeVector.[get](index), DefaultMutableTreeNode))
                Me.f_pointTreeNodeVector.remove(index)
            End If
        End If
        Return point_
        End Function
    

        Public Overridable Overloads Function isActive() As Boolean
        Return Me.f_active
        End Function
    

        Public Overridable Overloads Sub deactivate()
        Me.f_active = False
        End Sub
    

        Public Overridable Overloads Sub activate()
        Me.f_active = True
        End Sub
    

        Public Overridable Overloads Sub duplicatePoints(ByVal list As BasicArrayList)
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim point_ As GPoint = CType(list.[get](index), GPoint)
            If point_ IsNot Nothing Then
                Me.f_points.getPoints().add(PointFactory.getInstance().createXY(point_.getX(), point_.getY()))
                Me.f_pointTreeNodeVector.add(New DefaultMutableTreeNode(JR.toString(point_)))
                Me.f_treeNode.add(CType(Me.f_pointTreeNodeVector.[get](Me.f_pointTreeNodeVector.size() - 1), DefaultMutableTreeNode))
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overridable Overloads Function duplicate() As GraphicItemInterface
        Dim linesGraphicItem_ As LinesGraphicItem = New LinesGraphicItem()
        linesGraphicItem_.duplicatePoints(Me.f_points.getPoints())
        linesGraphicItem_.deactivate()
        Return linesGraphicItem_
        End Function
    

        Public Overridable Overloads Function getAngle() As Double
        Return JMath.toDegrees(Me.f_theta)
        End Function
    

        Public Overridable Overloads Sub setFulcrumPoint(ByVal point_ As GPoint)
        Me.f_fulcrumPoint = point_
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal g As Graphics, ByVal canvasAngle As Object, ByVal dimension As IntegerDimension, ByVal x As Integer, ByVal y As Integer)
        Try
            Dim graphics_ As Graphics2D = CType(g, Graphics2D)
            graphics_.setColor(Me.getColor())
            graphics_.setStroke(New BasicStroke(x))
            If Me.isActive() AndAlso (Me.f_currentMousePoint IsNot Nothing) Then
                Me.f_points.getPoints().add(Me.f_currentMousePoint)
            End If
            Dim tempPointVector As BasicArrayList = PointsUtil.getInstance().doTransforms(Me.f_points.getPoints(), canvasAngle, PointFactory.getInstance().createXY(dimension.getWidth(), dimension.getHeight()))
            If Me.isActive() AndAlso (Me.f_currentMousePoint IsNot Nothing) Then
                Me.f_currentMousePoint = CType(Me.f_points.getPoints().removeAt(Me.f_points.getSize() - 1), GPoint)
            End If
            Dim size As Integer = tempPointVector.size()
            Dim firstPoint As GPoint = Nothing
            If size > 0 Then
                firstPoint = CType(tempPointVector.[get](0), GPoint)
            End If
            If True Then
            Dim index As Integer = 1
            Do While index < size
                Dim secondPoint As GPoint = CType(tempPointVector.[get](index), GPoint)
                graphics_.drawLine((firstPoint.getX() * x) - (x \ 4), (firstPoint.getY() * y) - (y \ 4), (secondPoint.getX() * x) - (x \ 4), (secondPoint.getY() * y) - (y \ 4))
                firstPoint = secondPoint
            jcontinue5:
                index += 1
            Loop
            End If
            jbreak5:
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "mouseMoved", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function toDom(ByVal canvasDom_ As CanvasDom) As Node
        Return PointsDomUtil.getInstance().toDom(canvasDom_, Me.f_points.getPoints())
        End Function
    

        Public Overridable Overloads Function isValid() As Boolean
        Return Me.f_points.isValid()
        End Function
    

        Public Overridable Overloads Function getPointsInterface() As Points
        Return Me.f_points
        End Function
    

        Public Overridable Overloads Sub setPointsInterface(ByVal points_ As Points)
        Me.f_points = points_
        End Sub
    

        Public Overridable Overloads Function getColor() As Color
        Return Me.f_color
        End Function
    

        Public Overridable Overloads Sub setColor(ByVal color_ As Color)
        Me.f_color = color_
        End Sub
    

        Public Overridable Overloads Sub mouseClicked(ByVal mouseEvent_ As MouseEvent, ByVal x As Integer, ByVal y As Integer)
        Try
            Dim mousePoint As GPoint = PointFactory.getInstance().createXY(mouseEvent_.getPoint().f_x, mouseEvent_.getPoint().f_y)
            If JR.same((mouseEvent_.getModifiers() And mouseEvent_.f_BUTTON1_MASK), mouseEvent_.f_BUTTON1_MASK) Then
                Dim point_ As GPoint = PointFactory.getInstance().createXY(mousePoint.getX() \ x, mousePoint.getY() \ y)
                StatusFactory.getInstance().setStatus("Line Point Added: " & JR.str(JR.toString(point_)))
                Me.addPoint(point_)
            ElseIf JR.same((mouseEvent_.getModifiers() And mouseEvent_.f_BUTTON3_MASK), mouseEvent_.f_BUTTON3_MASK) Then
                StatusFactory.getInstance().setStatus("Line Point Removed")
                Me.removePoint()
            End If
            Me.f_currentMousePoint = mousePoint
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "mouseMoved", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub mouseEntered(ByVal mouseEvent_ As MouseEvent)
        End Sub
    

        Public Overridable Overloads Sub mouseExited(ByVal mouseEvent_ As MouseEvent)
        End Sub
    

        Public Overridable Overloads Sub mousePressed(ByVal mouseEvent_ As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        End Sub
    

        Public Overridable Overloads Sub mouseReleased(ByVal mouseEvent_ As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        End Sub
    

        Public Overridable Overloads Sub mouseDragged(ByVal mouseEvent_ As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        End Sub
    

        Public Overridable Overloads Sub mouseMoved(ByVal mouseEvent_ As MouseEvent, ByVal x As Integer, ByVal y As Integer)
        Try
            Dim mousePoint As GPoint = PointFactory.getInstance().createXY(mouseEvent_.getPoint().f_x, mouseEvent_.getPoint().f_y)
            Dim point_ As GPoint = PointFactory.getInstance().createXY(mousePoint.getX() \ x, mousePoint.getY() \ y)
            Me.f_currentMousePoint = point_
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "mouseMoved", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub keyPressed(ByVal keyEvent_ As KeyEvent)
        Try
            Dim keyCode As Integer = keyEvent_.getKeyCode()
            If keyCode = keyEvent_.f_VK_ESCAPE Then
                StatusFactory.getInstance().setStatus("Deactivated")
                Me.deactivate()
            ElseIf keyCode = keyEvent_.f_VK_UP Then
                Me.translate(0, -1)
            ElseIf keyCode = keyEvent_.f_VK_DOWN Then
                Me.translate(0, 1)
            ElseIf keyCode = keyEvent_.f_VK_LEFT Then
                Me.translate(-1, 0)
            ElseIf keyCode = keyEvent_.f_VK_RIGHT Then
                Me.translate(1, 0)
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_KEY_PRESSED, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub keyReleased(ByVal keyEvent_ As KeyEvent)
        End Sub
    

        Public Overridable Overloads Sub keyTyped(ByVal keyEvent_ As KeyEvent)
        End Sub

        Private Function jimpl_GraphicItemInterface_getName_1() As String Implements GraphicItemInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_GraphicItemInterface_setColor_2(ByVal jp0 As Color) Implements GraphicItemInterface.setColor
            Me.setColor(jp0)
        End Sub

        Private Function jimpl_GraphicItemInterface_getTreeNode_3() As MutableTreeNode Implements GraphicItemInterface.getTreeNode
            Return Me.getTreeNode()
        End Function

        Private Function jimpl_GraphicItemInterface_getPointsInterface_4() As Points Implements GraphicItemInterface.getPointsInterface
            Return Me.getPointsInterface()
        End Function

        Private Sub jimpl_GraphicItemInterface_setPointsInterface_5(ByVal jp0 As Points) Implements GraphicItemInterface.setPointsInterface
            Me.setPointsInterface(jp0)
        End Sub

        Private Function jimpl_GraphicItemInterface_isValid_6() As Boolean Implements GraphicItemInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_GraphicItemInterface_isActive_7() As Boolean Implements GraphicItemInterface.isActive
            Return Me.isActive()
        End Function

        Private Sub jimpl_GraphicItemInterface_deactivate_8() Implements GraphicItemInterface.deactivate
            Me.deactivate()
        End Sub

        Private Sub jimpl_GraphicItemInterface_activate_9() Implements GraphicItemInterface.activate
            Me.activate()
        End Sub

        Private Sub jimpl_GraphicItemInterface_setFulcrumPoint_10(ByVal jp0 As GPoint) Implements GraphicItemInterface.setFulcrumPoint
            Me.setFulcrumPoint(jp0)
        End Sub

        Private Sub jimpl_GraphicItemInterface_translate_11(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GraphicItemInterface.translate
            Me.translate(jp0, jp1)
        End Sub

        Private Sub jimpl_GraphicItemInterface_setRotate_12(ByVal jp0 As Double) Implements GraphicItemInterface.setRotate
            Me.setRotate(jp0)
        End Sub

        Private Sub jimpl_GraphicItemInterface_addRotate_13(ByVal jp0 As Double) Implements GraphicItemInterface.addRotate
            Me.addRotate(jp0)
        End Sub

        Private Sub jimpl_GraphicItemInterface_setAngle_14(ByVal jp0 As Double) Implements GraphicItemInterface.setAngle
            Me.setAngle(jp0)
        End Sub

        Private Sub jimpl_GraphicItemInterface_addAngle_15(ByVal jp0 As Double) Implements GraphicItemInterface.addAngle
            Me.addAngle(jp0)
        End Sub

        Private Function jimpl_GraphicItemInterface_getAngle_16() As Double Implements GraphicItemInterface.getAngle
            Return Me.getAngle()
        End Function

        Private Sub jimpl_GraphicItemInterface_paint_17(ByVal jp0 As Graphics, ByVal jp1 As Object, ByVal jp2 As IntegerDimension, ByVal jp3 As Integer, ByVal jp4 As Integer) Implements GraphicItemInterface.paint
            Me.paint(jp0, jp1, jp2, jp3, jp4)
        End Sub

        Private Function jimpl_GraphicItemInterface_toDom_18(ByVal jp0 As CanvasDom) As Node Implements GraphicItemInterface.toDom
            Return Me.toDom(jp0)
        End Function

        Private Function jimpl_GraphicItemInterface_removePoint_19() As GPoint Implements GraphicItemInterface.removePoint
            Return Me.removePoint()
        End Function

        Private Sub jimpl_GraphicItemInterface_addPoint_20(ByVal jp0 As GPoint) Implements GraphicItemInterface.addPoint
            Me.addPoint(jp0)
        End Sub

        Private Sub jimpl_GraphicItemInterface_mouseClicked_21(ByVal jp0 As MouseEvent, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GraphicItemInterface.mouseClicked
            Me.mouseClicked(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GraphicItemInterface_mouseEntered_22(ByVal jp0 As MouseEvent) Implements GraphicItemInterface.mouseEntered
            Me.mouseEntered(jp0)
        End Sub

        Private Sub jimpl_GraphicItemInterface_mouseExited_23(ByVal jp0 As MouseEvent) Implements GraphicItemInterface.mouseExited
            Me.mouseExited(jp0)
        End Sub

        Private Sub jimpl_GraphicItemInterface_mousePressed_24(ByVal jp0 As MouseEvent, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GraphicItemInterface.mousePressed
            Me.mousePressed(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GraphicItemInterface_mouseReleased_25(ByVal jp0 As MouseEvent, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GraphicItemInterface.mouseReleased
            Me.mouseReleased(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GraphicItemInterface_mouseDragged_26(ByVal jp0 As MouseEvent, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GraphicItemInterface.mouseDragged
            Me.mouseDragged(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GraphicItemInterface_mouseMoved_27(ByVal jp0 As MouseEvent, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GraphicItemInterface.mouseMoved
            Me.mouseMoved(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GraphicItemInterface_keyPressed_28(ByVal jp0 As KeyEvent) Implements GraphicItemInterface.keyPressed
            Me.keyPressed(jp0)
        End Sub

        Private Sub jimpl_GraphicItemInterface_keyReleased_29(ByVal jp0 As KeyEvent) Implements GraphicItemInterface.keyReleased
            Me.keyReleased(jp0)
        End Sub

        Private Sub jimpl_GraphicItemInterface_keyTyped_30(ByVal jp0 As KeyEvent) Implements GraphicItemInterface.keyTyped
            Me.keyTyped(jp0)
        End Sub

        Private Function jimpl_GraphicItemInterface_duplicate_31() As GraphicItemInterface Implements GraphicItemInterface.duplicate
            Return Me.duplicate()
        End Function
    End Class

End Namespace

