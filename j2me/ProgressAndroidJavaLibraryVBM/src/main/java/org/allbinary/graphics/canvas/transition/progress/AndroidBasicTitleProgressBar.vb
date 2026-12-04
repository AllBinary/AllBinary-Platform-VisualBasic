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

    Public Class AndroidBasicTitleProgressBar
        Inherits ProgressCanvas
        Implements DisplayChangeEventListener
        Public f_showTitleProgressBarRunnable As ARunnable
        Public f_dismissTitleProgressBarRunnable As ARunnable
        Public f_titleProgressDialogPortionSetProgressRunnable As ARunnable
        Public f_titleProgressDialogSetProgressRunnable As ARunnable
        Public f_midletActivity As Activity
        Public f_portion As Integer
        Public f_IMAGE_u5 As Image()
        Public f_image_u0 As Image
        Public f_animation As Animation
        Public Const f_RESOURCE As String = "ProgressImage"
        Public Shared f_background As Integer

        Private Sub jfields_AndroidBasicTitleProgressBar()
            Me.f_showTitleProgressBarRunnable = NullRunnable.getInstance()
            Me.f_dismissTitleProgressBarRunnable = NullRunnable.getInstance()
            Me.f_titleProgressDialogPortionSetProgressRunnable = NullRunnable.getInstance()
            Me.f_titleProgressDialogSetProgressRunnable = NullRunnable.getInstance()
            Me.f_midletActivity = AndroidUtil.f_NULL_ACTIVITY
            Me.f_portion = 0
            Me.f_IMAGE_u5 = New Image((4) - 1) {}
            Me.f_image_u0 = NullImage.f_NULL_IMAGE
            Me.f_animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
        End Sub
    

        Public Sub New(ByVal title As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(title, backgroundBasicColor, foregroundBasicColor)
            Me.jfields_AndroidBasicTitleProgressBar()
        
        Me.init()
        DisplayChangeEventHandler.getInstance().addListenerInterface(Me)
        Dim size As Integer = Me.f_IMAGE_u5.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_IMAGE_u5(index) = NullImage.f_NULL_IMAGE
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Sub init()
        Try
            If AndroidBasicTitleProgressBar.f_background <> 0 Then
                ResourceUtil.getInstance().addResource(AndroidBasicTitleProgressBar.f_RESOURCE, JR.boxInteger(AndroidBasicTitleProgressBar.f_background))
                GameFeatureImageCacheFactory.init()
                Me.f_image_u0 = ImageCacheFactory.getInstance().getWithKey(AndroidBasicTitleProgressBar.f_RESOURCE)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub initActivity(ByVal activity As Activity)
        Try
            If Not JR.same(Me.f_midletActivity, activity) Then
                Me.f_midletActivity = activity
                Me.f_showTitleProgressBarRunnable = New ShowTitleProgressBarRunnable(Me.f_midletActivity, Me)
                Me.f_dismissTitleProgressBarRunnable = New DismissTitleProgressBarRunnable(Me.f_midletActivity, Me)
                Me.f_titleProgressDialogSetProgressRunnable = New TitleProgressBarSetProgressRunnable(Me.f_midletActivity, Me)
                Me.f_titleProgressDialogPortionSetProgressRunnable = New TitleProgressBarPortionSetProgressRunnable(Me.f_midletActivity, Me)
                Me.loadProgressImages()
            End If
            Me.updateCurrent()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub updateCurrent()
        Try
            If Not (Me.isBackground()) Then
                Me.f_animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
            ElseIf AndroidBasicTitleProgressBar.f_background <> 0 Then
                Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
                Dim currentImage As Image = Nothing
                If displayInfo.isPortrait() Then
                    currentImage = Me.getImage(0)
                Else
                    currentImage = Me.getImage(2)
                End If
                If currentImage Is Nothing Then
                    Me.f_animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
                Else
                    Me.f_animation = New ImageAnimation(currentImage, AnimationBehavior.getInstance())
                End If
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_UPDATE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onDisplayChangeEvent(ByVal displayChangeEvent_ As DisplayChangeEvent)
        Try
            Me.loadProgressImages()
            Me.updateCurrent()
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.putF(JR.str(Me.f_commonStrings.f_EXCEPTION_LABEL) & JR.str(ExceptionUtil.getInstance().getStackTrace(e)), Me, Me.f_canvasStrings.f_ON_DISPLAY_CHANGE_EVENT)
            Me.f_animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub loadProgressImages()
        Try
            Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
            Dim lastWidth As Integer = displayInfo.getLastWidth()
            Dim lastHeight As Integer = displayInfo.getLastHeight()
            If displayInfo.isPortraitWH(lastWidth, lastHeight) Then
                Me.setImages(0, lastWidth, lastHeight)
            Else
                Me.setImages(2, lastWidth, lastHeight)
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JIllegalArgumentException Then
                Dim e As JIllegalArgumentException = jt5
            Me.f_logUtil.putF("IllegalArgumentException " & JR.str(ExceptionUtil.getInstance().getStackTrace(e)), Me, "loadProgressImages")
            Me.f_animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
            ElseIf TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.putF(JR.str(Me.f_commonStrings.f_EXCEPTION_LABEL) & JR.str(ExceptionUtil.getInstance().getStackTrace(e)), Me, "loadProgressImages")
            Me.f_animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        If Not JR.same(Me.f_midletActivity, AndroidUtil.f_NULL_ACTIVITY) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Sub start()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_START_METHOD_NAME)
            MyBase.start()
            Me.f_midletActivity.runOnUiThread(Me.f_showTitleProgressBarRunnable)
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_START_METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub [end]()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_END_METHOD_NAME)
            Me.f_midletActivity.runOnUiThread(Me.f_dismissTitleProgressBarRunnable)
            MyBase.[end]()
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_END_METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub addEarlyPortion(ByVal value As Integer, ByVal text As String, ByVal index As Integer)
        Try
            Me.f_portion = value
            MyBase.addEarlyPortion(value, text, index)
            If Not JR.same(Me.f_midletActivity, AndroidUtil.f_NULL_ACTIVITY) Then
                Me.f_midletActivity.runOnUiThread(Me.f_titleProgressDialogPortionSetProgressRunnable)
            End If
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_ADD_PORTION, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub addPortion(ByVal value As Integer, ByVal text As String, ByVal index As Integer)
        Try
            Me.f_portion = value
            MyBase.addPortion(value, text, index)
            Me.f_midletActivity.runOnUiThread(Me.f_titleProgressDialogPortionSetProgressRunnable)
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_ADD_PORTION, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub addNormalPortion(ByVal value As Integer, ByVal text As String)
        Try
            Me.f_portion = value
            MyBase.addNormalPortion(value, text)
            Me.f_midletActivity.runOnUiThread(Me.f_titleProgressDialogPortionSetProgressRunnable)
        Catch jex10 As System.Exception
            Dim jt10 As Object = JR.throwable(jex10)
            If TypeOf jt10 Is JException Then
                Dim e As JException = jt10
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_ADD_PORTION, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub setValue(ByVal value As Integer)
        Try
            MyBase.setValue(value)
            Me.f_midletActivity.runOnUiThread(Me.f_titleProgressDialogSetProgressRunnable)
        Catch jex11 As System.Exception
            Dim jt11 As Object = JR.throwable(jex11)
            If TypeOf jt11 Is JException Then
                Dim e As JException = jt11
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setValue", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub waitUntilDisplayed()
        End Sub
    

        Public Overloads Sub setImages(ByVal index As Integer, ByVal lastWidth As Integer, ByVal lastHeight As Integer)
        Dim image_ As Image = Me.f_image_u0
        If Not JR.same(image_, NullImage.f_NULL_IMAGE) Then
            If Features.getInstance().isFeature(MainFeatureFactory.getInstance().f_FULL_SCREEN) Then
                If JR.same(Me.f_IMAGE_u5(index), NullImage.f_NULL_IMAGE) Then
                    Me.f_IMAGE_u5(index) = ImageScaleUtil.getInstance().createImage2(ImageCacheFactory.getInstance(), image_, CSng(lastWidth), CSng(image_.getWidth()), (CSng(lastHeight)) - 20, CSng(image_.getHeight()), False)
                End If
            Else
                Dim nextIndex As Integer = index + 1
                If JR.same(Me.f_IMAGE_u5(nextIndex), NullImage.f_NULL_IMAGE) Then
                    Me.f_IMAGE_u5(nextIndex) = ImageScaleUtil.getInstance().createImage2(ImageCacheFactory.getInstance(), image_, CSng(lastWidth), CSng(image_.getWidth()), (CSng(lastHeight)) - 28, CSng(image_.getHeight()), False)
                End If
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub initOpenGL(ByVal graphics_ As Graphics)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_INIT)
        Me.f_image_u0 = GameFeatureImageCacheFactory.getInstance().getWithKey(AndroidBasicTitleProgressBar.f_RESOURCE)
        Dim preResourceImageUtil_ As PreResourceImageUtil = PreResourceImageUtil.getInstance()
        Dim size As Integer = Me.f_IMAGE_u5.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If Not JR.same(Me.f_IMAGE_u5(index), NullImage.f_NULL_IMAGE) Then
                Me.f_IMAGE_u5(index) = preResourceImageUtil_.encapsulate(Me.f_IMAGE_u5(index))
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.updateCurrent()
        End Sub
    

        Public Overloads Overrides Sub update(ByVal graphics_ As Graphics)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_UPDATE)
        Me.initOpenGL(graphics_)
        Me.f_image_u0 = GameFeatureImageCacheFactory.getInstance().getWithKey(AndroidBasicTitleProgressBar.f_RESOURCE)
        Dim preResourceImageUtil_ As PreResourceImageUtil = PreResourceImageUtil.getInstance()
        Dim size As Integer = Me.f_IMAGE_u5.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If Not JR.same(Me.f_IMAGE_u5(index), NullImage.f_NULL_IMAGE) Then
                preResourceImageUtil_.update(graphics_, Me.f_IMAGE_u5(index))
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overloads Function getImage(ByVal index As Integer) As Image
        Dim image_ As Image = NullImage.f_NULL_IMAGE
        If Features.getInstance().isFeature(MainFeatureFactory.getInstance().f_FULL_SCREEN) Then
            image_ = Me.f_IMAGE_u5(index)
        Else
            image_ = Me.f_IMAGE_u5(index + 1)
        End If
        Return image_
        End Function
    

        Public Overloads Overrides Sub paint2(ByVal graphics_ As Graphics)
        Try
            Me.f_animation.paintXY(graphics_, 0, 20)
            MyBase.paint2(graphics_)
        Catch jex12 As System.Exception
            Dim jt12 As Object = JR.throwable(jex12)
            If TypeOf jt12 Is JException Then
                Dim e As JException = jt12
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_canvasStrings.f_PAINT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub setBackgroundResource(ByVal background As Integer)
        AndroidBasicTitleProgressBar.f_background = background
        End Sub
    

        Public Overloads Overrides Sub setBackground(ByVal background As Boolean)
        MyBase.setBackground(background)
        Me.updateCurrent()
        End Sub
    

        Public Overridable Overloads Sub setPortion(ByVal portion As Integer)
        Me.f_portion = portion
        End Sub
    

        Public Overridable Overloads Function getPortion() As Integer
        Return Me.f_portion
        End Function

        Private Sub jimpl_DisplayChangeEventListener_onDisplayChangeEvent_1(ByVal jp0 As DisplayChangeEvent) Implements DisplayChangeEventListener.onDisplayChangeEvent
            Me.onDisplayChangeEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

