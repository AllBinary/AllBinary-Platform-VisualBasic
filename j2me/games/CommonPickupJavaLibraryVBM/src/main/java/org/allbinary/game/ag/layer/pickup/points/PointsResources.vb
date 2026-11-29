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

    Public Class PointsResources
        Public f_RESOURCE As String
        Public f_RESOURCE_2 As String
        Public f_RESOURCE_3 As String
        Public f_RESOURCE_4 As String
        Public Shared f_SINGLETON As PointsResources

        Shared Sub New()
            PointsResources.f_SINGLETON = New PointsResources()
        End Sub

        Private Sub jfields_PointsResources()
            Me.f_RESOURCE = "points_drop_20_by_20.png"
            Me.f_RESOURCE_2 = "points_2_drop_20_by_20.png"
            Me.f_RESOURCE_3 = "points_3_drop_20_by_20.png"
            Me.f_RESOURCE_4 = "points_4_drop_20_by_20.png"
        End Sub
    

        Public Sub New()
            Me.jfields_PointsResources()
        End Sub
    

        Public Shared Overloads Function getInstance() As PointsResources
        Return PointsResources.f_SINGLETON
        End Function
    End Class

End Namespace

