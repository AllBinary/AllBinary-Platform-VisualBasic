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

    Public Class CollidableHelperFactory

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As CollisionHelper
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_COLLISIONS_WITH_SOURCE) Then
            Return New CollisionHelper(AllBinaryLayer.f_NULL_ALLBINARY_LAYER)
        Else
            Return New SourceCollisionHelper(AllBinaryLayer.f_NULL_ALLBINARY_LAYER)
        End If
        End Function
    End Class

End Namespace

