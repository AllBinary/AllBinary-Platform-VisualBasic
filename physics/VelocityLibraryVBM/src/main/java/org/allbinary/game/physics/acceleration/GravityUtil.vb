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

    Public Class GravityUtil
        Public f_GAME_GRAVITY_VELOCITY As Integer
        Public f_MAX_GAME_VELOCITY As Integer
        Public Shared f_instance As GravityUtil

        Shared Sub New()
            GravityUtil.f_instance = New GravityUtil()
        End Sub

        Public Sub New()
            Me.jfields_GravityUtil()
        End Sub

        Private Sub jfields_GravityUtil()
            Me.f_GAME_GRAVITY_VELOCITY = 1800
            Me.f_MAX_GAME_VELOCITY = 18000
        End Sub
    

        Public Shared Overloads Function getInstance() As GravityUtil
        Return GravityUtil.f_instance
        End Function
    

        Public Overloads Sub process(ByVal velocityProperties As BasicVelocityProperties, ByVal customGravity As Integer)
        velocityProperties.getVelocityYBasicDecimalP().addint(customGravity)
        End Sub
    End Class

End Namespace

