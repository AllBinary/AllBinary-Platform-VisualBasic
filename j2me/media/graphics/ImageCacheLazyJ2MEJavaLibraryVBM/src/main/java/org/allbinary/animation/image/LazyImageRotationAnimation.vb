' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class LazyImageRotationAnimation
        Inherits RotationAnimation
        Public f_logUtil As LogUtil
        Public f_layoutIndex As Integer
        Public f_instanceId As Integer
        Public f_animationInterfaceFactoryInterface As BaseImageAnimationFactory
        Public f_NULL_INDEX_ANIMATION As IndexedAnimation
        Public f_animation As IndexedAnimation
        Public f_scaleProperties As ScaleProperties
        Public Const f_SET_REAL_ANIMATION As String = "setRealAnimation"

        Private Sub jfields_LazyImageRotationAnimation()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_scaleProperties = ScaleProperties.f_instance
        End Sub
    

        Public Sub New(ByVal layoutIndex As Integer, ByVal instanceId As Integer, ByVal scaleProperties_ As ScaleProperties, ByVal animationInterfaceFactoryInterface_ As BaseImageAnimationFactory, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(AngleInfo.getInstance(AngleFactory.getInstance().f_QUARTER_TOTAL_ANGLE), CircularIndexUtil.createInstance(4), animationBehavior_)
            Me.jfields_LazyImageRotationAnimation()
        
        Me.f_layoutIndex = layoutIndex
        Me.f_instanceId = instanceId
        Me.f_animationInterfaceFactoryInterface = animationInterfaceFactoryInterface_
        Dim imageCache_ As ImageCache = ImageCacheFactory.getInstance()
        imageCache_.add(Me)
        Me.f_scaleProperties = scaleProperties_
        Me.f_NULL_INDEX_ANIMATION = CType(NullRotationAnimationFactory.getFactoryInstance().getInstance(0), IndexedAnimation)
        ' Java local class ActualRotationAnimation is not converted
        Me.f_animation = New ActualRotationAnimation(Me)
        End Sub
    

        Public Overridable Overloads Sub setRealAnimation()
        Try
            Dim animation_ As IndexedAnimation = Me.f_animation
            Me.f_animationInterfaceFactoryInterface.setInitialScale(Me.f_scaleProperties)
            Me.f_animation = CType(Me.f_animationInterfaceFactoryInterface.getInstance(Me.f_instanceId), IndexedAnimation)
            Me.f_animation.setState(animation_)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, LazyImageRotationAnimation.f_SET_REAL_ANIMATION, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub setScale(ByVal scaleX As Single, ByVal scaleY As Single)
        Me.f_animation.setScale(scaleX, scaleY)
        End Sub
    

        Public Overloads Overrides Function getAnimationBehavior() As AnimationBehavior
        Return Me.f_animation.getAnimationBehavior()
        End Function
    

        Public Overloads Overrides Sub [set](ByVal gl_ As GL)
        Me.f_animation.[set](gl_)
        End Sub
    

        Public Overloads Overrides Sub setAlpha(ByVal alpha As Integer)
        Me.f_animation.setAlpha(alpha)
        End Sub
    

        Public Overloads Overrides Sub setDx(ByVal dx As Integer)
        Me.f_animation.setDx(dx)
        End Sub
    

        Public Overloads Overrides Sub setDy(ByVal dy As Integer)
        Me.f_animation.setDy(dy)
        End Sub
    

        Public Overloads Overrides Sub setMaxScale(ByVal maxScaleX As Single, ByVal maxScaleY As Single)
        Me.f_animation.setMaxScale(maxScaleX, maxScaleY)
        End Sub
    

        Public Overloads Overrides Sub nextRotation()
        Dim rotationAnimation_ As RotationAnimation = (CType(Me.f_animation, RotationAnimation))
        rotationAnimation_.nextRotation()
        End Sub
    

        Public Overloads Overrides Sub previousRotation()
        Dim rotationAnimation_ As RotationAnimation = (CType(Me.f_animation, RotationAnimation))
        rotationAnimation_.previousRotation()
        End Sub
    

        Public Overloads Overrides Sub nextRotationX()
        Dim rotationAnimation_ As RotationAnimation = (CType(Me.f_animation, RotationAnimation))
        rotationAnimation_.nextRotationX()
        End Sub
    

        Public Overloads Overrides Sub previousRotationX()
        Dim rotationAnimation_ As RotationAnimation = (CType(Me.f_animation, RotationAnimation))
        rotationAnimation_.previousRotationX()
        End Sub
    

        Public Overloads Overrides Sub nextRotationZ()
        Dim rotationAnimation_ As RotationAnimation = (CType(Me.f_animation, RotationAnimation))
        rotationAnimation_.nextRotationZ()
        End Sub
    

        Public Overloads Overrides Sub previousRotationZ()
        Dim rotationAnimation_ As RotationAnimation = (CType(Me.f_animation, RotationAnimation))
        rotationAnimation_.previousRotationZ()
        End Sub
    

        Public Overloads Overrides Sub changeBasicColor(ByVal basicColor_ As BasicColor)
        Me.f_animation.changeBasicColor(basicColor_)
        End Sub
    

        Public Overloads Overrides Function getBasicColorP() As BasicColor
        Return Me.f_animation.getBasicColorP()
        End Function
    

        Public Overloads Overrides Function getChangeBasicColor() As BasicColor
        Return Me.f_animation.getChangeBasicColor()
        End Function
    

        Public Overloads Overrides Function getChangeColor() As Integer
        Return Me.f_animation.getChangeColor()
        End Function
    

        Public Overloads Overrides Function getColor() As Integer
        Return Me.f_animation.getColor()
        End Function
    

        Public Overloads Overrides Function getDx() As Integer
        Return Me.f_animation.getDx()
        End Function
    

        Public Overloads Overrides Function getDy() As Integer
        Return Me.f_animation.getDy()
        End Function
    

        Public Overloads Overrides Function isThreed() As Boolean
        Return Me.f_animation.isThreed()
        End Function
    

        Public Overloads Overrides Sub nextFrame()
        Me.f_animation.nextFrame()
        End Sub
    

        Public Overloads Overrides Sub reset()
        Me.f_animation.reset()
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        Me.f_animation.setFrame(index)
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_animation.getFrame()
        End Function
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.f_animation.getAnimationSize()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_animation.getSize()
        End Function
    

        Public Overloads Overrides Sub previousFrame()
        Me.f_animation.previousFrame()
        End Sub
    

        Public Overloads Overrides Function isLastFrame() As Boolean
        Return Me.f_animation.isLastFrame()
        End Function
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        Me.f_animation.setSequence(sequence)
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return Me.f_animation.getSequence()
        End Function
    

        Public Overloads Overrides Function getWidth() As Integer
        Return Me.f_animation.getWidth()
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Try
            Me.f_animation.paintXY(graphics_, x, y)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_PROCESS, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub paintThreedXYZ(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Try
            Me.f_animation.paintThreedXYZ(graphics_, x, y, z)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_PROCESS, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overrides Function ToString() As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim image_ As Image = Me.f_animationInterfaceFactoryInterface.getImage()
        Return JR.toString(New StringMaker().append(MyBase.ToString()).append(commonSeps_.f_SPACE).append(image_.getName()).append(commonSeps_.f_SPACE).appendint(CInt(image_.getWidth())).append(commonSeps_.f_SPACE).appendint(image_.getHeight()))
        End Function
    End Class

End Namespace

