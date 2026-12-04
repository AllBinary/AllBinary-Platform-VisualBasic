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

    Public Class SelectionTool
        Implements GraphicItemInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_canvasJPanel As CanvasJPanel
        Public f_active As Boolean
        Public f_controlIdDown As Boolean
        Public f_rectColor As Color
        Public f_startPoint As GPoint
        Public f_endPoint As GPoint
        Public Const f_NAME As String = "Selection Tool"

        Private Sub jfields_SelectionTool()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_active = True
            Me.f_rectColor = New Color(BasicColorFactory.getInstance().f_RED.intValue())
            Me.f_startPoint = PointFactory.getInstance().f_ZERO_ZERO
            Me.f_endPoint = Me.f_startPoint
        End Sub
    

        Public Sub New(ByVal canvasJPanel_ As CanvasJPanel)
            Me.jfields_SelectionTool()
        Me.f_canvasJPanel = canvasJPanel_
        End Sub
    

        Public Overridable Overloads Sub setColor(ByVal color_ As Color)
        End Sub
    

        Public Overridable Overloads Function getTreeNode() As MutableTreeNode
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getPointsInterface() As Points
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub setPointsInterface(ByVal points_ As Points)
        End Sub
    

        Public Overridable Overloads Function isValid() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function isActive() As Boolean
        Return Me.f_active
        End Function
    

        Public Overridable Overloads Sub deactivate()
        End Sub
    

        Public Overridable Overloads Sub activate()
        End Sub
    

        Public Overridable Overloads Sub setFulcrumPoint(ByVal point_ As GPoint)
        End Sub
    

        Public Overridable Overloads Sub translate(ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overridable Overloads Sub setRotate(ByVal theta As Double)
        End Sub
    

        Public Overridable Overloads Sub addRotate(ByVal theta As Double)
        End Sub
    

        Public Overridable Overloads Sub setAngle(ByVal angle As Double)
        End Sub
    

        Public Overridable Overloads Sub addAngle(ByVal angle As Double)
        End Sub
    

        Public Overridable Overloads Function getAngle() As Double
        Return 0
        End Function
    

        Public Overloads Sub makeSelection()
        Dim xRect As Integer = Me.getXRect()
        Dim xRect2 As Integer = JMath.abs(Me.f_endPoint.getX() - Me.f_startPoint.getX()) + xRect
        Dim yRect As Integer = Me.getYRect()
        Dim yRect2 As Integer = JMath.abs(Me.f_endPoint.getY() - Me.f_startPoint.getY()) + yRect
        Dim hashMap As HashMap = Me.f_canvasJPanel.getGraphicItemHashMap()
        Dim graphicItemArray As Object() = hashMap.keySet().toArray()
        Dim size As Integer = graphicItemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item As GraphicItemInterface = CType(hashMap.[get](graphicItemArray(index)), GraphicItemInterface)
            If JR.sameString(item.getName(), LinesGraphicItem.getStaticName()) Then
                If RectangleCollisionPointUtil.allPointsInsideCell(xRect, yRect, xRect2, yRect2, item.getPointsInterface().getPoints(), Me.f_canvasJPanel.getXPixelsPerWorkAreaPixel(), Me.f_canvasJPanel.getYPixelsPerWorkAreaPixel()) Then
                    item.setColor(Color.f_YELLOW)
                    item.activate()
                ElseIf Not (Me.f_controlIdDown) Then
                    item.setColor(Color.f_WHITE)
                    item.deactivate()
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getXRect() As Integer
        Dim xDiff As Integer = Me.f_endPoint.getX() - Me.f_startPoint.getX()
        Dim xRect As Integer = Me.f_startPoint.getX()
        If xDiff < 0 Then
            xRect = Me.f_endPoint.getX()
        End If
        Return xRect
        End Function
    

        Public Overridable Overloads Function getYRect() As Integer
        Dim yDiff As Integer = Me.f_endPoint.getY() - Me.f_startPoint.getY()
        Dim yRect As Integer = Me.f_startPoint.getY()
        If yDiff < 0 Then
            yRect = Me.f_endPoint.getY()
        End If
        Return yRect
        End Function
    

        Public Overridable Overloads Sub paint(ByVal g As Graphics, ByVal canvasAngle As Object, ByVal dimension As IntegerDimension, ByVal x As Integer, ByVal y As Integer)
        g.setColor(Me.f_rectColor)
        Dim xRect As Integer = Me.getXRect()
        Dim width As Integer = JMath.abs(Me.f_endPoint.getX() - Me.f_startPoint.getX())
        Dim yRect As Integer = Me.getYRect()
        Dim height As Integer = JMath.abs(Me.f_endPoint.getY() - Me.f_startPoint.getY())
        g.drawRect(xRect, yRect, width, height)
        End Sub
    

        Public Overridable Overloads Function toDom(ByVal canvasDom_ As CanvasDom) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function removePoint() As GPoint
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub addPoint(ByVal point_ As GPoint)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return SelectionTool.f_NAME
        End Function
    

        Public Shared Overloads Function getStaticName() As String
        Return SelectionTool.f_NAME
        End Function
    

        Public Overridable Overloads Sub mouseClicked(ByVal mouseEvent_ As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        End Sub
    

        Public Overridable Overloads Sub mouseMoved(ByVal mouseEvent_ As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        End Sub
    

        Public Overridable Overloads Sub mouseEntered(ByVal mouseEvent_ As MouseEvent)
        End Sub
    

        Public Overridable Overloads Sub mouseExited(ByVal mouseEvent_ As MouseEvent)
        End Sub
    

        Public Overridable Overloads Sub mousePressed(ByVal mouseEvent_ As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, MouseStrings.getInstance().f_MOUSE_PRESSED)
        Me.f_startPoint = PointFactory.getInstance().createXY(mouseEvent_.getX(), mouseEvent_.getY())
        Me.f_endPoint = Me.f_startPoint
        End Sub
    

        Public Overridable Overloads Sub mouseReleased(ByVal mouseEvent_ As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, MouseStrings.getInstance().f_MOUSE_RELEASED)
        Me.f_endPoint = PointFactory.getInstance().createXY(mouseEvent_.getX(), mouseEvent_.getY())
        Me.f_active = False
        Me.makeSelection()
        End Sub
    

        Public Overridable Overloads Sub mouseDragged(ByVal mouseEvent_ As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        Me.f_endPoint = PointFactory.getInstance().createXY(mouseEvent_.getX(), mouseEvent_.getY())
        End Sub
    

        Public Overridable Overloads Sub keyPressed(ByVal keyEvent_ As KeyEvent)
        If JR.same(keyEvent_.getKeyCode(), keyEvent_.f_VK_CONTROL) Then
            Me.f_controlIdDown = True
        End If
        End Sub
    

        Public Overridable Overloads Sub keyReleased(ByVal keyEvent_ As KeyEvent)
        If JR.same(keyEvent_.getKeyCode(), keyEvent_.f_VK_CONTROL) Then
            Me.f_controlIdDown = False
        End If
        End Sub
    

        Public Overridable Overloads Sub keyTyped(ByVal keyEvent_ As KeyEvent)
        End Sub
    

        Public Overridable Overloads Function duplicate() As GraphicItemInterface
        Return Nothing
        End Function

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

