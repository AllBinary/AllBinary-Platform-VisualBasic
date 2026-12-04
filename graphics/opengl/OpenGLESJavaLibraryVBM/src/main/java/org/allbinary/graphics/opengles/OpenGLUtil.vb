' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_renderStrings As RendererStrings
        Public f_canvasStrings As CanvasStrings
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_preResourceImageUtil As PreResourceImageUtil
        Public f_lockObject As SynchObject
        Public f_anyType As SynchObject
        Public f_list As BasicArrayList
        Public f_runnableList As BasicArrayList
        Public f_created As Boolean
        Public f_surfaceCreatedAndInitialized As Boolean
        Public Shared f_instance As OpenGLUtil

        Shared Sub New()
            OpenGLUtil.f_instance = New OpenGLUtil()
        End Sub

        Public Sub New()
            Me.jfields_OpenGLUtil()
        End Sub

        Private Sub jfields_OpenGLUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_renderStrings = RendererStrings.getInstance()
            Me.f_canvasStrings = CanvasStrings.getInstance()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_preResourceImageUtil = PreResourceImageUtil.getInstance()
            Me.f_lockObject = New SynchObject()
            Me.f_anyType = New SynchObject()
            Me.f_list = New BasicArrayListD()
            Me.f_runnableList = New BasicArrayListD()
            Me.f_created = False
            Me.f_surfaceCreatedAndInitialized = False
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLUtil
        Return OpenGLUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub onSurfaceCreated(ByVal gl_ As GL10)
        Try
            If Not (Me.f_created) Then
                Me.f_created = True
                PreLogUtil.put(JR.str(CommonLabels.getInstance().f_START_LABEL) & JR.str(JR.toString(OpenGLCapabilities.getInstance())), Me, Me.f_renderStrings.f_ON_SURFACE_CREATED)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_renderStrings.f_ON_SURFACE_CREATED, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onSurfaceCreated(ByVal gl_ As GL10, ByVal loadTextures_ As LoadTextures)
        Try
            loadTextures_.load(gl_)
            OpenGLLogUtil.getInstance().logError(gl_)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_renderStrings.f_ON_SURFACE_CREATED, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onSurfaceChanged(ByVal gl_ As GL10, ByVal graphics_ As OpenGLESGraphics)
        If Not (Me.f_surfaceCreatedAndInitialized) Then
            graphics_.init()
            Me.f_surfaceCreatedAndInitialized = True
        End If
        graphics_.update()
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas_.update(graphics_)
        Call (CType(OpenGLImageCacheFactory.getInstance(), OpenGLImageCache)).update(gl_)
        Me.processRunnables()
        Me.[set](gl_)
        End Sub
    

        Public Overridable Overloads Function addImage(ByVal image_ As Image) As Image
        Dim encapsulateImage As Image = Me.f_preResourceImageUtil.encapsulate(image_)
        If Not JR.same(encapsulateImage, image_) Then
            If True Then
                Me.f_list.add(encapsulateImage)
            End If
            Return encapsulateImage
        End If
        Return image_
        End Function
    

        Public Overridable Overloads Sub clear()
        If True Then
            Me.f_list.clear()
        End If
        End Sub
    

        Public Overridable Overloads Sub addRunnable(ByVal runnable_ As Runnable)
        If True Then
            If Not (Me.f_runnableList.contains(runnable_)) Then
                Me.f_runnableList.add(runnable_)
                Me.f_displayInfoSingleton.add(Me.f_canvasStrings.f_SCALED_IMAGES)
            End If
        End If
        End Sub
    

        Public Overloads Sub processRunnables()
        If True Then
            Dim runnable_ As Runnable = Nothing
            Dim size As Integer = Me.f_runnableList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                runnable_ = CType(Me.f_runnableList.[get](index), Runnable)
                runnable_.run()
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.f_runnableList.clear()
        End If
        End Sub
    

        Public Overloads Sub [set](ByVal gl_ As GL10)
        Dim size As Integer = Me.f_list.size()
        Dim image_ As OpenGLESImage = Nothing
        If True Then
        Dim index2 As Integer = 0
        Do While index2 < size
            image_ = CType(Me.f_list.[get](index2), OpenGLESImage)
            image_.[set](gl_)
        jcontinue2:
            index2 += 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

