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

    Public Class ConstrainedMotionRectangles
        Inherits MotionRectangles
        Public f_logUtil As LogUtil
        Public f_motionRectangleConstraintsInterface As MotionRectangleConstraintsInterface
        Public Const f_NAME As String = "constrainedMotionRectangles_"

        Private Sub jfields_ConstrainedMotionRectangles()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal motionRectangleConstraintsInterface_ As MotionRectangleConstraintsInterface, ByVal motionRectangles_ As MotionRectangles)
            MyBase.New(ConstrainedMotionRectangles.f_NAME, motionRectangles_.getImageComparisonResult())
            Me.jfields_ConstrainedMotionRectangles()
        
        Me.setMotionRectangleConstraintsInterface(motionRectangleConstraintsInterface_)
        End Sub
    

        Public Overridable Overloads Sub applyMotionRectangleConstraints(ByVal motionRectangles_ As MotionRectangles)
        Me.f_logUtil.putF("Start - Size Before: " & JR.str(motionRectangles_.getVector().size()), Me, "applyMotionRectangleConstraints")
        Dim bufferedImageArray As BufferedImage() = motionRectangles_.getImageComparisonResult().getBufferedImages()
        Dim bufferedImage As BufferedImage = bufferedImageArray(1)
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        Dim vector2 As BasicArrayList = motionRectangles_.getVector()
        Dim size As Integer = vector2.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim motionRectangle_ As MotionRectangle = CType(vector2.[get](index), MotionRectangle)
            Dim rectangle_ As Rectangle = motionRectangle_.getRectangle()
            Dim isTooSmall As Boolean = Me.getMotionRectangleConstraintsInterface().isTooSmall(rectangle_)
            If isTooSmall Then
                GoTo jcontinue1
            End If
            Dim isAreaTooSmall As Boolean = Me.getMotionRectangleConstraintsInterface().isAreaTooSmall(rectangle_)
            If isAreaTooSmall Then
                GoTo jcontinue1
            End If
            Dim isTooBig As Boolean = Me.getMotionRectangleConstraintsInterface().isTooBig(rectangle_)
            If isTooBig Then
                GoTo jcontinue1
            End If
            Dim isValid As Boolean = Me.getMotionRectangleConstraintsInterface().isValid(Me.getImageComparisonResult().getFrameTwo(), bufferedImage, motionRectangle_.getRectangle())
            If Not (isValid) Then
                GoTo jcontinue1
            End If
            If (((Not (isTooSmall)) AndAlso (Not (isAreaTooSmall))) AndAlso (Not (isTooBig))) AndAlso isValid Then
            vector_.add(motionRectangle_)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.setVector(vector_)
        End Sub
    

        Public Overridable Overloads Function getMotionRectangleConstraintsInterface() As MotionRectangleConstraintsInterface
        Return Me.f_motionRectangleConstraintsInterface
        End Function
    

        Public Overridable Overloads Sub setMotionRectangleConstraintsInterface(ByVal motionRectangleConstraintsInterface_ As MotionRectangleConstraintsInterface)
        Me.f_motionRectangleConstraintsInterface = motionRectangleConstraintsInterface_
        End Sub
    End Class

End Namespace

