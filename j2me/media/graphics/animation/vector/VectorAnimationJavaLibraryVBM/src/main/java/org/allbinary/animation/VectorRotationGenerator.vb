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

    Public Class VectorRotationGenerator
        Public f_logUtil As LogUtil
        Public f_vectorAnimationUtil As VectorAnimationUtil
        Public f_angleFactory As AngleFactory
        Public Shared f_instance As VectorRotationGenerator

        Shared Sub New()
            VectorRotationGenerator.f_instance = New VectorRotationGenerator()
        End Sub

        Private Sub jfields_VectorRotationGenerator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_vectorAnimationUtil = VectorAnimationUtil.getInstance()
            Me.f_angleFactory = AngleFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As VectorRotationGenerator
        Return VectorRotationGenerator.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_VectorRotationGenerator()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal vectorRotationInfo As VectorInfo) As Integer()()()
        Return Me.getInstanceFrames(vectorRotationInfo.getWidth(), vectorRotationInfo.getHeight(), vectorRotationInfo.getPoints(), vectorRotationInfo.getTotalFrames())
        End Function
    

        Public Overridable Overloads Function getInstanceFrames(ByVal width As Integer, ByVal height As Integer, ByVal points As Integer()(), ByVal frames As Integer) As Integer()()()
        Try
            Dim totalAngle As Short = Me.f_angleFactory.f_TOTAL_ANGLE
            Dim angleIncrement As Integer = CInt(totalAngle) \ frames
            Dim pointsBasicArrayList As BasicArrayList = New BasicArrayListS(CInt(totalAngle) \ angleIncrement)
            Dim pointBasicArrayList As BasicArrayList = New BasicArrayListS(points.Length)
            Dim pointFactory_ As PointFactory = PointFactory.getInstance()
            Dim size As Integer = points.Length
            If True Then
            Dim index_f As Integer = 0
            Do While index_f < size
                pointBasicArrayList.add(pointFactory_.createXY(points(index_f)(0), points(index_f)(1)))
            jcontinue1:
                index_f += 1
            Loop
            End If
            jbreak1:
            Dim index As Integer = 0
            Do While index < totalAngle
                pointsBasicArrayList.add(Me.getListAtAngle(width, height, pointBasicArrayList, Me.f_angleFactory.getAt(index)))
                index = index + angleIncrement
            jcontinue2:
            Loop
            jbreak2:
            Dim newPoints As Integer()()() = Me.f_vectorAnimationUtil.toAnimationArrayFromListOfPointListWithPointsPerFrame(pointsBasicArrayList, pointBasicArrayList.size())
            Return newPoints
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            Return NullUtil.getInstance().f_NULL_INT_ARRAY_ARRAY_ARRAY
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getListAtAngle(ByVal width As Integer, ByVal height As Integer, ByVal pointBasicArrayList As BasicArrayList, ByVal angle_ As Angle) As BasicArrayList
        Dim graphicsPipe As BasicGraphicsPipeline = New BasicGraphicsPipeline(pointBasicArrayList)
        graphicsPipe.createMatrix()
        graphicsPipe.translate(-((width >> 1)), -((height >> 1)))
        graphicsPipe.rotateToAngle(angle_)
        graphicsPipe.translate((width >> 1), (height >> 1))
        Return graphicsPipe.getMatrix()
        End Function
    End Class

End Namespace

