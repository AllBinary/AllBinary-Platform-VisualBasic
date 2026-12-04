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

    Public Class HealthBarThreedAnimation
        Inherits HealthBarAnimation
        Public f_rectangle As Rectangle
        Public f_basicColorFactory As BasicColorFactory
        Public f_object3dProcessor As Object3dProcessor

        Private Sub jfields_HealthBarThreedAnimation()
            Me.f_basicColorFactory = BasicColorFactory.getInstance()
            Me.f_object3dProcessor = Object3dProcessorUtil.getInstance().getInstanceObject3dProcessor()
        End Sub
    

        Public Sub New(ByVal layerInterface_ As AllBinaryLayer, ByVal location As Integer)
            MyBase.New(layerInterface_, location)
            Me.jfields_HealthBarThreedAnimation()
        
        Me.f_basicColor = Me.f_basicColorFactory.f_GREEN
        Me.f_colorP = Me.f_basicColor.intValue()
        Me.f_rectangle = New Rectangle(0, 0, 1, 1, Me.f_basicColor)
        Me.f_rectangle.setDoubleSidedEnabled(True)
        Me.f_rectangle.setNormalsEnabled(False)
        Me.f_rectangle.setTexturesEnabled(False)
        End Sub
    

        Public Overloads Sub updateColor()
        Dim colorBufferList_ As ColorBufferList = Me.f_rectangle.getVertices().getColor4BufferList()
        Dim size As Integer = colorBufferList_.size()
        If True Then
        Dim index As Integer = size
        Do While (JR.preDec(index)) >= 0
            colorBufferList_.[set](index, Me.f_basicColor)
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Sub updateSize()
        Dim number3dBufferList_ As Number3dBufferList = Me.f_rectangle.getVertices().getPointsOnFacesNumber3dBufferList()
        Dim width As Integer = Me.f_x2
        Dim height As Integer = Me.f_thickness * 2
        Dim segsH As Integer = 1
        Dim segsW As Integer = 1
        Dim row As Integer = 0
        Dim col As Integer = 0
        Dim w As Single = width \ segsW
        Dim h As Single = height \ segsH
        Dim width5 As Single = width / 2.0F
        Dim height5 As Single = height / 2.0F
        Dim index As Integer = 0
        row = 0
        Do While row <= segsH
            col = 0
            Do While col <= segsW
                number3dBufferList_.[set](JR.postInc(index), ((CSng(col)) * w) - width5, ((CSng(row)) * h) - height5, 0.0F)
            jcontinue3:
                col += 1
            Loop
            jbreak3:
        jcontinue2:
            row += 1
        Loop
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub onHealthChange(ByVal newX2 As Integer)
        MyBase.onHealthChange(newX2)
        Me.updateColor()
        Me.updateSize()
        End Sub
    

        Public Overloads Overrides Sub paintThreedXYZ(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Dim openGLESGraphics_ As OpenGLESGraphics = CType(graphics_, OpenGLESGraphics)
        Dim gl_ As GL10 = openGLESGraphics_.getGl10()
        Dim viewPosition As ViewPositionBase = Me.f_allbinaryLayer.getViewPosition()
        Dim positionNumber3d As Number3d = Me.f_rectangle.getPosition()
        positionNumber3d.f_x = -((CSng(viewPosition.getX())))
        positionNumber3d.f_z = -((CSng(viewPosition.getY())))
        positionNumber3d.f_y = viewPosition.getZ() + Me.f_allbinaryLayer.getHeight()
        Me.f_object3dProcessor.drawObject(gl_, Me.f_rectangle)
        End Sub
    End Class

End Namespace

