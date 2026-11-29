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

    Public Class PointsUtil
        Public Shared f_instance As PointsUtil

        Shared Sub New()
            PointsUtil.f_instance = New PointsUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As PointsUtil
        Return PointsUtil.f_instance
        End Function
    

        Public Overridable Overloads Function adjustXY(ByVal points As Integer()()(), ByVal x As Integer, ByVal y As Integer) As Integer()()()
        Dim size As Integer = points.Length
        Dim newPoints As Integer()()() = JR.newArray3(Of Integer)(size, 0, 0)
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim size2 As Integer = points(index).Length
            newPoints(index) = JR.newArray2(Of Integer)(size2, 2)
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size2
                If points(index)(index2)(0) <> 1000 Then
                    newPoints(index)(index2)(0) = points(index)(index2)(0) + x
                    newPoints(index)(index2)(1) = points(index)(index2)(1) + y
                Else
                    newPoints(index)(index2)(0) = 1000
                    newPoints(index)(index2)(1) = 1000
                End If
            jcontinue2:
                index2 += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return newPoints
        End Function
    

        Public Overridable Overloads Function adjust(ByVal points As Integer()(), ByVal both As Integer) As Integer()()
        Return Me.adjust(points, both, both)
        End Function
    

        Public Overridable Overloads Function adjust(ByVal points As Integer()(), ByVal x As Integer, ByVal y As Integer) As Integer()()
        Dim newPoints As Integer()() = JR.newArray2(Of Integer)(points.Length, 2)
        If True Then
        Dim index2 As Integer = 0
        Do While index2 < points.Length
            If points(index2)(0) <> 1000 Then
                newPoints(index2)(0) = points(index2)(0) + x
                newPoints(index2)(1) = points(index2)(1) + y
            Else
                newPoints(index2)(0) = 1000
                newPoints(index2)(1) = 1000
            End If
        jcontinue3:
            index2 += 1
        Loop
        End If
        jbreak3:
        Return newPoints
        End Function
    End Class

End Namespace

