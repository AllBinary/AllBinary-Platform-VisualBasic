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

    Public Class VectorMirrorGenerator
        Public f_logUtil As LogUtil
        Public f_vectorAnimationUtil As VectorAnimationUtil
        Public Shared f_instance As VectorMirrorGenerator

        Shared Sub New()
            VectorMirrorGenerator.f_instance = New VectorMirrorGenerator()
        End Sub

        Private Sub jfields_VectorMirrorGenerator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_vectorAnimationUtil = VectorAnimationUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As VectorMirrorGenerator
        Return VectorMirrorGenerator.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_VectorMirrorGenerator()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal points As Integer()()(), ByVal width As Integer) As Integer()()()
        Try
            Dim pointFactory_ As PointFactory = PointFactory.getInstance()
            Dim pointBasicArrayList As BasicArrayList = Nothing
            Dim nextPoints As Integer()() = Nothing
            Dim size2 As Integer = 0
            Dim size As Integer = points.Length
            Dim pointsBasicArrayList As BasicArrayList = New BasicArrayListS(size)
            If True Then
            Dim frame As Integer = 0
            Do While frame < size
                nextPoints = points(frame)
                size2 = nextPoints.Length
                pointBasicArrayList = New BasicArrayListS(size2)
                If True Then
                Dim index As Integer = 0
                Do While index < size2
                    pointBasicArrayList.add(pointFactory_.createXY(nextPoints(index)(0), nextPoints(index)(1)))
                jcontinue2:
                    index += 1
                Loop
                End If
                jbreak2:
                pointsBasicArrayList.add(pointBasicArrayList)
            jcontinue1:
                frame += 1
            Loop
            End If
            jbreak1:
            If True Then
            Dim index As Integer = 0
            Do While index < points.Length
                pointsBasicArrayList.add(Me.getInstance(CType(pointsBasicArrayList.f_objectArray(index), BasicArrayList), width))
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            Dim newPoints As Integer()()() = Me.f_vectorAnimationUtil.toAnimationArrayFromListOfPointList(pointsBasicArrayList)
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
    

        Public Overridable Overloads Function getInstance(ByVal pointBasicArrayList As BasicArrayList, ByVal width As Integer) As BasicArrayList
        Dim graphicsPipe As BasicGraphicsPipeline = New BasicGraphicsPipeline(pointBasicArrayList)
        graphicsPipe.createMatrix()
        graphicsPipe.mirror(width)
        Return graphicsPipe.getMatrix()
        End Function
    End Class

End Namespace

