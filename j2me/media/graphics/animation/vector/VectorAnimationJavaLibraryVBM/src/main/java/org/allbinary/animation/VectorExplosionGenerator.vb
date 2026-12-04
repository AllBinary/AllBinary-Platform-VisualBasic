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

    Public Class VectorExplosionGenerator
        Public f_RANDOM As VectorExplosionType
        Public f_ROTATION As VectorExplosionType
        Public f_vectorAnimationUtil As VectorAnimationUtil
        Public f_randomRotationFactory As RandomRotationFactory
        Public Shared f_instance As VectorExplosionGenerator

        Shared Sub New()
            VectorExplosionGenerator.f_instance = New VectorExplosionGenerator()
        End Sub

        Private Sub jfields_VectorExplosionGenerator()
            Me.f_RANDOM = New VectorExplosionType()
            Me.f_ROTATION = New VectorExplosionType()
            Me.f_vectorAnimationUtil = VectorAnimationUtil.getInstance()
            Me.f_randomRotationFactory = RandomRotationFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As VectorExplosionGenerator
        Return VectorExplosionGenerator.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_VectorExplosionGenerator()
        End Sub
    

        Public Overridable Overloads Function createList(ByVal list As BasicArrayList, ByVal howMuch As Integer, ByVal type As VectorExplosionType) As BasicArrayList
        Dim point_ As GPoint = Nothing
        Dim size As Integer = list.size()
        Dim points As Integer()() = JR.newArray2(Of Integer)(size, 2)
        If True Then
        Dim index As Integer = 0
        Do While index < size
            point_ = CType(list.f_objectArray(index), GPoint)
            points(index)(0) = point_.getX()
            points(index)(1) = point_.getY()
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return Me.createListFromPoints(list, points, howMuch, type)
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal points As Integer()(), ByVal howMuch As Integer, ByVal type As VectorExplosionType) As Integer()()()
        Dim pointsBasicArrayList As BasicArrayList = Me.getInstanceStartFrame(points, howMuch, type, True)
        Dim tempBasicArrayList As BasicArrayList = CType(pointsBasicArrayList.f_objectArray(0), BasicArrayList)
        Dim newPoints As Integer()()() = Me.f_vectorAnimationUtil.toAnimationArrayFromListOfPointListWithPointsPerFrame(pointsBasicArrayList, tempBasicArrayList.size())
        Return newPoints
        End Function
    

        Public Overridable Overloads Function getInstanceStartFrame(ByVal points As Integer()(), ByVal howMuch As Integer, ByVal type As VectorExplosionType, ByVal startFrame As Boolean) As BasicArrayList
        Try
            Dim pointsBasicArrayList As BasicArrayList = New BasicArrayListS(howMuch)
            pointsBasicArrayList.add(Me.createPointsBasicArrayList(points))
            Dim frameIndex As Integer = 0
            Dim tempBasicArrayList As BasicArrayList = Nothing
            Dim pointBasicArrayList As BasicArrayList = Nothing
            Do While frameIndex < howMuch
                tempBasicArrayList = CType(pointsBasicArrayList.f_objectArray(frameIndex), BasicArrayList)
                pointBasicArrayList = Me.createListFromPoints(tempBasicArrayList, points, howMuch, type)
                pointsBasicArrayList.add(pointBasicArrayList)
                frameIndex += 1
            jcontinue2:
            Loop
            jbreak2:
            If Not (startFrame) Then
                pointsBasicArrayList.removeAt(0)
            End If
            Return pointsBasicArrayList
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function createListFromPoints(ByVal tempBasicArrayList As BasicArrayList, ByVal points As Integer()(), ByVal howMuch As Integer, ByVal type As VectorExplosionType) As BasicArrayList
        Dim index As Integer = 0
        Dim pointBasicArrayList As BasicArrayList = New BasicArrayListD()
        Dim sectionBasicArrayList As BasicArrayList = Nothing
        Do While index < points.Length
            sectionBasicArrayList = New BasicArrayListD()
            Do While points(index)(0) <> 1000
                sectionBasicArrayList.add(tempBasicArrayList.f_objectArray(index))
                index += 1
                If index >= points.Length Then
                    GoTo jbreak4
                End If
            jcontinue4:
            Loop
            jbreak4:
            sectionBasicArrayList = RandomTranslation.getInstance(sectionBasicArrayList, howMuch)
            If JR.same(type, Me.f_ROTATION) Then
                sectionBasicArrayList = Me.f_randomRotationFactory.getInstanceList(sectionBasicArrayList, howMuch)
            End If
            Dim size As Integer = sectionBasicArrayList.size()
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size
                pointBasicArrayList.add(sectionBasicArrayList.f_objectArray(index2))
            jcontinue5:
                index2 += 1
            Loop
            End If
            jbreak5:
            If index >= points.Length Then
                GoTo jbreak3
            ElseIf points(index)(0) = 1000 Then
                pointBasicArrayList.add(tempBasicArrayList.f_objectArray(index))
                index += 1
            End If
        jcontinue3:
        Loop
        jbreak3:
        Return pointBasicArrayList
        End Function
    

        Public Overloads Function createPointsBasicArrayList(ByVal points As Integer()()) As BasicArrayList
        If points.Length = 0 Then
            Throw JR.toThrow(New JException("Not Points Provided"))
        End If
        Dim firstPointBasicArrayList As BasicArrayList = New BasicArrayListS(points.Length)
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < points.Length
            firstPointBasicArrayList.add(pointFactory_.createXY(points(index)(0), points(index)(1)))
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        Return firstPointBasicArrayList
        End Function
    End Class

End Namespace

