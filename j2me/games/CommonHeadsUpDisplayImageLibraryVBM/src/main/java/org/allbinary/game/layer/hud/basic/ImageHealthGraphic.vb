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

    Public Class ImageHealthGraphic
        Inherits HealthGraphic
        Public f_image As Image()
    

        Public Sub New(ByVal animationInterface_ As AnimationInterface, ByVal healthInterface_ As HealthInterface, ByVal location As Integer, ByVal direction As Integer)
            MyBase.New(animationInterface_, healthInterface_, location, direction)
        
        Me.f_image = New Image((Me.f_healthInterface.getMaxHealth()) - 1) {}
        Dim imageCacheFactory_ As ImageCacheFactory = ImageCacheFactory.getInstance()
        If True Then
        Dim numOfHealth As Integer = 0
        Do While numOfHealth <= Me.f_max
            Me.f_image(numOfHealth) = imageCacheFactory_.[get](Me, numOfHealth + (1 * 10), 10)
        jcontinue1:
            numOfHealth += 1
        Loop
        End If
        jbreak1:
        If True Then
        Dim numOfHealth As Integer = 0
        Do While numOfHealth <= Me.f_max
            If True Then
            Dim index As Integer = 0
            Do While index < numOfHealth
                Me.f_animationInterface.paint(Me.f_image(numOfHealth).getGraphics(), numOfHealth * 10, 0)
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
        jcontinue2:
            numOfHealth += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        graphics_.drawImage(Me.f_image(Me.f_max), Me.f_x, Me.f_y, Anchor.f_TOP_LEFT)
        End Sub
    End Class

End Namespace

