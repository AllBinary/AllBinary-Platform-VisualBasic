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

    Public Class Animation
        Implements AnimationInterface, OpenGLSurfaceChangedInterface
        Public f_basicSetColorUtil As BasicColorSetUtil
        Public f_basicColor As BasicColor
        Public f_colorP As Integer
        Public f_changeBasicColorP As BasicColor
        Public f_changeColorP As Integer
        Public f_alphaP As Integer

        Private Sub jfields_Animation()
            Me.f_basicSetColorUtil = BasicColorSetUtil.getInstance()
            Me.f_basicColor = BasicColorFactory.getInstance().f_WHITE
            Me.f_changeBasicColorP = BasicColorFactory.getInstance().f_NULL_COLOR
        End Sub
    

        Public Sub New()
            Me.jfields_Animation()
        End Sub
    

        Public Overridable Overloads Sub setAlpha(ByVal alpha As Integer)
        Me.f_alphaP = alpha
        End Sub
    

        Public Overridable Overloads Sub nextFrame()
        End Sub
    

        Public Overridable Overloads Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.getBasicColorP(), Me.getColor())
        End Sub
    

        Public Overridable Overloads Sub paintThreedXYZ(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        End Sub
    

        Public Overridable Overloads Function isThreed() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function
    

        Public Overridable Overloads Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        Me.f_colorP = Me.f_basicColor.intValue()
        End Sub
    

        Public Overridable Overloads Sub setBackgroundBasicColorP(ByVal basicColor_ As BasicColor)
        End Sub
    

        Public Overridable Overloads Function getChangeBasicColor() As BasicColor
        Return Me.f_changeBasicColorP
        End Function
    

        Public Overridable Overloads Sub changeBasicColor(ByVal basicColor_ As BasicColor)
        Me.f_changeBasicColorP = basicColor_
        Me.f_changeColorP = Me.f_changeBasicColorP.intValue()
        End Sub
    

        Public Overridable Overloads Function getChangeColor() As Integer
        Return Me.f_changeColorP
        End Function
    

        Public Overridable Overloads Function getColor() As Integer
        Return Me.f_colorP
        End Function
    

        Public Overridable Overloads Sub setScale(ByVal scaleX As Single, ByVal scaleY As Single)
        End Sub
    

        Public Overridable Overloads Sub setMaxScale(ByVal maxScaleX As Single, ByVal maxScaleY As Single)
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal gl_ As GL)
        End Sub
    

        Public Overridable Overloads Sub setDx(ByVal dx As Integer)
        End Sub
    

        Public Overridable Overloads Function getDx() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Sub setDy(ByVal dy As Integer)
        End Sub
    

        Public Overridable Overloads Function getDy() As Integer
        Return 0
        End Function

        Private Sub jimpl_AnimationInterface_nextFrame_1() Implements AnimationInterface.nextFrame
            Me.nextFrame()
        End Sub

        Private Sub jimpl_AnimationInterface_paintThreedXYZ_2(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements AnimationInterface.paintThreedXYZ
            Me.paintThreedXYZ(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_OpenGLSurfaceChangedInterface_set_1(ByVal jp0 As GL) Implements OpenGLSurfaceChangedInterface.[set]
            Me.[set](jp0)
        End Sub

        Private Sub jimpl_LocationPaintableInterface_paintXY_1(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements LocationPaintableInterface.paintXY
            Me.paintXY(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

