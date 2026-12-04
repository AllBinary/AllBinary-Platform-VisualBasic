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

    Public Class FormUtil
        Public Shared f_instance As FormUtil

        Shared Sub New()
            FormUtil.f_instance = New FormUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As FormUtil
        Return FormUtil.f_instance
        End Function
    

        Public Overridable Overloads Function createFormRectangle() As Rectangle
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Dim rectangle_ As Rectangle = New Rectangle(pointFactory_.createXY(30, 10), displayInfo.getLastWidth() - 30, displayInfo.getLastHeight() - 35)
        Return rectangle_
        End Function
    End Class

End Namespace

