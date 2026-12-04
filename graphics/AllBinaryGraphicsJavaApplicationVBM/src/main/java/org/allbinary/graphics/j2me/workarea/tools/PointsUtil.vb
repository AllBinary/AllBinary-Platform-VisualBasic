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
    

        Public Overridable Overloads Function doTransforms(ByVal pointVector As BasicArrayList, ByVal angle_ As Object, ByVal fulcrumPoint As GPoint) As BasicArrayList
        Return VectorRotationGenerator.getInstance().getListAtAngle(fulcrumPoint.getX(), fulcrumPoint.getY(), pointVector, AngleFactory.getInstance().getAt(JR.intValue(angle_)))
        End Function
    End Class

End Namespace

