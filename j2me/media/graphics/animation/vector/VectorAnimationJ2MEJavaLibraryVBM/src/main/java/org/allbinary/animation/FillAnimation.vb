' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class FillAnimation
        Inherits IndexedAnimation
        Public f_pixelBuffer As Integer()
        Public f_width As Integer
        Public f_height As Integer
    

        Public Sub New(ByVal pixelBuffer As Integer(), ByVal width As Integer, ByVal height As Integer, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
        
        Me.f_width = 100
        Me.f_height = 100
        Me.f_pixelBuffer = pixelBuffer
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Dim changed As Boolean = False
        If (Me.getBasicColorP() Is Nothing) OrElse (Me.getBasicColorP().intValue() <> basicColor_.intValue()) Then
            changed = True
        End If
        MyBase.setBasicColorP(basicColor_)
        If changed Then
            Me.updateModifiers()
        End If
        End Sub
    

        Public Overloads Overrides Sub changeBasicColor(ByVal basicColor_ As BasicColor)
        Dim changed As Boolean = False
        If (Me.getChangeBasicColor() Is Nothing) OrElse (Me.getChangeBasicColor().intValue() <> basicColor_.intValue()) Then
            changed = True
        End If
        MyBase.changeBasicColor(basicColor_)
        If changed Then
            Me.updateModifiers()
        End If
        End Sub
    

        Public Overloads Overrides Sub setAlpha(ByVal alpha As Integer)
        Dim changed As Boolean = False
        If Me.f_alphaP <> alpha Then
            changed = True
        End If
        MyBase.setAlpha(alpha)
        If changed Then
            Me.updateModifiers()
        End If
        End Sub
    

        Public Overloads Overrides Sub setScale(ByVal scaleX As Single, ByVal scaleY As Single)
        End Sub
    

        Public Overloads Overrides Sub setMaxScale(ByVal maxScaleX As Single, ByVal maxScaleY As Single)
        End Sub
    

        Public Overloads Sub updateModifiers()
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal g As Graphics)
        g.drawRGB(Me.f_pixelBuffer, 0, Me.f_width, 0, 0, Me.f_width, Me.f_height, True)
        End Sub
    End Class

End Namespace

