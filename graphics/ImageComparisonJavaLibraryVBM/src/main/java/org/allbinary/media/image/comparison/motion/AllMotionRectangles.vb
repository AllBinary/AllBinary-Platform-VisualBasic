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

    Public Class AllMotionRectangles
        Inherits MotionRectangles
        Public Const f_NAME As String = "allMotionRectangles_"
    

        Public Sub New(ByVal imageComparisonResult_ As ImageComparisonResult)
            MyBase.New(AllMotionRectangles.f_NAME, imageComparisonResult_)
        
        Me.createMotionRectangles(imageComparisonResult_)
        End Sub
    

        Public Overloads Sub createMotionRectangles(ByVal imageComparisonInfo As ImageComparisonResult)
        Dim vector As BasicArrayList = imageComparisonInfo.getNonMatchingPixelVector()
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim pixelDelta_ As PixelDelta = CType(vector.[get](index), PixelDelta)
            Me.addPixelDeltaToAMotionRectangle(pixelDelta_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Function addPixelDeltaToExistingMotionRectangle(ByVal pixelDelta_ As PixelDelta) As Boolean
        Dim vector As BasicArrayList = Me.getVector()
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim motionRectangle_ As MotionRectangle = CType(vector.[get](index), MotionRectangle)
            If Me.shouldPixelDeltaPartOfMotionRectangle(motionRectangle_, pixelDelta_) Then
                Dim newWidth As Integer = pixelDelta_.getPoint().getX() - motionRectangle_.getRectangle().f_x
                Dim newHeight As Integer = pixelDelta_.getPoint().getY() - motionRectangle_.getRectangle().f_y
                If newWidth < motionRectangle_.getRectangle().f_width Then
                    newWidth = motionRectangle_.getRectangle().f_width
                End If
                If newHeight < motionRectangle_.getRectangle().f_height Then
                    newHeight = motionRectangle_.getRectangle().f_height
                End If
                motionRectangle_.getRectangle().setSize(newWidth, newHeight)
                Return True
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return False
        End Function
    

        Public Overloads Sub addPixelDeltaToAMotionRectangle(ByVal pixelDelta_ As PixelDelta)
        If Not (Me.addPixelDeltaToExistingMotionRectangle(pixelDelta_)) Then
            Dim newRectangle As Rectangle = New Rectangle(pixelDelta_.getPoint().getX(), pixelDelta_.getPoint().getY(), 1, 1)
            Dim motionRectangle_ As MotionRectangle = New MotionRectangle(newRectangle)
            motionRectangle_.getPixelDeltaVector().add(pixelDelta_)
            Me.getVector().add(motionRectangle_)
        End If
        End Sub
    

        Public Overloads Function shouldPixelDeltaPartOfMotionRectangle(ByVal motionRectangle_ As MotionRectangle, ByVal pixelDelta_ As PixelDelta) As Boolean
        Dim isPixelLeftOfTheRectangle As Boolean = False
        If motionRectangle_.getRectangle().f_y > pixelDelta_.getPoint().getY() Then
            Throw JR.toThrow(New JException("PixelAboveTheRectangle"))
        End If
        If motionRectangle_.getRectangle().f_x > pixelDelta_.getPoint().getX() Then
            isPixelLeftOfTheRectangle = True
        End If
        If Not (isPixelLeftOfTheRectangle) Then
            Return Me.isPixelDeltaLikelyPartOfMotionRectangle(motionRectangle_, pixelDelta_)
        End If
        Return False
        End Function
    

        Public Overloads Function isPixelDeltaLikelyPartOfMotionRectangle(ByVal motionRectangle_ As MotionRectangle, ByVal pixelDelta_ As PixelDelta) As Boolean
        Dim maxX As Integer = motionRectangle_.getRectangle().f_x + motionRectangle_.getRectangle().f_width
        Dim maxY As Integer = motionRectangle_.getRectangle().f_y + motionRectangle_.getRectangle().f_height
        Dim horizontalDistance As Integer = pixelDelta_.getPoint().getX() - maxX
        Dim verticalDistance As Integer = pixelDelta_.getPoint().getY() - maxY
        If (horizontalDistance < Me.f_MAX_PIXEL_DISTANCE_THRESHOLD) AndAlso (verticalDistance < Me.f_MAX_PIXEL_DISTANCE_THRESHOLD) Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

