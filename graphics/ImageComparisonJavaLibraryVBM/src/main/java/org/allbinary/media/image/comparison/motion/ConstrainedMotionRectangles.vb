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
    

        Public Sub New(ByVal motionRectangleConstraintsInterface As MotionRectangleConstraintsInterface, ByVal motionRectangles As MotionRectangles)
            MyBase.New(ConstrainedMotionRectangles.f_NAME, motionRectangles.getImageComparisonResult())
            Me.jfields_ConstrainedMotionRectangles()
        
        Me.setMotionRectangleConstraintsInterface(motionRectangleConstraintsInterface)
        End Sub
    

        Public Overridable Overloads Sub applyMotionRectangleConstraints(ByVal motionRectangles As MotionRectangles)
        Me.f_logUtil.putF("Start - Size Before: " & JR.str(motionRectangles.getVector().size()), Me, "applyMotionRectangleConstraints")
        Dim bufferedImageArray As BufferedImage() = motionRectangles.getImageComparisonResult().getBufferedImages()
        Dim bufferedImage As BufferedImage = bufferedImageArray(1)
        Dim vector As BasicArrayList = New BasicArrayListD()
        Dim vector2 As BasicArrayList = motionRectangles.getVector()
        Dim size As Integer = vector2.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim motionRectangle As MotionRectangle = CType(vector2.[get](index), MotionRectangle)
            Dim rectangle As Rectangle = motionRectangle.getRectangle()
            Dim isTooSmall As Boolean = Me.getMotionRectangleConstraintsInterface().isTooSmall(rectangle)
            If isTooSmall Then
                GoTo jcontinue1
            End If
            Dim isAreaTooSmall As Boolean = Me.getMotionRectangleConstraintsInterface().isAreaTooSmall(rectangle)
            If isAreaTooSmall Then
                GoTo jcontinue1
            End If
            Dim isTooBig As Boolean = Me.getMotionRectangleConstraintsInterface().isTooBig(rectangle)
            If isTooBig Then
                GoTo jcontinue1
            End If
            Dim isValid As Boolean = Me.getMotionRectangleConstraintsInterface().isValid(Me.getImageComparisonResult().getFrameTwo(), bufferedImage, motionRectangle.getRectangle())
            If Not (isValid) Then
                GoTo jcontinue1
            End If
            If (((Not (isTooSmall)) AndAlso (Not (isAreaTooSmall))) AndAlso (Not (isTooBig))) AndAlso isValid Then
            vector.add(motionRectangle)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.setVector(vector)
        End Sub
    

        Public Overridable Overloads Function getMotionRectangleConstraintsInterface() As MotionRectangleConstraintsInterface
        Return Me.f_motionRectangleConstraintsInterface
        End Function
    

        Public Overridable Overloads Sub setMotionRectangleConstraintsInterface(ByVal motionRectangleConstraintsInterface As MotionRectangleConstraintsInterface)
        Me.f_motionRectangleConstraintsInterface = motionRectangleConstraintsInterface
        End Sub
    End Class

End Namespace

