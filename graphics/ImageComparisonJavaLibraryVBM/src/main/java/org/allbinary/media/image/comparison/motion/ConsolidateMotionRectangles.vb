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

    Public Class ConsolidateMotionRectangles
        Inherits MotionRectangles
        Public f_logUtil As LogUtil
        Public Const f_NAME As String = "consolidatedMotionRectangles_"

        Private Sub jfields_ConsolidateMotionRectangles()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal motionRectangles_ As MotionRectangles)
            MyBase.New(ConsolidateMotionRectangles.f_NAME, motionRectangles_.getImageComparisonResult())
            Me.jfields_ConsolidateMotionRectangles()
        
        Dim vector_ As BasicArrayList = motionRectangles_.getVector()
        Dim size As Integer = vector_.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim motionRectangle_ As MotionRectangle = CType(vector_.[get](index), MotionRectangle)
            vector_.add(motionRectangle_.clone())
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.consolidateMotionRectangles()
        End Sub
    

        Public Overloads Sub consolidateMotionRectangles()
        Dim vector_ As BasicArrayList = Me.getVector()
        Me.f_logUtil.putF("Start - Size Before: " & JR.str(vector_.size()), Me, "consolidateMotionRectangleConstraints")
        Dim removeVector As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = vector_.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim motionRectangle_ As MotionRectangle = CType(vector_.[get](index), MotionRectangle)
            If True Then
            Dim i As Integer = index + 1
            Do While i < vector_.size()
                Dim motionRectangle2 As MotionRectangle = CType(vector_.[get](i), MotionRectangle)
                Dim rectangle_ As Rectangle = motionRectangle_.getRectangle()
                Dim rectangle2 As Rectangle = motionRectangle2.getRectangle()
                Dim x2 As Integer = rectangle_.f_x + rectangle_.f_width
                Dim y2 As Integer = rectangle_.f_y + rectangle_.f_height
                Dim rightX As Integer = rectangle2.f_x + rectangle2.f_width
                Dim bottomY As Integer = rectangle2.f_y + rectangle2.f_height
                If (((rectangle_.f_x <= rectangle2.f_x) AndAlso (rectangle_.f_y <= rectangle2.f_y)) AndAlso (x2 >= rightX)) AndAlso (y2 >= bottomY) Then
                    removeVector.add(motionRectangle2)
                End If
            jcontinue3:
                i += 1
            Loop
            End If
            jbreak3:
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.remove(removeVector)
        End Sub
    

        Public Overloads Sub remove(ByVal removeVector As BasicArrayList)
        Dim vector_ As BasicArrayList = Me.getVector()
        Dim size As Integer = removeVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            vector_.remove(removeVector.[get](index))
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub
    End Class

End Namespace

