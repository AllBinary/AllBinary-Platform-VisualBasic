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

    Public Class VectorAnimationUtil
        Public Shared f_instance As VectorAnimationUtil

        Shared Sub New()
            VectorAnimationUtil.f_instance = New VectorAnimationUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As VectorAnimationUtil
        Return VectorAnimationUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function toAnimationArrayFromListOfPointListWithPointsPerFrame(ByVal vector As BasicArrayList, ByVal pointsPerFrame As Integer) As Integer()()()
        Dim size As Integer = vector.size()
        Dim points As Integer()()() = JR.newArray3(Of Integer)(size, pointsPerFrame, 2)
        Dim nextBasicArrayList As BasicArrayList = Nothing
        Dim framePoints As Integer()() = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            nextBasicArrayList = CType(vector.f_objectArray(index), BasicArrayList)
            framePoints = Me.toFrameArrayFromPointBasicArrayList(nextBasicArrayList)
            If True Then
            Dim pointIndex As Integer = 0
            Do While pointIndex < framePoints.Length
                points(index)(pointIndex)(0) = framePoints(pointIndex)(0)
                points(index)(pointIndex)(1) = framePoints(pointIndex)(1)
            jcontinue2:
                pointIndex += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return points
        End Function
    

        Public Overridable Overloads Function toAnimationArrayFromListOfPointList(ByVal vector As BasicArrayList) As Integer()()()
        Dim size As Integer = vector.size()
        Dim points As Integer()()() = JR.newArray3(Of Integer)(size, 0, 0)
        Dim nextBasicArrayList As BasicArrayList = Nothing
        Dim framePoints As Integer()() = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            nextBasicArrayList = CType(vector.f_objectArray(index), BasicArrayList)
            framePoints = Me.toFrameArrayFromPointBasicArrayList(nextBasicArrayList)
            points(index) = JR.newArray2(Of Integer)(framePoints.Length, 2)
            If True Then
            Dim pointIndex As Integer = 0
            Do While pointIndex < framePoints.Length
                points(index)(pointIndex)(0) = framePoints(pointIndex)(0)
                points(index)(pointIndex)(1) = framePoints(pointIndex)(1)
            jcontinue4:
                pointIndex += 1
            Loop
            End If
            jbreak4:
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return points
        End Function
    

        Public Overridable Overloads Function toFrameArrayFromPointBasicArrayList(ByVal list As BasicArrayList) As Integer()()
        Dim points As Integer()() = JR.newArray2(Of Integer)(list.size(), 2)
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim nextPoint As GPoint = CType(list.f_objectArray(index), GPoint)
            points(index)(0) = nextPoint.getX()
            points(index)(1) = nextPoint.getY()
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return points
        End Function
    End Class

End Namespace

