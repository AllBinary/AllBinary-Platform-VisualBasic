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

    Public Interface GraphicItemInterface
        Overloads Function getName() As String
        Overloads Sub setColor(ByVal color As Color)
        Overloads Function getTreeNode() As MutableTreeNode
        Overloads Function getPointsInterface() As Points
        Overloads Sub setPointsInterface(ByVal points As Points)
        Overloads Function isValid() As Boolean
        Overloads Function isActive() As Boolean
        Overloads Sub deactivate()
        Overloads Sub activate()
        Overloads Sub setFulcrumPoint(ByVal point As GPoint)
        Overloads Sub translate(ByVal x As Integer, ByVal y As Integer)
        Overloads Sub setRotate(ByVal theta As Double)
        Overloads Sub addRotate(ByVal theta As Double)
        Overloads Sub setAngle(ByVal angle As Double)
        Overloads Sub addAngle(ByVal angle As Double)
        Overloads Function getAngle() As Double
        Overloads Sub paint(ByVal g As Graphics, ByVal canvasAngle As Object, ByVal dimension As IntegerDimension, ByVal x As Integer, ByVal y As Integer)
        Overloads Function toDom(ByVal canvasDom As CanvasDom) As Node
        Overloads Function removePoint() As GPoint
        Overloads Sub addPoint(ByVal point As GPoint)
        Overloads Sub mouseClicked(ByVal mouseEvent As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        Overloads Sub mouseEntered(ByVal mouseEvent As MouseEvent)
        Overloads Sub mouseExited(ByVal mouseEvent As MouseEvent)
        Overloads Sub mousePressed(ByVal mouseEvent As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        Overloads Sub mouseReleased(ByVal mouseEvent As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        Overloads Sub mouseDragged(ByVal mouseEvent As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        Overloads Sub mouseMoved(ByVal mouseEvent As MouseEvent, ByVal xPixelsPerCell As Integer, ByVal yPixelsPerCell As Integer)
        Overloads Sub keyPressed(ByVal keyEvent As KeyEvent)
        Overloads Sub keyReleased(ByVal keyEvent As KeyEvent)
        Overloads Sub keyTyped(ByVal keyEvent As KeyEvent)
        Overloads Function duplicate() As GraphicItemInterface
    End Interface

End Namespace

